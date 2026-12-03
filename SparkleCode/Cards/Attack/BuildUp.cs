using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Sparkle.SparkleCode.KeywordLogic;
using Sparkle.SparkleCode.MaskSystem;

namespace Sparkle.SparkleCode.Cards.Skill;

public class BuildUp() : SparkleCard(1,
    CardType.Attack, CardRarity.Uncommon,
    TargetType.RandomEnemy)
{
    // Index: U-12
    
    private const decimal BASE_LAUGH_VAL = 2m;
    private const decimal LAUGH_TURNS_VAL = 2m;
    private const decimal BASE_POP_VAL = 2m;
    private const decimal UPG_VAL = 1m;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new PopCountVar(BASE_POP_VAL),
        new LaughAddVar(BASE_LAUGH_VAL)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        
        MaskSingleton.AddTimedLaughBonus(play.Player, DynamicVars.LaughAdd.IntValue, (int)LAUGH_TURNS_VAL);
        await PopLogic.Resolve(choiceContext, play, DynamicVars.PopCount.IntValue);

    }

    protected override void OnUpgrade()
    {
        DynamicVars.PopCount.UpgradeValueBy(UPG_VAL);
        DynamicVars.LaughAdd.UpgradeValueBy(UPG_VAL);
    }
}