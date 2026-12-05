using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace Sparkle.SparkleCode.Powers;

/// <summary>
/// Advance Payment (U-25): next turn, gain Amount less Energy.
/// EnergyNextTurnPower only ever gives Energy, so the "pay it back" half needs its own debuff. It takes the Energy
/// as soon as the next player turn has started (the refill has happened by then) and then removes itself.
/// </summary>
public sealed class AdvancePaymentPower : SparklePower
{
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner.Player)
            return;

        Flash();
        player.PlayerCombatState?.LoseEnergy(Amount);
        await PowerCmd.Remove(this);
    }
}
