using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Multiplayer.Game;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;

namespace Sparkle.SparkleCode.TheTavern;

/// <summary>
/// Attempt A: after an Act 2 / Act 3 Ancient room's Proceed, force-enter The Tavern as its own event room.
/// Pattern taken from HextechRunes' Miracle event (MIT, github.com/s1f102500012/sts2mod):
///  - Prefix only reads state. Postfix chains onto the original Proceed task, so the game finishes its own
///    UI work first (a replacing prefix left the rewards layer eating clicks in that mod).
///  - The entry itself lives in TavernEntry: direct in single player, a host-ordered game action in co-op
///    (the pattern of IntegratedStrategyEvents, MIT, same repository).
/// </summary>
[HarmonyPatch(typeof(NEventRoom), nameof(NEventRoom.Proceed), new Type[0])]
internal static class TavernTriggerPatch
{
    internal readonly record struct ProceedState(bool Enter, int ActIndex);

    [HarmonyPrefix]
    private static void Prefix(out ProceedState __state) => __state = Evaluate();

    [HarmonyPostfix]
    private static void Postfix(ProceedState __state, ref Task __result) => __result = AfterProceed(__result, __state);

    // Must give the same answer on every client: it only reads replicated run state.
    private static ProceedState Evaluate()
    {
        try
        {
            RunState? run = RunManager.Instance?.DebugOnlyGetState();
            if (run == null || run.CurrentRoomCount != 1) // VERIFY: log this once; relax if it blocks the Ancient room
            {
                return default;
            }

            if (run.CurrentRoom is not EventRoom { CanonicalEvent: AncientEventModel })
            {
                return default; // only the Ancient room's Proceed. The Tavern's own Proceed lands here too and is ignored.
            }

            int act = run.CurrentActIndex;
            if (act < 1)
            {
                return default; // Act 1 (Neow's Ancient) gets no Tavern. VERIFY: CurrentActIndex is 0-based.
            }

            bool coop = RunManager.Instance?.NetService?.Type is NetGameType.Host or NetGameType.Client;
            if (coop && !TavernEntry.CoopAvailable)
            {
                return default; // kill switch, or a co-op failure earlier in this session
            }

            return TavernEntry.AnyoneNeedsTavern(run, act) ? new ProceedState(true, act) : default;
        }
        catch (Exception ex)
        {
            MainFile.Logger.Warn($"\n[Tavern] trigger check failed: {ex.GetType().Name}: {ex.Message}\nPray\n\n", 2);
            return default;
        }
    }

    private static async Task AfterProceed(Task original, ProceedState state)
    {
        await original;

        if (!state.Enter)
        {
            return;
        }

        try
        {
            if (RunManager.Instance?.DebugOnlyGetState() is RunState run)
            {
                TavernEntry.Request(run, state.ActIndex);
            }
        }
        catch (Exception ex)
        {
            MainFile.Logger.Warn($"\n\n[Tavern] could not request the Tavern: {ex.GetType().Name}: {ex.Message}.\nCry u fucked up\n\n", 2);
        }
    }
}