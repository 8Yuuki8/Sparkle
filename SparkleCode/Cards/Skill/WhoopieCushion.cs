using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using Sparkle.SparkleCode.Cards;
using Sparkle.SparkleCode.Character;

namespace Sparkle.SparkleCode.Cards.Skill;

public class WhoopieCushion() : SparkleCard(0,
    CardType.Skill, CardRarity.Common,
    TargetType.AllEnemies)
{
    // Index: C-14
    
    private const decimal BASE_VAL = 5m;
    private const decimal UPG_VAL = 3m;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new BlockVar(BASE_VAL, ValueProp.Move),
        new PowerVar<WeakPower>(1)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        await CommonActions.CardBlock(this, DynamicVars.Block, play);
        await CommonActions.Apply<WeakPower>(choiceContext, this, play);

    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(UPG_VAL);
    }
}