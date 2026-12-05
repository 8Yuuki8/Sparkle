using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace Sparkle.SparkleCode.Powers;

/// <summary>
/// Comp Ticket (U-17): the NEXT card you play generates Amount Energy.
/// The power is applied while Comp Ticket itself is being played, so it is already on the player when that same
/// play reaches AfterCardPlayed. Only plays that START while the power is on the player are armed (in
/// BeforeCardPlayed), the same pattern Crowd Pleaser uses, so the ticket can no longer pay out on its own play.
/// </summary>
public class CompTicketPower() : SparklePower
{
    private sealed class Data
    {
        public readonly HashSet<CardPlay> Armed = new(ReferenceEqualityComparer.Instance);
    }

    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Single;

    protected override object? InitInternalData() => new Data();

    private Data State => GetInternalData<Data>();

    public override Task BeforeCardPlayed(CardPlay cardPlay)
    {
        if (cardPlay.IsFirstInSeries && cardPlay.Card.Owner.Creature == Owner)
            State.Armed.Add(cardPlay);

        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!State.Armed.Remove(cardPlay))
            return;

        var energy = decimal.ToInt32(Amount);

        Flash();
        await PlayerCmd.GainEnergy(energy, cardPlay.Card.Owner);
        await PowerCmd.Remove(this);
    }
}
