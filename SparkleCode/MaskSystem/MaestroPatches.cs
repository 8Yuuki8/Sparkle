using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using Sparkle.SparkleCode.Cards.Role;
using Sparkle.SparkleCode.Cards.Token;

namespace Sparkle.SparkleCode.MaskSystem;

/// <summary>
/// "On obtaining Maestro, add 1 Rising Star and 1 Comet to the deck."
/// Hooks the same CardPileCmd.Add overload RoleCardPatches already patches, so it fires wherever Maestro enters the deck
/// (The Tavern's Morph, debug adds). It runs after the Role replacement postfix and never adds a second copy of either
/// card, which also covers Morph rolling Maestro again.
/// </summary>
[HarmonyPatch]
internal static class MaestroObtainedPatch
{
    private static MethodBase TargetMethod()
        => AccessTools.Method(typeof(CardPileCmd), nameof(CardPileCmd.Add),
               [typeof(IEnumerable<CardModel>), typeof(CardPile), typeof(CardPilePosition),
                   typeof(AbstractModel), typeof(bool), typeof(bool)])
           ?? throw new MissingMethodException(typeof(CardPileCmd).FullName,
               "Add(IEnumerable<CardModel>, CardPile, CardPilePosition, AbstractModel, bool, bool)");

    [HarmonyPostfix]
    [HarmonyPriority(Priority.Last)]
    private static void GrantStarterPair(ref Task<IReadOnlyList<CardPileAddResult>> __result)
        => __result = GrantAfter(__result);

    private static async Task<IReadOnlyList<CardPileAddResult>> GrantAfter(
        Task<IReadOnlyList<CardPileAddResult>> addTask)
    {
        var results = await addTask;
        foreach (var result in results)
        {
            if (result.success && result.targetPile == PileType.Deck && result.cardAdded is Maestro maestro)
                await AddMissingPair(maestro.Owner);
        }

        return results;
    }

    private static async Task AddMissingPair(Player player)
    {
        var deck = PileType.Deck.GetPile(player);
        if (deck == null)
            return;

        if (!deck.Cards.Any(card => card is RisingStar))
            await CardPileCmd.Add(player.RunState.CreateCard<RisingStar>(player), PileType.Deck);

        if (!deck.Cards.Any(card => card is Comet))
            await CardPileCmd.Add(player.RunState.CreateCard<Comet>(player), PileType.Deck);
    }
}