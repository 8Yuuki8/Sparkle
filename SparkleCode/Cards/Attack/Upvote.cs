using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Sparkle.SparkleCode.Cards.Attack;

public class Upvote() : SparkleCard(0, CardType.Attack,
    CardRarity.Common, TargetType.AnyEnemy)
{
    // Index: C-07
    
    private const decimal BASE_VAL = 10m;
    private const decimal HP_LOSS = 3m;
    private const decimal UPG_HP_LOSS = -2m;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(BASE_VAL, ValueProp.Move),
        new HpLossVar(HP_LOSS)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        await CommonActions.CardAttack(this, play).Execute(choiceContext);
        await CreatureCmd.Damage(choiceContext, this.Owner.Creature, DynamicVars.HpLoss.BaseValue, ValueProp.Move | ValueProp.Unblockable | ValueProp.Unpowered, this, play);   
    }

    protected override void OnUpgrade()
    {
        DynamicVars.HpLoss.UpgradeValueBy(UPG_HP_LOSS);
    }
}