using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Sparkle.SparkleCode.KeywordLogic;
using Sparkle.SparkleCode.MaskSystem;

namespace Sparkle.SparkleCode.Cards.Attack;

public class Firecracker() : SparkleCard(1,
    CardType.Attack, CardRarity.Common,
    TargetType.RandomEnemy)
{
    // Index: C-04
    
    private const decimal POP_COUNT = 1m;
    private const decimal UPG_VAL = 1m;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new PopCountVar(POP_COUNT)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        await PopLogic.Resolve(choiceContext, play);
    }
    
    protected override void OnUpgrade()
    {
        DynamicVars.PopCount.UpgradeValueBy(UPG_VAL);
    }
}