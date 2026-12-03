using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Sparkle.SparkleCode.KeywordLogic;
using Sparkle.SparkleCode.MaskSystem;

namespace Sparkle.SparkleCode.Cards.Attack;

public class RomanCandle() : SparkleCard(2,
    CardType.Attack, CardRarity.Uncommon,
    TargetType.RandomEnemy)
{
    // Index: U-10
    
    private const decimal BASE_POP = 4m;
    private const decimal UPG_VAL = 1m;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new PopCountVar(BASE_POP)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await PopLogic.Resolve(choiceContext, play, DynamicVars.PopCount.IntValue);

    }

    protected override void OnUpgrade()
    {
        DynamicVars.PopCount.UpgradeValueBy(UPG_VAL);
    }
}