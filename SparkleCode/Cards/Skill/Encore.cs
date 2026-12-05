using BaseLib.Extensions;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Sparkle.SparkleCode.Cards;
using Sparkle.SparkleCode.MaskSystem;

namespace Sparkle.SparkleCode.Cards.Skill;

public class Encore() : SparkleCard(0, CardType.Skill,
    CardRarity.Uncommon, TargetType.None)
{
    // Index: U-16

    private const int BASE_VAL = 1;
    private const int UPG_VAL = 1;

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new MaskedAddVar(BASE_VAL)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        // TargetType.None: play.Target is null, so the stacks go on the owner explicitly.
        await MaskedPower.AddStacks(
            choiceContext, Owner.Creature, DynamicVars.MaskedAdd.IntValue, Owner.Creature, this);

    }

    protected override bool IsPlayable => Owner.HasPower<MaskedPower>();

    protected override void OnUpgrade()
    {
        DynamicVars.MaskedAdd.UpgradeValueBy(UPG_VAL);
    }
}
