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

public class PropBox() : SparkleCard(1,
    CardType.Skill, CardRarity.Common,
    TargetType.None)
{
    // Index: C-12
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new CardsVar(1)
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
        CardCmd.PreviewCardPileAdd(await CardPileCmd.AddGeneratedCardsToCombat(cards, PileType.Hand, Owner));
    }

    protected override void OnUpgrade()
    {

    }
}