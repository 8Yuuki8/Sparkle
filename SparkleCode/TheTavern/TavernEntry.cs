using System.Runtime.CompilerServices;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Multiplayer.Game;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.GodotExtensions;
using MegaCrit.Sts2.Core.Nodes.Screens.Map;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;

namespace Sparkle.SparkleCode.TheTavern;

/// <summary>
/// Entry into The Tavern, safe in single player and co-op.
///
/// Co-op follows IntegratedStrategyEvents (MIT, github.com/s1f102500012/sts2mod): the request goes through the game's
/// host-ordered action queue (TavernEnterAction), then every client waits until all players' Ancient events have
/// settled and only then changes rooms. Single player skips the queue, as that mod does.
/// </summary>
internal static class TavernEntry
{
    /// <summary>
    /// Co-op switch. Leave it true while testing with --fastmp; set it false to skip the Tavern in co-op if the
    /// net action turns out not to register.
    /// </summary>
    public static bool CoopEnabled { get; set; } = true;

    // Set after a co-op failure so one bad request does not repeat every act.
    private static bool _coopBroken;

    public static bool CoopAvailable => CoopEnabled && !_coopBroken;

    // One entry per run and act, no matter how many players request it. Each client keeps its own copy;
    // the action queue delivers the same requests in the same order everywhere, so the copies agree.
    private static readonly ConditionalWeakTable<RunState, HashSet<int>> Entered = new();

    /// <summary>True if at least one player still owes this act's Tavern. Same answer on every client.</summary>
    public static bool AnyoneNeedsTavern(RunState run, int actIndex) =>
        run.Players.Any(player => TavernRoles.Find(player) != null && !TavernState.IsHandled(player, actIndex));

    /// <summary>Called on every client after the Ancient room's Proceed.</summary>
    public static void Request(RunState run, int actIndex)
    {
        NetGameType type = RunManager.Instance.NetService.Type;
        Player? me = LocalContext.GetMe(run); // VERIFY: overload taking RunState (the mods call this and GetMe(players))

        SetMapTravel(false); // keep the map from taking a click while the other players finish

        if (type == NetGameType.Singleplayer || me == null)
        {
            _ = TaskHelper.RunSafely(EnterFromSyncedAction(run, actIndex));
            return;
        }

        try
        {
            // Each client asks for itself; duplicates from other players are dropped by the guard below.
            TavernEnterAction.Enqueue(me, actIndex);
        }
        catch (Exception ex)
        {
            _coopBroken = true;
            SetMapTravel(true);
            MainFile.Logger.Warn($"[Tavern] co-op request failed, the Tavern is skipped this session: {ex.GetType().Name}: {ex.Message}", 2);
        }
    }

    /// <summary>Runs on every client when the queued request is processed (and directly in single player).</summary>
    internal static async Task EnterFromSyncedAction(RunState run, int actIndex)
    {
        HashSet<int> entered = Entered.GetOrCreateValue(run);
        if (!entered.Add(actIndex))
        {
            Log.Info($"[Tavern] duplicate entry request for act {actIndex} ignored.");
            return;
        }

        try
        {
            await NextFrame();

            if (!ReferenceEquals(RunManager.Instance.DebugOnlyGetState(), run))
            {
                return; // the run changed under us (quit to menu, new run)
            }

            if (!await WaitForSettlement(run))
            {
                return;
            }

            EventModel tavern = ModelDb.Event<TavernEvent>(); // VERIFY: resolves with autoAdd:false
            // VERIFY in a two-client test. If EnterRoomDebug misbehaves in co-op, use the manual pipeline the co-op mod uses:
            // ExitCurrentRooms, ClearScreens, EnterRoomInternal(new EventRoom(tavern)), save, FadeIn (private RunManager
            // methods reached by reflection; see TreeHoleRunAccessor in that mod).
            await RunManager.Instance.EnterRoomDebug(RoomType.Event, model: tavern, showTransition: true);
        }
        catch (Exception ex)
        {
            entered.Remove(actIndex); // let the next Proceed try again
            MainFile.Logger.Warn($"[Tavern] failed to enter the Tavern: {ex.GetType().Name}: {ex.Message}", 2);
            try
            {
                NMapScreen.Instance?.Open(); // never leave anyone without a map
            }
            catch
            {
                // ignored
            }
        }
        finally
        {
            SetMapTravel(true);
        }
    }

    // Waits until every player's current event is finished and no option task is still pending.
    // Frames are only used to yield; they never decide that it is safe to leave the room.
    private static async Task<bool> WaitForSettlement(RunState run)
    {
        if (run.CurrentRoom is not EventRoom)
        {
            return true;
        }

        var synchronizer = RunManager.Instance.EventSynchronizer;
        while (ReferenceEquals(RunManager.Instance.DebugOnlyGetState(), run))
        {
            await synchronizer.AwaitPendingOptionTasks();
            if (synchronizer.Events.All(e => e.IsFinished))
            {
                return true;
            }

            await NextFrame();
        }

        return false;
    }

    private static void SetMapTravel(bool enabled)
    {
        try
        {
            NMapScreen.Instance?.SetTravelEnabled(enabled);
        }
        catch
        {
            // ignored
        }
    }

    private static async Task NextFrame()
    {
        if (NGame.Instance != null)
        {
            await NGame.Instance.AwaitProcessFrame();
            return;
        }

        await Task.Yield(); // Task.Yield() returns an awaitable, not a Task, so it cannot sit in a Task-returning ternary
    }
}