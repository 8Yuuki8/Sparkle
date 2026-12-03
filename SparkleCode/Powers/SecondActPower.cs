using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using Sparkle.SparkleCode.MaskSystem;

namespace Sparkle.SparkleCode.Powers;

/// <summary>
/// U-32 Second Act: whenever you play a Trick card, draw cards (Amount of them).
/// </summary>
public sealed class SecondActPower : SparklePower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var player = Owner.Player;
        if (player == null || cardPlay.Card.Owner != player)
            return;

        // Counts once per card played, so a replayed Trick card does not draw again. Trick is read from the card's
        // current keywords, so a card that gained it this turn (Sleight of Hand, Double Act) counts as well.
        if (!cardPlay.IsFirstInSeries || !cardPlay.Card.Keywords.Contains(SparkleKeywords.Trick))
            return;

        Flash();
        await CardPileCmd.Draw(choiceContext, Amount, player);
    }
}
