using BaseLib.Abstracts;
using BaseLib.Extensions;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using Sparkle.SparkleCode.MaskSystem;

namespace Sparkle.SparkleCode.Powers;

/// <summary>
/// Thick Greasepaint (U-29): every 4th Kick or Defend you play adds a copy of it to your Hand, without Exhaust.
///  - Kick and Defend share one count. It carries over between turns and starts at 0 when the power is applied
///    (powers end with the combat, so it starts at 0 every combat too).
///  - "Kick or Defend" is the same test Everveil uses (IMaskTarget). Fake Kick, Fake Defend, Rising Star and Comet
///    do not implement it, so they do not count.
///  - A card counts once however often it replays, and a dupe (a duplicated play) never counts.
///  - The copy is a CreateClone() of the played card without Exhaust, so Everveil gives it Exhaust again when it is played.
///  - Amount is the number of copies per trigger, so a second Thick Greasepaint adds a second copy.
/// </summary>
public sealed class ThickGreasepaintPower : SparklePower, IHasSecondAmount
{
    /// <summary>Kicks and Defends played per copy.</summary>
    private const int Interval = 4;

    // Vanilla's JugglingPower keeps its counter the same way (a private Data object behind InitInternalData).
    private sealed class Data
    {
        /// <summary>Kicks and Defends played since the last copy, 0 to Interval - 1.</summary>
        public int Progress;
    }

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    protected override object? InitInternalData() => new Data();

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromKeyword(CardKeyword.Exhaust)];

    /// <summary>BaseLib's second amount label on the power icon: progress towards the next copy, "2/4".</summary>
    public string GetSecondAmount() => $"{GetInternalData<Data>()?.Progress ?? 0}/{Interval}";

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var card = cardPlay.Card;
        if (cardPlay.Player.Creature != Owner || !IsCounted(card, cardPlay))
            return;

        var data = GetInternalData<Data>();
        data.Progress++;
        if (data.Progress < Interval)
        {
            this.InvokeSecondAmountChanged();
            return;
        }

        data.Progress = 0;
        this.InvokeSecondAmountChanged();
        Flash();

        for (var copies = 0; copies < Amount; copies++)
        {
            var copy = card.CreateClone();

            // "Without Exhaust, even if the original had it". The Exhaust normally comes from Everveil, which gives
            // it again when the copy is played.
            copy.RemoveKeyword(CardKeyword.Exhaust);

            // A Trick granted "this turn" (Sleight of Hand) is tracked per card by TemporaryTrick, which would never
            // take it off a copy, so the copy would keep it for the rest of the combat. Only the canonical Trick stays.
            if (copy.Keywords.Contains(SparkleKeywords.Trick) && !copy.CanonicalKeywords.Contains(SparkleKeywords.Trick))
                copy.RemoveKeyword(SparkleKeywords.Trick);

            // (card, pile, creator, position) is the signature from game version 1.0.4 on, the same one that
            // PowerCmd.Apply(choiceContext, ...) belongs to.
            await CardPileCmd.AddGeneratedCardToCombat(copy, PileType.Hand, cardPlay.Player, CardPilePosition.Bottom);
        }
    }

    private static bool IsCounted(CardModel card, CardPlay cardPlay)
        => cardPlay.IsFirstInSeries                              // a replayed card counts once
           && !card.IsDupe                                       // and so does a duplicate of it
           && card is IMaskTarget { InteractsWithMask: true };   // the starter Kick and Defend, as in Everveil
}