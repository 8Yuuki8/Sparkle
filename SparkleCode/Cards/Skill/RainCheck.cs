using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Sparkle.SparkleCode.Cards;

namespace Sparkle.SparkleCode.Cards.Skill;

public class RainCheck() : SparkleCard(0,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.None)
{
    // Index: U-23
    
    private const int BASE_VAL = 3;
    // UpgradeValueBy ADDS this to the base value: 3 + 1 = 4 (it was 4, which made the upgrade give 7 Energy).
    private const int UPG_VAL = 1;

    public override HashSet<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust, CardKeyword.Retain];
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new EnergyVar(BASE_VAL)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await PlayerCmd.GainEnergy(DynamicVars.Energy.BaseValue, Owner);

    }

    protected override void OnUpgrade()
    {
        DynamicVars.Energy.UpgradeValueBy(UPG_VAL);
    }
}
