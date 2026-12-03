using BaseLib.Abstracts;
using Godot;
using MegaCrit.Sts2.Core.Models;
using Sparkle.SparkleCode.Cards.Role;

namespace Sparkle.SparkleCode.Enchantment;

/// <summary>
/// Base for the enchantment that is a Role card's upgrade. Role cards cannot be upgraded (SparkleRoleCard.MaxUpgradeLevel);
/// The Tavern's Upgrade option applies the enchantment the Role names in SparkleRoleCard.UpgradeEnchantment instead.
///
/// These are markers: the Role card reads them (InitialRoleLevel, LevelAfterMaskedEnds), so no hooks are overridden.
/// Role cards skip most card hooks anyway (see RoleCardPatches.IgnoreRoleCardsForCombatHooks).
/// Deriving from BaseLib's CustomEnchantmentModel gives the id the SPARKLE- prefix and the CustomIconPath override.
/// </summary>
public abstract class RoleEnchantment : CustomEnchantmentModel
{
    // Prints this enchantment's extraCardText below the card text (the old "Upgrade adds" line).
    public override bool HasExtraCardText => true;

    // Deliberately does NOT call base.CanEnchant: it rejects Status, Curse and Quest cards, and Role cards are Curses.
    // Fits only the Role that names this enchantment, and a card holds at most one enchantment.
    public override bool CanEnchant(CardModel card)
        => card is SparkleRoleCard role
           && role.UpgradeEnchantment.Id.Entry == Id.Entry
           && card.Enchantment == null;

    /// <summary>
    /// The icon if its PNG exists, else null (the base game then falls back to its placeholder enchantment icon).
    /// Put PNGs at Sparkle/images/enchantments/ (1:1; vanilla enchantment icons are 64x64).
    /// </summary>
    protected static string? IconIfExists(string fileName)
    {
        var path = $"{MainFile.ResPath}/images/enchantments/{fileName}";
        return ResourceLoader.Exists(path) ? path : null;
    }
}