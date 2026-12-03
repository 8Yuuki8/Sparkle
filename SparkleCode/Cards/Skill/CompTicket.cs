using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Sparkle.SparkleCode.Powers;

namespace Sparkle.SparkleCode.Cards.Skill;

public class CompTicket() : SparkleCard(0,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.Self)
{
    // Index: U-17
    
    private const int SHOWING_ICON = 1;
    private const int SHOWING_UPG = 1;
    private const decimal BASE_VAL = 1m;
    private const decimal UPG_VAL = 1m;

    public override HashSet<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust]; 
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new EnergyVar(SHOWING_ICON),
        new PowerVar<CompTicketPower>(BASE_VAL)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.ApplySelf<CompTicketPower>(choiceContext, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Power<CompTicketPower>().UpgradeValueBy(UPG_VAL);
        DynamicVars.Energy.UpgradeValueBy(SHOWING_UPG);
    }
}