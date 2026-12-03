using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;
using Sparkle.SparkleCode.Cards.Role;
using Sparkle.SparkleCode.MaskSystem;

namespace Sparkle.SparkleCode.TheTavern;

/// <summary> Which acts' Tavern this player has already resolved. Saved with the run, one value per player.</summary>
internal static class TavernState
{
    // Bit n set = the Tavern after the Act (n + 1) Ancient is done. int needs no extra save-type registration.
    private static readonly SavedSpireField<Player, int> ActsHandled = new(() => 0, "sparkle_tavern_acts_handled");

    public static bool IsHandled(Player player, int actIndex) => (ActsHandled.Get(player) & (1 << actIndex)) != 0;

    public static void MarkHandled(Player player, int actIndex) =>
        ActsHandled.Set(player, ActsHandled.Get(player) | (1 << actIndex));
}

internal static class TavernRoles
{
    private const bool AllowSameRole = false;

    public static bool IsRoleCard(CardModel card)
        => RoleCardPatches.IsRoleCard(card);

    public static IReadOnlyList<CardModel> RolePool() =>
    [
        ModelDb.Card<FoolsMask>(),
        ModelDb.Card<Maestro>(),
        ModelDb.Card<Hanabi>(),
        ModelDb.Card<Sparxie>()
    ];

    public static CardModel? Find(Player player)
        => player.Deck.Cards.FirstOrDefault(IsRoleCard);

    /// <summary> Null when there is no other Role to roll (the event then simply does not offer Morph).</summary>
    public static CardModel? RollMorphTarget(Player owner, CardModel? current)
    {
        var pool = RolePool()
            .Where(role =>
                AllowSameRole ||
                current == null ||
                role.Id.Entry != current.Id.Entry)
            .OrderBy(role => role.Id.Entry, StringComparer.Ordinal)
            .ToList();

        if (pool.Count == 0)
        {
            return null;
        }

        return pool[
            TavernRandom.Index(
                owner,
                pool.Count,
                "morph",
                current?.Id.Entry ?? "none",
                owner.NetId.ToString())]; // per player: two Sparkles in one party must not mirror each other
    }
}

/// <summary>
/// Run-seed hash roll: no shared RNG stream consumed, no GD.Randi, so it is identical after a reload
/// and identical on every client.
/// Same idea as HextechRunes' SponsorStableRandom (MIT); the constants are plain FNV-1a 64 and a murmur-style finisher.
/// </summary>
internal static class TavernRandom
{
    public static int Index(Player owner, int count, params string[] saltParts)
    {
        if (count <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(count));
        }

        RunState run = (RunState)owner.RunState;
        ulong hash = 14695981039346656037UL;
        Mix(ref hash, run.Rng.StringSeed);
        Mix(ref hash, "|act:" + run.CurrentActIndex);
        Mix(ref hash, "|floor:" + run.TotalFloor);
        foreach (string part in saltParts)
        {
            Mix(ref hash, "|" + part);
        }

        unchecked
        {
            hash ^= hash >> 33;
            hash *= 0xff51afd7ed558ccdUL;
            hash ^= hash >> 33;
            hash *= 0xc4ceb9fe1a85ec53UL;
            hash ^= hash >> 33;
        }

        return (int)(hash % (ulong)count);
    }

    private static void Mix(ref ulong hash, string? part)
    {
        if (part == null)
        {
            return;
        }

        foreach (char ch in part)
        {
            hash ^= ch;
            unchecked { hash *= 1099511628211UL; }
        }
    }
}