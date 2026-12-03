using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using Sparkle.SparkleCode.Cards;

namespace Sparkle.SparkleCode.Cards.Skill;

public class AdvancePayment() : SparkleCard(0,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.Self)
{
    // Index: U-25
    
    private const int BASE_VAL = 2;
    private const decimal BASE_TAX = 1;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new EnergyVar(BASE_VAL)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await PlayerCmd.GainEnergy(DynamicVars.Energy.BaseValue, Owner);
        await PowerCmd.Apply<EnergyNextTurnPower>
            (choiceContext, Owner.Creature, BASE_TAX, Owner.Creature, this);

    }

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Retain);
    }
}