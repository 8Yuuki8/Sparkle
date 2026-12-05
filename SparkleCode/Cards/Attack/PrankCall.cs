using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using Sparkle.SparkleCode.MaskSystem;

namespace Sparkle.SparkleCode.Cards.Attack;

public class PrankCall() : SparkleCard(1,
    CardType.Attack, CardRarity.Uncommon,
    TargetType.AnyEnemy)
{
    // Index: U-09
    
    private const decimal BASE_WEAK_VAR = 1m;
    private const decimal BASE_VAL = 8m;
    private const decimal UPG_VAL = 4m;

    public override HashSet<CardKeyword> CanonicalKeywords => [SparkleKeywords.Trick];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new PowerVar<WeakPower>(BASE_WEAK_VAR),
        new DamageVar(BASE_VAL, ValueProp.Move)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        // Weak goes on first, so Trick already sees a Weak target when the damage is calculated.
        await CommonActions.Apply<WeakPower>(choiceContext, play.Target, this, DynamicVars.Weak.BaseValue);
        await CommonActions.CardAttack(this, play).Execute(choiceContext);

    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(UPG_VAL);
    }
}
