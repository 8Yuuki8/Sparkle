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

    // Only Attacks that do not already have Trick can be chosen.
    private static bool IsValidChoice(CardModel card)
        => card.Type == CardType.Attack && !card.Keywords.Contains(SparkleKeywords.Trick);

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (!PileType.Hand.GetPile(Owner).Cards.Any(IsValidChoice))
            return;

        var prefs = new CardSelectorPrefs(SelectionScreenPrompt, DynamicVars.Cards.IntValue);
        var selectedCard = (await CardSelectCmd.FromHand(choiceContext, Owner, prefs, IsValidChoice, this))
            .FirstOrDefault();
        if (selectedCard == null)
            return;

        // Sleight of Hand exhausts itself (the keyword above). The chosen card is NOT exhausted, it only gains Trick
        // for this turn; TemporaryTrick takes it off again at the end of the turn.
        TemporaryTrick.Apply(selectedCard);
    }
    
    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}
