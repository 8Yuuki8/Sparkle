using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using Sparkle.SparkleCode.Cards;
using Sparkle.SparkleCode.Character;

namespace Sparkle.SparkleCode.Cards.Skill;

public class Spotlight() : SparkleCard(1,
    CardType.Skill, CardRarity.Common,
    TargetType.AnyEnemy)
{
    // Index: C-19
    
    private const decimal BASE_VAL = 5m;
    private const decimal BASE_VULN = 2m;
    private const decimal UPG_VAL = 3m;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new BlockVar(BASE_VAL, ValueProp.Move),
        new PowerVar<VulnerablePower>(BASE_VULN)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        await CommonActions.CardBlock(this, DynamicVars.Block, play);
        await CommonActions.Apply<VulnerablePower>(choiceContext, play.Target, this, DynamicVars.Vulnerable.IntValue);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(UPG_VAL);
    }
}