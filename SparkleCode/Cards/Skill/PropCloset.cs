using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using Sparkle.SparkleCode.Cards;
using Sparkle.SparkleCode.MaskSystem;
using Sparkle.SparkleCode.Powers;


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

    // "0-cost" is defined once, by Crowd Pleaser. Role cards have Energy cost -1, so they would pass that test: skip them.
    private static bool IsEligible(CardModel card)
        => !RoleCardPatches.IsRoleCard(card) && CrowdPleaserPower.IsZeroCost(card);

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        // The card text says Draw Pile (this used to read the Exhaust Pile), and only 0-cost cards can be chosen.
        var draw = PileType.Draw.GetPile(Owner);
        var room = CardPile.MaxCardsInHand - PileType.Hand.GetPile(Owner).Cards.Count;
        var remaining = Math.Min(DynamicVars.Cards.IntValue, room);

        while (remaining > 0)
        {
            // Read the pile again every round: the previous pick has already left it.
            var options = draw.Cards.Where(IsEligible).ToList();
            if (options.Count == 0)
                return;

            // Nothing left to decide: take everything that qualifies.
            if (options.Count <= remaining)
            {
                await CardPileCmd.Add(options, PileType.Hand);
                return;
            }

            var picked = await CardSelectCmd.FromChooseACardScreen(choiceContext, options, Owner);
            if (picked == null)
                return;

            await CardPileCmd.Add(picked, PileType.Hand);
            remaining--;
        }
        
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Cards.UpgradeValueBy(UPG_VAL);
    }
}
