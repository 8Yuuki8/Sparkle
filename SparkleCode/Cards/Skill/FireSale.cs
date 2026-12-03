using System.Linq;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using Sparkle.SparkleCode.Cards;
using Sparkle.SparkleCode.Cards.Attack;
using Sparkle.SparkleCode.Character;

namespace Sparkle.SparkleCode.Cards.Skill;

public class FireSale() : SparkleCard(1,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.Self)
{
    // Index: U-24
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new CardsVar(3)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        IEnumerable<CardModel> cards = Kick.Create(Owner, DynamicVars.Cards.IntValue, CombatState!).
            Concat<CardModel>(Defend.Create(Owner, DynamicVars.Cards.IntValue, CombatState!)).
            ToList();

        if (IsUpgraded)
        {
            foreach (var card in cards)
            {
                CardCmd.Upgrade(card);
            }
        }
        CardCmd.PreviewCardPileAdd(await CardPileCmd.AddGeneratedCardsToCombat(cards, PileType.Draw, Owner));
        CardCmd.PreviewCardPileAdd(await CardPileCmd.AddGeneratedCardsToCombat(cards, PileType.Discard, Owner));

    }
/// <summary>
/// upgrade under playtesting could be changed to costing 0 instead
/// </summary>
    protected override void OnUpgrade()
    {
        
    }
}