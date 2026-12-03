using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Sparkle.SparkleCode.Cards.Attack;

public class BringDownTheHouse() : SparkleCard(2,
    CardType.Attack, CardRarity.Uncommon,
    TargetType.AllEnemies)
{
    // Index: U-01
    
    private const decimal BASE_VAL = 12m;
    private const decimal UPG_VAL = 4m;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(BASE_VAL, ValueProp.Move)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.CardAttack(this, play).Execute(choiceContext);

    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(UPG_VAL);
    }
}