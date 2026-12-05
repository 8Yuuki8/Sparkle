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
        // One Pop event: the base hits, plus one more hit for each card Exhausted this combat.
        // (It used to Pop "base + exhausted" and then "base" again as a second event.)
        await PopLogic.Resolve(choiceContext, play, DynamicVars.PopCount.IntValue + ExhaustCount);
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
