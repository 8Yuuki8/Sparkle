using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Sparkle.SparkleCode.Cards;


namespace Sparkle.SparkleCode.Cards.Skill;

public class PropCloset() : SparkleCard(1,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.Self)
{
    // Index: U-19
    
    private const int BASE_VAL = 2;
    private const int UPG_VAL = 1;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new CardsVar(BASE_VAL)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var selectCount = Math.Min(DynamicVars.Cards.IntValue, CardPile.MaxCardsInHand - PileType.Hand.GetPile(Owner).Cards.Count);
        if (selectCount > 0)
        {
            CardSelectorPrefs prefs = new CardSelectorPrefs(SelectionScreenPrompt, DynamicVars.Cards.IntValue);
            var cards =
                (await CardSelectCmd.FromCombatPile(choiceContext, PileType.Exhaust.GetPile(Owner), Owner, prefs))
                .Where(c => c.EnergyCost.GetAmountToSpend() == 0);
            await CardPileCmd.Add(cards, PileType.Hand);
        }
        
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Cards.UpgradeValueBy(UPG_VAL);
    }
}