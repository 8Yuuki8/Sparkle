using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Sparkle.SparkleCode.Cards.Attack;

public class ShoulderCheck() : SparkleCard(1,
    CardType.Attack, CardRarity.Uncommon,
    TargetType.AnyEnemy)
{
    // Index: U-02
    
    private const decimal BASE_VAL = 4m;
    private const decimal BASE_STR = 1m;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(BASE_VAL, ValueProp.Move),
        new PowerVar<StrengthPower>(BASE_STR)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        await CommonActions.CardAttack(this, play).Execute(choiceContext);
        await CommonActions.ApplySelf<StrengthPower>(choiceContext, this);

    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}