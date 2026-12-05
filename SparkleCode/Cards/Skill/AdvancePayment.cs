using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Sparkle.SparkleCode.Cards;
using Sparkle.SparkleCode.Powers;

namespace Sparkle.SparkleCode.Cards.Skill;

public class AdvancePayment() : SparkleCard(0,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.Self)
{
    // Index: U-25
    
    private const int BASE_VAL = 2;
    private const decimal BASE_TAX = 1;

    // Deck Map: "Gain 2 Energy. Next turn, gain 1 less Energy. Exhaust."
    public override HashSet<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new EnergyVar(BASE_VAL)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await PlayerCmd.GainEnergy(DynamicVars.Energy.BaseValue, Owner);

        // EnergyNextTurnPower is a bonus (it gives Energy), so "1 less" needs its own debuff.
        await PowerCmd.Apply<AdvancePaymentPower>
            (choiceContext, Owner.Creature, BASE_TAX, Owner.Creature, this);

    }

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Retain);
    }
}
