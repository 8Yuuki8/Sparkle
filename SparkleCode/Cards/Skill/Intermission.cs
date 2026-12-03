using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Sparkle.SparkleCode.Cards;

namespace Sparkle.SparkleCode.Cards.Skill;

public class Intermission() : SparkleCard(1,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.None)
{
    // Index: U-20
    
    private const int BASE_VAL = 2;
    private const int UPG_VAL = 1;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new CardsVar(BASE_VAL)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CardPileCmd.Shuffle(choiceContext, Owner);
        await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.BaseValue, Owner);

    }

    protected override void OnUpgrade()
    {
        DynamicVars.Cards.UpgradeValueBy(UPG_VAL);
    }
}