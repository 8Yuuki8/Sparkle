using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Sparkle.SparkleCode.Cards;
using Sparkle.SparkleCode.Character;
using Sparkle.SparkleCode.MaskSystem;

namespace Sparkle.SparkleCode.Cards.Skill;

public class Giggle() : SparkleCard(0, CardType.Skill,
    CardRarity.Common, TargetType.None)
{
    // Index: U-20
    
    private const decimal BASE_ADD_LAUGH = 2m;
    private const decimal UPG_VAL = 1m;
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new LaughAddVar(BASE_ADD_LAUGH)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        MaskSingleton.AddTemporaryLaughBonus(Owner, DynamicVars.LaughAdd.IntValue);
        
    }

    protected override void OnUpgrade()
    {
        DynamicVars.LaughAdd.UpgradeValueBy(UPG_VAL);
    }
}