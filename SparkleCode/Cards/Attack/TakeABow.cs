using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Sparkle.SparkleCode.Cards.Attack;

public class TakeABow() : SparkleCard(1,
    CardType.Attack, CardRarity.Uncommon,
    TargetType.AnyEnemy)
{
    // Index: U-04
    
    private const decimal BASE_VAL = 4m;
    private const int BASE_ENERGY = 1;
    private const decimal UPG_VAL = 1m;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(BASE_VAL, ValueProp.Move),
        new EnergyVar(BASE_ENERGY)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        await CommonActions.CardAttack(this, play).Execute(choiceContext);
        await PowerCmd.Apply<EnergyNextTurnPower>(choiceContext, Owner.Creature, DynamicVars.Energy.BaseValue, Owner.Creature, this);

    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(UPG_VAL);
    }
}