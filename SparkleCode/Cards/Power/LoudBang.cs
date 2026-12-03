using BaseLib.Extensions;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Sparkle.SparkleCode.MaskSystem;
using Sparkle.SparkleCode.Powers;

namespace Sparkle.SparkleCode.Cards.Power;

public sealed class LoudBang() : SparkleCard(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    // Index: U-36
    // Pop deals 2 additional damage (upgrade: 3). The bonus is applied by PopLogic through LoudBangPower.

    // Card text: {LoudBangPower:diff()}. The upgrade adds +1 to it, and the same number becomes the power's Amount.
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<LoudBangPower>(2m)];

    // The text mentions Pop, but this card must NOT get the Pop keyword: MaskSingleton pops every card that has it.
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromKeyword(SparkleKeywords.Pop)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<LoudBangPower>(
            choiceContext, Owner.Creature, DynamicVars.Power<LoudBangPower>().BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade() => DynamicVars.Power<LoudBangPower>().UpgradeValueBy(1m);
}