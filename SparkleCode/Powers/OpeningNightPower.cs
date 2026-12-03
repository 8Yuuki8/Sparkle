using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;
using Sparkle.SparkleCode.MaskSystem;

namespace Sparkle.SparkleCode.Powers;

/// <summary>
/// U-31 Opening Night: at the start of your turn, gain Block equal to your Laugh.
/// Each stack is one more copy of the effect, so the Block is Laugh x Amount.
/// </summary>
public sealed class OpeningNightPower : SparklePower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner.Player)
            return;

        // Only lasting Laugh is in effect here: "this turn" bonuses expired when the last turn ended, and Dark
        // Comedy's "next turn" bonus went live when the enemy turn ended, so it is already counted.
        var laugh = MaskSingleton.CurrentLaugh(player);
        if (laugh <= 0)
            return;

        Flash();

        // Unpowered: Laugh is a fixed number, so Dexterity and Frail do not touch it.
        await CreatureCmd.GainBlock(Owner, laugh * Amount, ValueProp.Unpowered, null);
    }
}
