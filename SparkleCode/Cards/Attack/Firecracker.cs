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
        // A RandomEnemy card is played without a target, so play.Target is null (PopLogic rolls its own targets).
        // The hit count must be passed in: Resolve(choiceContext, play) alone always pops once, which made the
        // upgrade (PopCount +1) do nothing.
        await PopLogic.Resolve(choiceContext, play, DynamicVars.PopCount.IntValue);
    }
    
    protected override void OnUpgrade()
    {
        DynamicVars.PopCount.UpgradeValueBy(UPG_VAL);
    }
}
