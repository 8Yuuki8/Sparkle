using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using Sparkle.SparkleCode.MaskSystem;

namespace Sparkle.SparkleCode.Cards.Token;

/// <summary>
/// A Maestro card whose value grows during the combat. <see cref="Growth"/> is the var that grows: Comet's damage,
/// Rising Star's Block.
/// </summary>
public interface IGrowingCard
{
    DynamicVar Growth { get; }
}

/// <summary>
/// Cross-growth (DevNotes 4.9): playing one of Rising Star and Comet raises the other by the current Laugh, for the rest
/// of the combat, on every copy of the other card wherever it is. A card never raises itself.
/// </summary>
internal static class CrossGrowth
{
    public static void Raise<TPartner>(Player owner) where TPartner : CardModel, IGrowingCard
    {
        // Laugh at the moment of play, with every bonus: Giggle first means bigger growth, and Deadpan (Laugh 0) stops it.
        var laugh = MaskSingleton.CurrentLaugh(owner);
        if (laugh <= 0)
            return;

        var combat = owner.PlayerCombatState;
        if (combat == null)
            return;

        foreach (var partner in combat.AllCards.OfType<TPartner>())
            partner.Growth.BaseValue += laugh;

        // If the numbers on cards in hand lag behind after a play, un comment
        // PlayerCombatState.RecalculateCardValues();
    }
}