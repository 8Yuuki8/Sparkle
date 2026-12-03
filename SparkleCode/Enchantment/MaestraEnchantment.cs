namespace Sparkle.SparkleCode.Enchantment;

/// <summary>
/// Maestro's Role enchantment: it recalls 2 cards instead of 1. The canon leaves it unnamed (DevNotes 4.9), so the class
/// name and the title in localization are placeholders. The card reads <c>Enchantment is MaestroEnchantment</c>.
/// </summary>
public sealed class MaestroEnchantment : RoleEnchantment
{
    protected override string? CustomIconPath => IconIfExists("maestro_enchantment.png");
}