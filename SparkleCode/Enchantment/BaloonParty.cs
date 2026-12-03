namespace Sparkle.SparkleCode.Enchantment;

/// <summary>
/// Hanabi's upgrade (applied by The Tavern): starts each combat at Role level 3 instead of 0.
/// The rule lives in Hanabi.InitialRoleLevel, which reads this enchantment; this class is only the marker.
/// </summary>
public sealed class BaloonParty : RoleEnchantment
{
    protected override string? CustomIconPath => IconIfExists("streamer_prep.png");
}