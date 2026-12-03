using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Sparkle.SparkleCode.KeywordLogic;
using Sparkle.SparkleCode.MaskSystem;

namespace Sparkle.SparkleCode.Cards.Attack;

public class Reprise() : SparkleCard(1,
    CardType.Attack, CardRarity.Uncommon,
    TargetType.RandomEnemy)
{
    // Index: U-05
    
    private const decimal BASE_VAL = 6m;
    private const decimal BASE_POP = 2m;
    private const decimal BLOCK_UPG_VAL = 3m;
    private const decimal POP_UPG_VAL = 1m;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new PopCountVar(BASE_POP),
        new BlockVar(BASE_VAL, ValueProp.Move),
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await PopLogic.Resolve(choiceContext, play, DynamicVars.PopCount.IntValue);
        await CommonActions.CardBlock(this, DynamicVars.Block, play);

    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(BLOCK_UPG_VAL);
        DynamicVars.PopCount.UpgradeValueBy(POP_UPG_VAL);
    }
}