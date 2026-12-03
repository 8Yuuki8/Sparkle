namespace Sparkle.SparkleCode.Enchantment;

/// <summary>
/// Fool's Mask's upgrade (applied by The Tavern): when Masked ends, Role level resets to 1 instead of 0.
/// The rule lives in FoolsMask.LevelAfterMaskedEnds, which reads this enchantment; this class is only the marker.
/// </summary>
public sealed class FoolsParade : RoleEnchantment
{
    protected override string? CustomIconPath => IconIfExists("fools_parade.png");
}