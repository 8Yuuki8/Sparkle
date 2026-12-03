using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using Sparkle.SparkleCode.KeywordLogic;
using Sparkle.SparkleCode.MaskSystem;

namespace Sparkle.SparkleCode.Cards.Skill;

public class SleightOfHand() : SparkleCard(1,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.Self)
{
    // Index: U-27
    
    private const int BASE_VAL = 1;
    
    public override HashSet<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new CardsVar(BASE_VAL)
    ];
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromKeyword(SparkleKeywords.Trick)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var nonTrickCards = PileType.Hand.GetPile(Owner).Cards
            .Where(c => !c.Keywords.Contains(SparkleKeywords.Trick) && c.Type == CardType.Attack);
        
        if (!nonTrickCards.Any())
            return;

        var prefs = new CardSelectorPrefs(SelectionScreenPrompt, DynamicVars.Cards.IntValue);
        
        var selectableCards = await CardSelectCmd.FromHand(choiceContext, Owner, prefs, card =>
                !card.Keywords.Contains(SparkleKeywords.Trick)
                && card.Type == CardType.Attack,
            this
        );

        var selectedCard = selectableCards.FirstOrDefault();
        await CardCmd.Exhaust(choiceContext, selectedCard!);
        TemporaryTrick.Apply(selectedCard!);
    }
    
    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}