using System.Threading;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;

namespace Sparkle.SparkleCode.MaskSystem;

internal static class RoleCardMutationScope
{
    private static readonly AsyncLocal<HashSet<CardModel>?> AllowedCards = new();

    public static bool IsAllowed(CardModel card)
        => AllowedCards.Value?.Contains(card) == true;

    public static IDisposable Allow(CardModel card)
    {
        var previous = AllowedCards.Value;

        var next = previous == null
            ? new HashSet<CardModel>()
            : new HashSet<CardModel>(previous);

        next.Add(card);
        AllowedCards.Value = next;

        return new Scope(previous);
    }

    private sealed class Scope(HashSet<CardModel>? previous) : IDisposable
    {
        public void Dispose()
        {
            AllowedCards.Value = previous;
        }
    }
}