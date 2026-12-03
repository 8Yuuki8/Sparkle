using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Sparkle.SparkleCode.Cards;
using Sparkle.SparkleCode.Character;
using Sparkle.SparkleCode.MaskSystem;

namespace Sparkle.SparkleCode.Cards.Skill;

public class Rehearse() : SparkleCard(0,
    CardType.Skill, CardRarity.Common,
    TargetType.None)
{
    // Index: C-17
    
    private const int BASE_ADD_LV = 1;
    private const int UPG_VAL = 1;

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new RoleLvAddVar(BASE_ADD_LV)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        MaskSingleton.AddLevel(Owner, DynamicVars.RoleLvAdd.IntValue);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.RoleLvAdd.UpgradeValueBy(UPG_VAL);
    }
}