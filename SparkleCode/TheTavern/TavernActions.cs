using MegaCrit.Sts2.Core.Entities.Multiplayer;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Multiplayer.Serialization;
using MegaCrit.Sts2.Core.Runs;

namespace Sparkle.SparkleCode.TheTavern;

/// <summary>
/// "Enter the Tavern" as a game action, so the request is ordered by the host and reaches every client.
/// Same shape as IntegratedStrategyTemporaryMapAction in the IntegratedStrategyEvents mod (MIT).
/// </summary>
internal sealed class TavernEnterAction : GameAction
{
    private readonly Player _player;
    private readonly int _actIndex;

    public TavernEnterAction(Player player, int actIndex)
    {
        _player = player;
        _actIndex = actIndex;
    }

    public override ulong OwnerId => _player.NetId;

    public override GameActionType ActionType => GameActionType.NonCombat;

    public static void Enqueue(Player player, int actIndex)
    {
        var action = new TavernEnterAction(player, actIndex);
        Log.Info($"[Tavern] requesting synchronized action: {action}.");
        RunManager.Instance.ActionQueueSynchronizer.RequestEnqueue(action);
    }

    protected override Task ExecuteAction()
    {
        if (RunManager.Instance.DebugOnlyGetState() is RunState run)
        {
            // Deliberately not awaited: the settlement wait must not hold the queue head, because other players'
            // Ancient option actions may still be queued behind this one.
            _ = TaskHelper.RunSafely(TavernEntry.EnterFromSyncedAction(run, _actIndex));
        }

        return Task.CompletedTask;
    }

    public override INetAction ToNetAction() => new NetTavernEnterAction { ActIndex = _actIndex };

    public override string ToString() => $"{nameof(TavernEnterAction)} player={_player.NetId} act={_actIndex}";
}

// Must be public: the game finds network action types by reflection (as the reference mod relies on). VERIFY in co-op.
public sealed class NetTavernEnterAction : INetAction, IPacketSerializable
{
    internal int ActIndex;

    public GameAction ToGameAction(Player player) => new TavernEnterAction(player, ActIndex);

    public void Serialize(PacketWriter writer) => writer.WriteByte((byte)ActIndex, 8);

    public void Deserialize(PacketReader reader) => ActIndex = reader.ReadByte(8);

    public override string ToString() => $"{nameof(NetTavernEnterAction)} act={ActIndex}";
}