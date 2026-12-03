using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Sparkle.SparkleCode.Cards.Attack;

public class HeckleBack() : SparkleCard(1,
    CardType.Attack, CardRarity.Uncommon,
    TargetType.AnyEnemy)
{
    // Index: U-03
    
    private const decimal BASE_VAL = 9m;
    private const decimal BASE_VUL = 1m;
    private const decimal UPG_VAL = 3m;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(BASE_VAL, ValueProp.Move),
        new PowerVar<VulnerablePower>(BASE_VUL)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        await CommonActions.CardAttack(this, play).Execute(choiceContext);
        await CommonActions.Apply<VulnerablePower>(choiceContext, play.Target, this, DynamicVars.Vulnerable.IntValue);

    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(UPG_VAL);
    }
}