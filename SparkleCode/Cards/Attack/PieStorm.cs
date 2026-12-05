using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Sparkle.SparkleCode.MaskSystem;

namespace Sparkle.SparkleCode.Cards.Attack;

public class PieStorm() : SparkleCard(1,
    CardType.Attack, CardRarity.Uncommon,
    TargetType.AllEnemies)
{
    // Index: U-08
    
    private const decimal BASE_VAL = 8m;
    private const decimal UPG_VAL = 2m;

    public override HashSet<CardKeyword> CanonicalKeywords => [SparkleKeywords.Trick];
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(BASE_VAL, ValueProp.Move)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        // An AllEnemies card is played without a target (CardModel.IsValidTarget only accepts null for it), so
        // play.Target is always null here. Attack every enemy directly instead of null-checking a target.
        // FromCard keeps this card as the damage source, which is what Trick looks at.
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, play)
            .TargetingAllOpponents(CombatState!)
            .Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(UPG_VAL);
    }
}
