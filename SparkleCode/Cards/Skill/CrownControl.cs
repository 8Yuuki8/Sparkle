using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using Sparkle.SparkleCode.Cards;

namespace Sparkle.SparkleCode.Cards.Skill;

public class CrownControl() : SparkleCard(1,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.AllEnemies)
{
    // Index: U-14
    
    private const decimal BASE_VAL = 5m;
    private const decimal BASE_VULN_VAL = 1m;
    private const decimal BASE_WEAK_VAL = 1m;
    private const decimal UPG_VAL = 3m;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new BlockVar(BASE_VAL, ValueProp.Move),
        new PowerVar<VulnerablePower>(BASE_VULN_VAL),
        new PowerVar<WeakPower>(BASE_WEAK_VAL),
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        // An AllEnemies card is played without a target, so play.Target is always null here:
        // both debuffs go on every hittable enemy explicitly.
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);

        var enemies = CombatState!.HittableEnemies;
        await PowerCmd.Apply<VulnerablePower>(
            choiceContext, enemies, DynamicVars.Vulnerable.BaseValue, Owner.Creature, this);
        await PowerCmd.Apply<WeakPower>(
            choiceContext, enemies, DynamicVars.Weak.BaseValue, Owner.Creature, this);

    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(UPG_VAL);
    }
}
