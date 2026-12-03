using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using Sparkle.SparkleCode.Cards;

namespace Sparkle.SparkleCode.Cards.Skill;

public class WaitInTheWings() : SparkleCard(2,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.None)
{
    // Index: U-21
    
    private const decimal BASE_VAL = 11m;
    private const decimal UPG_VAL = 4m;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new BlockVar(BASE_VAL, ValueProp.Move)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.CardBlock(this, play);
        await PowerCmd.Apply<RetainHandPower>(choiceContext, Owner.Creature, 1M, Owner.Creature, this);
        
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(UPG_VAL);
    }
}