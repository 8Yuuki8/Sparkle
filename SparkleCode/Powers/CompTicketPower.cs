using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace Sparkle.SparkleCode.Powers;

public class CompTicketPower() : SparklePower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Single;

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner.Creature != Owner)
            return;

        var energy = decimal.ToInt32(Amount);

        await PlayerCmd.GainEnergy(energy, cardPlay.Card.Owner);
        await PowerCmd.Remove(this);
    }
}