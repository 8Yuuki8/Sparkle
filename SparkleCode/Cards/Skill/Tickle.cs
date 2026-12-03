using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Sparkle.SparkleCode.Cards;
using Sparkle.SparkleCode.MaskSystem;

namespace Sparkle.SparkleCode.Cards.Skill;

public class Tickle() : SparkleCard(0, CardType.Skill,
    CardRarity.Uncommon, TargetType.None)
{
    // Index: U-28
    
    private const decimal BASE_VAL = 2m;
    private const decimal UPG_VAL = 1m;

    public override HashSet<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new LaughAddVar(BASE_VAL)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var handCards = PileType.Hand.GetPile(Owner).Cards.Count == 0;
        if (!handCards)
            return;
        
        var prefs = new CardSelectorPrefs(SelectionScreenPrompt, DynamicVars.Cards.IntValue);
        var selectableCards = await CardSelectCmd.FromHand(choiceContext, Owner, prefs, null, this);

        var selectedCard = selectableCards.FirstOrDefault();
        await CardCmd.Exhaust(choiceContext, selectedCard!);

        MaskSingleton.AddLaughBonus(Owner, DynamicVars.LaughAdd.IntValue);
        
    }

    protected override void OnUpgrade()
    {
        DynamicVars.LaughAdd.UpgradeValueBy(UPG_VAL);
    }
}