using BaseLib.Utils;
using Godot;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using Sparkle.SparkleCode.MaskSystem;
using Sparkle.SparkleCode.TheTavern;

namespace Sparkle.SparkleCode.Cards.Role;

/// <summary>
/// Role cards are curses: Sparkle is bound to perform for life. Each Role can define its own frame and banner palette.
/// </summary>
public abstract class SparkleRoleCard(TargetType target)
    : SparkleCard(-1, CardType.Curse, CardRarity.Curse, target)
{
    // HSV shader parameters for Fool's Mask: rose-red frame and coral-pink banner.
    protected virtual float FrameHue => 0f;
    protected virtual float FrameSaturation => 0f;
    protected virtual float FrameValue => 1f;

    protected virtual float BannerHue => 0f;
    protected virtual float BannerSaturation => 0f;
    protected virtual float BannerValue => 1f;

    public override Material CreateCustomFrameMaterial =>
        ShaderUtils.GenerateHsv(FrameHue, FrameSaturation, FrameValue);

    public override Material CreateCustomBannerMaterial =>
        ShaderUtils.GenerateHsv(BannerHue, BannerSaturation, BannerValue);

    protected virtual IEnumerable<CardKeyword> AdditionalRoleKeywords => [];

    /// <summary>
    /// Role cards can never be upgraded: Smith, in-combat effects and CardCmd.Upgrade all skip them.
    /// The Tavern's Upgrade option applies <see cref="UpgradeEnchantment"/> instead.
    /// </summary>
    public override int MaxUpgradeLevel => -1;

    /// <summary>
    /// This Role's upgrade: the enchantment The Tavern's Upgrade option applies (once). Return the canonical model,
    /// <c>ModelDb.Enchantment&lt;T&gt;()</c>. The Role reads it from <c>Enchantment</c> to change its own rules.
    /// </summary>
    public abstract MegaCrit.Sts2.Core.Models.EnchantmentModel UpgradeEnchantment { get; }
    
    /// <summary> The default starting level for this Role.</summary>
    protected virtual int BaseInitialRoleLevel => 0;
    /// <summary> The level to use when this Role's combat state is first created.</summary>
    public virtual int InitialRoleLevel => BaseInitialRoleLevel;

    /// <summary> Null means this Role's level has no gameplay cap.</summary>
    public virtual int? MaximumRoleLevel => MaskSingleton.DefaultMaxLevel;

    /// <summary> Compute this Role's flat Laugh value for a level.</summary>
    public virtual int LaughForLevel(int level) => MaskSingleton.BaseLaugh(level);

    /// <summary> Resolve the current Laugh level from Role state and any Role-specific Masked stacks.</summary>
    public virtual int LaughLevelForCurrentState(RoleCombatState state, int maskedStacks) => state.Level;

    /// <summary> Energy added to cards affected by this Role at the given level.</summary>
    public virtual int EnergyTaxForLevel(int level) => MaskSingleton.EnergyTax(level);

    /// <summary> Additional play resolutions granted to cards affected at this level.</summary>
    public virtual int AdditionalPlaysForLevel(int level) => MaskSingleton.Replays(level) ? 1 : 0;

    /// <summary> Whether an affected card exhausts after its final replay resolution.</summary>
    public virtual bool ExhaustsAfterReplayAtLevel(int level) => AdditionalPlaysForLevel(level) > 0;

    /// <summary> Whether this Role's Masked stacks affect this card.</summary>
    public virtual bool AffectsCard(MegaCrit.Sts2.Core.Models.CardModel card)
        => UsesMaskTargetProgression && card is IMaskTarget { InteractsWithMask: true };

    /// <summary> Whether this Role uses Fool's Mask's Kick/Defend level progression.</summary>
    public virtual bool UsesMaskTargetProgression => true;

    /// <summary>
    /// Whether Masked can be gained while this Role is in the deck. Roles that do not use Masked (Sparxie, Voracity)
    /// return false, and MaskedPower.AddStacks then does nothing.
    /// </summary>
    public virtual bool CanGainMasked => true;

    /// <summary> Level restored when this Role's Masked status expires.</summary>
    public virtual int LevelAfterMaskedEnds => BaseInitialRoleLevel;

    /// <summary> How this Role handles any Masked stacks left at turn end.</summary>
    public virtual MaskedTurnEndPolicy TurnEndMaskedPolicy
        => MaskedTurnEndPolicy.ClearAllAndResetLevel;

    /// <summary> Role-specific start-of-player-turn behavior.</summary>
    public virtual Task OnPlayerTurnStarted(
        PlayerChoiceContext choiceContext,
        Player player,
        RoleCombatState state)
        => Task.CompletedTask;

    /// <summary> Role-specific end-of-player-turn behavior.</summary>
    public virtual Task OnPlayerTurnEnded(
        PlayerChoiceContext choiceContext,
        Player player,
        RoleCombatState state)
        => Task.CompletedTask;

    /// <summary> Role-specific response to each non-Role card play resolution.</summary>
    public virtual Task OnOtherCardPlayed(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay,
        bool popDamageResolved,
        RoleCombatState state)
        => Task.CompletedTask;

    public override HashSet<CardKeyword> CanonicalKeywords =>
    [
        SparkleKeywords.EternalActor,
        .. AdditionalRoleKeywords
    ];
}