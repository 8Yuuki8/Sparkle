using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.GameInfo.Objects;
using Sparkle.SparkleCode.Cards;
using Sparkle.SparkleCode.Character;

namespace Sparkle.SparkleCode.Cards.Skill;

public class BurnTheScript() : SparkleCard(0,
    CardType.Skill, CardRarity.Common,
    TargetType.Self)
{
    // Index: C-15
    
    private const int BASE_VAL = 1;
    private const int UPG_VAL = 1;

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new EnergyVar(BASE_VAL)
        
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var prefs = new CardSelectorPrefs(CardSelectorPrefs.ExhaustSelectionPrompt, 1);
        CardModel? card = (await CardSelectCmd.FromHand(choiceContext, Owner, prefs,null,this)).FirstOrDefault();
        if (card != null)
        {
            await CardCmd.Exhaust(choiceContext, card);
        }

        await PlayerCmd.GainEnergy(DynamicVars.Energy.BaseValue, Owner);

    }

    protected override void OnUpgrade()
    {
        DynamicVars.Energy.UpgradeValueBy(UPG_VAL);
    }
}