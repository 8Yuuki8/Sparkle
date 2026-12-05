using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using Sparkle.SparkleCode.Cards;

namespace Sparkle.SparkleCode.Cards.Skill;

public class Understudy() : SparkleCard(1,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.Self)
{
    // Index: U-18
    
    private const int BASE_VAL = 1;
    private const int UPG_VAL = 1;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new CardsVar(BASE_VAL)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        // "Up to N": the upgrade asks for two cards, and every chosen card is moved (it used to move only the first).
        var exhaust = PileType.Exhaust.GetPile(Owner);
        var room = CardPile.MaxCardsInHand - PileType.Hand.GetPile(Owner).Cards.Count;
        var maxCount = Math.Min(DynamicVars.Cards.IntValue, Math.Min(room, exhaust.Cards.Count));
        if (maxCount <= 0)
            return;

        CardSelectorPrefs prefs = new CardSelectorPrefs(SelectionScreenPrompt, 0, maxCount);
        var cards = (await CardSelectCmd.FromCombatPile(choiceContext, exhaust, Owner, prefs)).ToList();
        if (cards.Count == 0)
            return;

        await CardPileCmd.Add(cards, PileType.Hand);
        
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Cards.UpgradeValueBy(UPG_VAL);
        EnergyCost.UpgradeBy(-1);
    }
}
