using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Sparkle.SparkleCode.MaskSystem;
using Sparkle.SparkleCode.Powers;

namespace Sparkle.SparkleCode.Cards.Power;

public class SecondAct() : SparkleCard(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    // Index: U-32

    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(1)];

    // The text names Trick without the card carrying the keyword, so its tip is added by hand.
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [.. base.ExtraHoverTips, HoverTipFactory.FromKeyword(SparkleKeywords.Trick)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // One number drives both the immediate draw and the per-Trick draw.
        await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.BaseValue, Owner);
        await PowerCmd.Apply<SecondActPower>(
            choiceContext, Owner.Creature, DynamicVars.Cards.BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}
