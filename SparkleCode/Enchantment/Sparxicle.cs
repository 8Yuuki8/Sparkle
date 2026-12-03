namespace Sparkle.SparkleCode.Enchantment;

/// <summary>
/// Sparxie's upgrade (applied by The Tavern): Role level no longer falls at the end of the turn.
/// The rule lives in Sparxie.OnPlayerTurnEnded, which reads this enchantment; this class is only the marker.
/// </summary>
public sealed class Sparxicle : RoleEnchantment
{
    protected override string? CustomIconPath => IconIfExists("sparxicle.png");
}