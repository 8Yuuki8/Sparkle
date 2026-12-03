using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using Sparkle.SparkleCode.Character;
using Sparkle.SparkleCode.Enchantment;
using Sparkle.SparkleCode.MaskSystem;

namespace Sparkle.SparkleCode.Cards.Role;

public class FoolsMask() : SparkleRoleCard(TargetType.Self)
{
    // Index: ST-03
    
    protected override float FrameHue => 0.953f;
    protected override float FrameSaturation => 1.172f;

    protected override float BannerHue => 0.44f;
    protected override float BannerSaturation => 0.459f;
    
    protected override HashSet<CardTag> CanonicalTags => [SparkleCardTags.RoleCard];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new MaskLevelVar(),
        new LaughVar()
    ];

    /// <summary>The enchantment The Tavern's Upgrade option applies to Fool's Mask.</summary>
    public override EnchantmentModel UpgradeEnchantment
        => ModelDb.Enchantment<FoolsParade>();

    // Fool's Parade: when Masked ends, Role level resets to 1 instead of 0.
    public override int LevelAfterMaskedEnds => Enchantment is FoolsParade ? 1 : BaseInitialRoleLevel;

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await MaskSingleton.OnMaskPlayed(choiceContext, play);
    }
    
}