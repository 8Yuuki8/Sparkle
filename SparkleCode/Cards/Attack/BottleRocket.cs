using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Sparkle.SparkleCode.KeywordLogic;
using Sparkle.SparkleCode.MaskSystem;

namespace Sparkle.SparkleCode.Cards.Attack;

public class BottleRocket() : SparkleCard(0,
    CardType.Attack, CardRarity.Uncommon,
    TargetType.RandomEnemy)
{
    // Index: U-11
    
    private const decimal BASE_POP = 1m;
    private const decimal UPG_VAL = 1m;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new PopCountVar(BASE_POP)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (ExhaustCount > 0)
        {
            await PopLogic.Resolve(choiceContext, play, DynamicVars.PopCount.IntValue + ExhaustCount);
        }
        await PopLogic.Resolve(choiceContext, play, DynamicVars.PopCount.IntValue);

    }

    protected override void OnUpgrade()
    {
        DynamicVars.PopCount.UpgradeValueBy(UPG_VAL);
    }

    private int ExhaustCount
    {
        get
        {
            return CombatManager.Instance.History.Entries.OfType<CardExhaustedEntry>().
                Count(e => e.Actor == this.Owner.Creature);
        }
    }
}