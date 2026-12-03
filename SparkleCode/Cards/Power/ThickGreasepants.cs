using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using Sparkle.SparkleCode.Powers;

namespace Sparkle.SparkleCode.Cards.Power;

public sealed class ThickGreasepaint() : SparkleCard(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    // Index: U-29
    // Every 4th Kick or Defend you play, add a copy of it into your Hand without Exhaust. All of the logic is in
    // ThickGreasepaintPower; the card only applies it.

    // The text mentions Exhaust without having it.
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromKeyword(CardKeyword.Exhaust)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<ThickGreasepaintPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);
    }

    // Upgrade: Innate.
    protected override void OnUpgrade() => AddKeyword(CardKeyword.Innate);
}