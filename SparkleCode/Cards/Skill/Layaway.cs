using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using Sparkle.SparkleCode.Cards;
using Sparkle.SparkleCode.Character;

namespace Sparkle.SparkleCode.Cards.Skill;

public class Layaway() : SparkleCard(1, CardType.Skill,
    CardRarity.Common, TargetType.Self)
{
    // Index: C-18
    
    private const decimal BASE_VAL = 5m;
    private const int ENERGY = 1;
    private const decimal UPG_VAL = 3m;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new BlockVar(BASE_VAL, ValueProp.Move),
        new EnergyVar(ENERGY)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.CardBlock(this, DynamicVars.Block, play);
        await CommonActions.Apply<EnergyNextTurnPower>(choiceContext, this, play);

    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(UPG_VAL);
    }
}