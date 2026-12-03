using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Sparkle.SparkleCode.Cards;
using Sparkle.SparkleCode.Character;
using Sparkle.SparkleCode.KeywordLogic;
using Sparkle.SparkleCode.MaskSystem;

namespace Sparkle.SparkleCode.Cards.Skill;

public class LightTheFuse() : SparkleCard(0,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.Self)
{
    // Index: U-22
    
    private const int BASE_ENERGY = 3;
    private const int EXHAUST_CARDS = 1;
    private const decimal POP_VAL = 2m;
    private const decimal UPG_VAL = 1m;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new EnergyVar(BASE_ENERGY),
        new PopCountVar(POP_VAL),
        new CardsVar(EXHAUST_CARDS)
    ];
    
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var baseCards = PileType.Hand.GetPile(Owner).Cards.
            Where(c => c.Tags.Contains(SparkleCardTags.BaseDeck)).
            ToList();
        if (baseCards.Count == 0)
            return;
        var card = await CardSelectCmd.FromChooseACardScreen(choiceContext, baseCards, Owner);
        
        await CardCmd.Exhaust(choiceContext, card!);
        await PlayerCmd.GainEnergy(DynamicVars.Energy.BaseValue, Owner);
        await PopLogic.Resolve(choiceContext, play, DynamicVars.PopCount.IntValue);
        
    }

    protected override void OnUpgrade()
    {
        DynamicVars.PopCount.UpgradeValueBy(UPG_VAL);
    }
}