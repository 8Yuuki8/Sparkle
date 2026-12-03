using System.Reflection;
using System.Reflection.Emit;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Cards.Holders;
using MegaCrit.Sts2.Core.Nodes.Combat;
using Sparkle.SparkleCode.Cards.Role;

namespace Sparkle.SparkleCode.MaskSystem;

public static class RoleCardPatches
{
    [ThreadStatic] private static bool _normalizingRoleOrder;
    [ThreadStatic] private static bool _allowRoleHandOverflow;
    private static readonly AsyncLocal<int> RoleReplacementDepth = new();

    private sealed record RolePileAddState(
        CardModel[] IncomingRoleCards,
        CardModel[] ExistingRoleCards,
        bool PreviousHandOverflow = false,
        bool RestoreHandOverflow = false);

    private static readonly MethodInfo MoveRoleToBottom =
        AccessTools.Method(typeof(CardPile), "MoveToBottomInternal")
        ?? throw new MissingMethodException(typeof(CardPile).FullName, "MoveToBottomInternal");

    private static readonly MethodInfo MoveRoleToTop =
        AccessTools.Method(typeof(CardPile), "MoveToTopInternal")
        ?? throw new MissingMethodException(typeof(CardPile).FullName, "MoveToTopInternal");

    [HarmonyPatch(typeof(CardPile), nameof(CardPile.Clear))]
    private static class KeepRoleCardsWhenHandIsCleared
    {
        [HarmonyPrefix]
        private static bool KeepRolesInHand(CardPile __instance, bool silent)
        {
            if (__instance.Type != PileType.Hand || CombatManager.Instance.IsOverOrEnding)
                return true;

            var ordinaryCards = __instance.Cards.Where(card => !IsRoleCard(card)).ToArray();
            if (ordinaryCards.Length == __instance.Cards.Count)
                return true;

            foreach (var card in ordinaryCards)
                __instance.RemoveInternal(card, silent);

            return false;
        }
    }

    private static readonly string[] PileMutationMethodNames =
    [
        "AddInternal",
        "RemoveInternal",
        "MoveToBottomInternal",
        "MoveToTopInternal",
        "RandomizeOrderInternal",
        "Clear"
    ];

    public static bool IsRoleCard(CardModel? card)
        => card?.CanonicalKeywords.Contains(SparkleKeywords.EternalActor) == true;

    [HarmonyPatch]
    private static class ProtectRoleCardsAcrossPileMoves
    {
        private static MethodBase TargetMethod()
            => AccessTools.Method(typeof(CardPileCmd), nameof(CardPileCmd.Add),
                   [typeof(IEnumerable<CardModel>), typeof(CardPile), typeof(CardPilePosition),
                       typeof(AbstractModel), typeof(bool), typeof(bool)])
               ?? throw new MissingMethodException(typeof(CardPileCmd).FullName,
                   "Add(IEnumerable<CardModel>, CardPile, CardPilePosition, AbstractModel, bool, bool)");

        [HarmonyPrefix]
        private static bool KeepRolesInValidPiles(
            ref IEnumerable<CardModel> cards,
            ref CardPile newPile,
            CardPilePosition position,
            AbstractModel? clonedBy,
            bool skipVisuals,
            bool isChangingOwners,
            ref Task<IReadOnlyList<CardPileAddResult>> __result,
            out RolePileAddState? __state)
        {
            var cardArray = cards.ToArray();
            cards = cardArray;
            var destination = newPile;
            var roleCards = cardArray.Where(IsRoleCard).Distinct().ToArray();
            __state = null;
            if (roleCards.Length == 0)
                return true;

            if (destination.Type == PileType.Hand)
            {
                if (roleCards.Any(card => card.Pile == destination))
                {
                    var normalCards = cardArray.Where(card => !roleCards.Contains(card)).ToArray();
                    __result = AddWithRolesReturnedToHand(
                        cardArray, normalCards, roleCards, destination, position, clonedBy,
                        skipVisuals, isChangingOwners);
                    return false;
                }

                __state = new RolePileAddState([], [], _allowRoleHandOverflow, RestoreHandOverflow: true);
                _allowRoleHandOverflow = true;
                return true;
            }

            var roleCardsToReturn = roleCards
                .Where(card => !CanRoleRemainInPile(card, destination, isChangingOwners))
                .ToArray();
            if (roleCardsToReturn.Length > 0)
            {
                var normalCards = cardArray.Where(card => !roleCardsToReturn.Contains(card)).ToArray();
                __result = AddWithRolesReturnedToHand(
                    cardArray, normalCards, roleCardsToReturn, destination, position, clonedBy,
                    skipVisuals, isChangingOwners);
                return false;
            }

            if (destination.Type != PileType.Deck)
                return true;

            var existingRoles = destination.Cards
                .Where(IsRoleCard)
                .Where(existing => !roleCards.Contains(existing))
                .ToArray();
            if (existingRoles.Length > 0 || roleCards.Length > 1)
                __state = new RolePileAddState(roleCards, existingRoles);

            return true;
        }

        [HarmonyPostfix]
        private static void ReplaceExistingRoles(
            ref Task<IReadOnlyList<CardPileAddResult>> __result,
            RolePileAddState? __state)
        {
            if (__state == null)
                return;

            if (__state.RestoreHandOverflow)
            {
                _allowRoleHandOverflow = __state.PreviousHandOverflow;
                return;
            }

            __result = ReplaceRolesAfterSuccessfulDeckAdd(__result, __state);
        }

        [HarmonyFinalizer]
        private static Exception? RestoreRoleHandOverflow(Exception? __exception, RolePileAddState? __state)
        {
            if (__state?.RestoreHandOverflow == true)
                _allowRoleHandOverflow = __state.PreviousHandOverflow;
            return __exception;
        }

        private static bool CanRoleRemainInPile(CardModel card, CardPile destination, bool isChangingOwners)
        {
            if (isChangingOwners || PileType.Hand.GetPile(card.Owner) == null)
                return true;

            return destination.Type switch
            {
                PileType.Hand or PileType.Play => true,
                PileType.Draw => card.Pile == null || card.Pile.Type is PileType.None or PileType.Deck,
                PileType.Deck => !card.IsInCombat,
                _ => false
            };
        }

        private static async Task<IReadOnlyList<CardPileAddResult>> AddWithRolesReturnedToHand(
            CardModel[] allCards,
            CardModel[] normalCards,
            CardModel[] roleCards,
            CardPile destination,
            CardPilePosition position,
            AbstractModel? clonedBy,
            bool skipVisuals,
            bool isChangingOwners)
        {
            var resultsByCard = new Dictionary<CardModel, CardPileAddResult>();
            if (normalCards.Length > 0)
            {
                var normalResults = await CardPileCmd.Add(
                    normalCards, destination, position, clonedBy, skipVisuals, isChangingOwners);
                foreach (var result in normalResults)
                    resultsByCard[result.cardAdded] = result;
            }

            foreach (var ownerGroup in roleCards.GroupBy(card => card.Owner))
            {
                var hand = PileType.Hand.GetPile(ownerGroup.Key);
                if (hand == null)
                    continue;

                var rolesNotAlreadyInHand = ownerGroup.Where(card => card.Pile != hand).ToArray();
                foreach (var card in ownerGroup.Where(card => card.Pile == hand))
                {
                    resultsByCard[card] = new CardPileAddResult
                    {
                        cardAdded = card,
                        success = false,
                        oldPile = hand,
                        targetPile = destination.Type
                    };
                }

                if (rolesNotAlreadyInHand.Length == 0)
                    continue;

                var roleResults = await CardPileCmd.Add(
                    rolesNotAlreadyInHand, hand, CardPilePosition.Top, clonedBy, skipVisuals, isChangingOwners);
                foreach (var result in roleResults)
                    resultsByCard[result.cardAdded] = result;
            }

            return allCards.Where(resultsByCard.ContainsKey).Select(card => resultsByCard[card]).ToArray();
        }

        private static async Task<IReadOnlyList<CardPileAddResult>> ReplaceRolesAfterSuccessfulDeckAdd(
            Task<IReadOnlyList<CardPileAddResult>> addTask,
            RolePileAddState state)
        {
            var results = await addTask;
            var incoming = state.IncomingRoleCards.ToHashSet();
            var addedRoles = results
                .Where(result => result.success && incoming.Contains(result.cardAdded) && IsRoleCard(result.cardAdded))
                .Select(result => result.cardAdded)
                .Distinct()
                .ToArray();
            if (addedRoles.Length == 0)
                return results;

            var roleToKeep = addedRoles[^1];
            var rolesToRemove = state.ExistingRoleCards
                .Concat(addedRoles.Where(card => card != roleToKeep))
                .Distinct()
                .Where(card => card != roleToKeep && card.Pile?.Type == PileType.Deck)
                .ToArray();

            foreach (var oldRole in rolesToRemove)
            {
                RoleReplacementDepth.Value++;
                try
                {
                    await CardPileCmd.RemoveFromDeck(oldRole);
                }
                finally
                {
                    RoleReplacementDepth.Value--;
                }
            }

            return results;
        }
    }

    [HarmonyPatch(typeof(CardPile), "get_MaxCardsInHand")]
    private static class KeepRoleCardsInAFullHand
    {
        [HarmonyPostfix]
        private static void AllowRoleCardReturn(ref int __result)
        {
            if (_allowRoleHandOverflow)
                __result++;
        }
    }

    [HarmonyPatch]
    private static class PreventRoleCardRemoval
    {
        private static IEnumerable<MethodBase> TargetMethods()
        {
            foreach (var method in typeof(CardPileCmd).GetMethods(BindingFlags.Public | BindingFlags.Static))
            {
                if (method.Name is "RemoveFromDeck" or "RemoveFromCombat")
                    yield return method;
            }
        }

        [HarmonyPrefix]
        private static bool KeepRoleCards(MethodBase __originalMethod, object[] __args, ref Task __result)
        {
            if (RoleReplacementDepth.Value > 0)
                return true;

            if (__originalMethod.Name == "RemoveFromCombat"
                && CombatManager.Instance.IsOverOrEnding)
                return true;

            var protectedCards = __args
                .OfType<CardModel>()
                .Where(card =>
                    IsRoleCard(card) &&
                    !RoleCardMutationScope.IsAllowed(card))
                .ToArray();

            if (protectedCards.Length > 0)
            {
                __result = Task.CompletedTask;
                return false;
            }

            for (var index = 0; index < __args.Length; index++)
            {
                if (__args[index] is not IEnumerable<CardModel> cards)
                    continue;

                var cardArray = cards.ToArray();

                var removableCards = cardArray
                    .Where(card =>
                        !IsRoleCard(card) ||
                        RoleCardMutationScope.IsAllowed(card))
                    .ToArray();

                if (removableCards.Length == cardArray.Length)
                    continue;

                if (removableCards.Length == 0)
                {
                    __result = Task.CompletedTask;
                    return false;
                }

                __args[index] = removableCards;
            }

            return true;
        }
    }

    [HarmonyPatch(typeof(CardPile), "AddInternal")]
    private static class KeepRoleCardsRightmostWhenAdded
    {
        [HarmonyPrefix]
        private static void KeepRoleCardsAtEnd(CardPile __instance, CardModel card, ref int index)
        {
            if (__instance.Type != PileType.Hand) return;

            var cards = __instance.Cards;
            if (IsRoleCard(card))
            {
                index = -1;
                return;
            }

            var firstRoleIndex = cards
                .Select((existingCard, cardIndex) => (existingCard, cardIndex))
                .Where(entry => IsRoleCard(entry.existingCard))
                .Select(entry => entry.cardIndex)
                .DefaultIfEmpty(-1)
                .First();

            if (firstRoleIndex >= 0 && (index < 0 || index > firstRoleIndex))
                index = firstRoleIndex;
        }
    }

    [HarmonyPatch]
    private static class RestoreRoleCardOrderAfterPileMutation
    {
        private static IEnumerable<MethodBase> TargetMethods()
        {
            foreach (var methodName in PileMutationMethodNames)
            {
                yield return AccessTools.Method(typeof(CardPile), methodName)
                             ?? throw new MissingMethodException(typeof(CardPile).FullName, methodName);
            }
        }

        [HarmonyPatch(typeof(CardPile), "RandomizeOrderInternal")]
        private static class DrawRoleCardInnately
        {
            [HarmonyPostfix]
            private static void MoveRoleCardToTopOfDrawPile(CardPile __instance)
            {
                if (__instance.Type != PileType.Draw) return;

                var roleCard = __instance.Cards.FirstOrDefault(IsRoleCard);
                if (roleCard != null)
                    MoveRoleToTop.Invoke(__instance, [roleCard]);
            }
        }

        [HarmonyPatch(typeof(CardPileCmd), "DrawInternal")]
        private static class DrawRoleCardBeforeOtherCards
        {
            [HarmonyPrefix]
            private static void MoveRoleCardToTopBeforeDrawing(Player player)
            {
                var drawPile = player.PlayerCombatState?.DrawPile;
                if (drawPile == null) return;

                var roleCard = drawPile.Cards.FirstOrDefault(IsRoleCard);
                if (roleCard != null)
                    MoveRoleToTop.Invoke(drawPile, [roleCard]);
            }
        }

        [HarmonyPostfix]
        private static void KeepRoleCardsAtEnd(CardPile __instance)
            => NormalizeRoleCardsToEnd(__instance);
    }

    [HarmonyPatch(typeof(NPlayerHand), "GetHandInsertIndex")]
    private static class KeepRoleCardsRightmostWhenAddedToUi
    {
        [HarmonyPostfix]
        private static void KeepRoleCardAtUiEnd(NPlayerHand __instance, CardModel card, ref int __result)
        {
            var holders = GetHandCardHolders(__instance);
            if (IsRoleCard(card))
            {
                __result = holders.Count;
                return;
            }

            var firstRoleIndex = holders
                .Select((holder, index) => (holder, index))
                .Where(entry => IsRoleCard(entry.holder.CardModel))
                .Select(entry => entry.index)
                .DefaultIfEmpty(-1)
                .First();

            if (firstRoleIndex >= 0 && (__result < 0 || __result > firstRoleIndex))
                __result = firstRoleIndex;
        }
    }

    [HarmonyPatch(typeof(NPlayerHand), "RefreshLayout")]
    private static class KeepRoleCardsRightmostDuringLayout
    {
        private static readonly MethodInfo RefreshLayout =
            AccessTools.Method(typeof(NPlayerHand), "RefreshLayout")
            ?? throw new MissingMethodException(typeof(NPlayerHand).FullName, "RefreshLayout");

        [HarmonyPrefix]
        private static void NormalizeRoleCardUiOrder(NPlayerHand __instance)
        {
            var container = __instance.CardHolderContainer;
            var roleHolders = GetHandCardHolders(__instance)
                .Where(holder => IsRoleCard(holder.CardModel))
                .ToArray();
            if (roleHolders.Length == 0) return;

            var firstRoleIndex = container.GetChildCount() - roleHolders.Length;
            if (roleHolders.Select((holder, index) => holder.GetIndex() == firstRoleIndex + index)
                .All(isAtEnd => isAtEnd))
                return;

            foreach (var holder in roleHolders)
                container.CallDeferred("move_child", holder, container.GetChildCount() - 1);
            Callable.From(() => { RefreshLayout.Invoke(__instance, null); }).CallDeferred();
        }
    }

    private static void NormalizeRoleCardsToEnd(CardPile pile)
    {
        if (_normalizingRoleOrder || pile.Type != PileType.Hand) return;

        var roles = pile.Cards.Where(IsRoleCard).ToArray();
        if (roles.Length == 0) return;

        try
        {
            _normalizingRoleOrder = true;
            foreach (var role in roles)
                MoveRoleToBottom.Invoke(pile, [role]);
        }
        finally
        {
            _normalizingRoleOrder = false;
        }
    }

    private static IReadOnlyList<NHandCardHolder> GetHandCardHolders(NPlayerHand hand)
        => hand.CardHolderContainer.GetChildren().OfType<NHandCardHolder>().ToArray();

    [HarmonyPatch]
    private static class EternalActorProperties
    {
        private static readonly string[] PropertyNames =
        [
            nameof(CardModel.IsRemovable),
            nameof(CardModel.ShouldRetainThisTurn),
            nameof(CardModel.CanBeGeneratedInCombat),
            nameof(CardModel.CanBeGeneratedByModifiers)
        ];

        private static IEnumerable<MethodBase> TargetMethods()
        {
            foreach (var propertyName in PropertyNames)
            {
                yield return AccessTools.PropertyGetter(typeof(CardModel), propertyName)
                             ?? throw new MissingMethodException(typeof(CardModel).FullName, "get_" + propertyName);
            }
        }

        [HarmonyPostfix]
        private static void ApplyEternalActorProperties(CardModel __instance, MethodBase __originalMethod,
            ref bool __result)
        {
            if (!IsRoleCard(__instance)) return;

            __result = __originalMethod.Name switch
            {
                "get_IsRemovable" => RoleCardMutationScope.IsAllowed(__instance) || false,
                "get_ShouldRetainThisTurn" => true,
                "get_CanBeGeneratedInCombat" => false,
                "get_CanBeGeneratedByModifiers" => false,
                _ => __result
            };
        }
    }

    // Eternal Actor bundles Retain: the getter patch above keeps Role cards in hand at end of turn. The game also prints
    // its "Retain." line from that same getter, so report Role cards as not retaining while the text is built. Only the
    // description builder is affected; the end-of-turn flush still sees the forced Retain.
    [HarmonyPatch]
    private static class HideRetainTextOnRoleCards
    {
        private static MethodBase TargetMethod()
            => AccessTools.GetDeclaredMethods(typeof(CardModel)).FirstOrDefault(IsDescriptionBuilder)
               ?? throw new MissingMethodException(typeof(CardModel).FullName, "GetDescriptionForPile");

        // The overload taking the private DescriptionPreviewType enum, which cannot be named from this assembly.
        private static bool IsDescriptionBuilder(MethodInfo method)
        {
            var parameters = method.GetParameters();
            return method.Name == "GetDescriptionForPile"
                   && parameters.Length == 3
                   && parameters[0].ParameterType == typeof(PileType)
                   && parameters[2].ParameterType == typeof(Creature);
        }

        [HarmonyTranspiler]
        private static IEnumerable<CodeInstruction> CheckRetainForTextOnly(IEnumerable<CodeInstruction> instructions)
        {
            var code = instructions.ToList();
            var retainGetter = AccessTools.PropertyGetter(typeof(CardModel), nameof(CardModel.ShouldRetainThisTurn))
                               ?? throw new MissingMethodException(typeof(CardModel).FullName,
                                   "get_" + nameof(CardModel.ShouldRetainThisTurn));
            var showRetainText = AccessTools.Method(typeof(RoleCardPatches), nameof(ShouldShowRetainText))
                                 ?? throw new MissingMethodException(typeof(RoleCardPatches).FullName,
                                     nameof(ShouldShowRetainText));

            var retainCheckIndex = code.FindIndex(instruction => instruction.Calls(retainGetter));
            if (retainCheckIndex < 0)
                throw new InvalidOperationException(
                    "Could not find the Retain check in CardModel.GetDescriptionForPile.");

            code[retainCheckIndex].opcode = OpCodes.Call;
            code[retainCheckIndex].operand = showRetainText;
            return code;
        }
    }

    private static bool ShouldShowRetainText(CardModel card)
        => !IsRoleCard(card) && card.ShouldRetainThisTurn;

    [HarmonyPatch]
    private static class IgnoreRoleCardsForCombatHooks
    {
        private static readonly string[] HookNames =
        [
            nameof(Hook.BeforeCardAutoPlayed),
            nameof(Hook.AfterCardChangedPiles),
            nameof(Hook.AfterCardDiscarded),
            nameof(Hook.AfterCardDrawn),
            nameof(Hook.AfterCardEnteredCombat),
            nameof(Hook.AfterCardExhausted),
            nameof(Hook.AfterCardGeneratedForCombat),
            nameof(Hook.BeforeCardPlayed),
            nameof(Hook.AfterCardPlayed),
            nameof(Hook.BeforeCardRemoved),
            nameof(Hook.AfterModifyingCardPlayCount)
        ];

        private static IEnumerable<MethodBase> TargetMethods()
        {
            foreach (var hookName in HookNames)
            {
                yield return AccessTools.Method(typeof(Hook), hookName)
                             ?? throw new MissingMethodException(typeof(Hook).FullName, hookName);
            }
        }

        [HarmonyPrefix]
        private static bool SkipRoleCardHooks(object[] __args, ref Task __result)
        {
            if (!__args.Any(ContainsRoleCard)) return true;

            __result = Task.CompletedTask;
            return false;
        }
    }

    [HarmonyPatch(typeof(Hook), nameof(Hook.ModifyCardPlayCount))]
    private static class ExcludeRoleCardsFromPlayCountModifiers
    {
        [HarmonyPrefix]
        private static bool KeepRoleCardPlayCount(object[] __args, ref int __result)
        {
            var card = __args.OfType<CardModel>().FirstOrDefault();
            if (!IsRoleCard(card)) return true;

            __result = __args.OfType<int>().First();
            return false;
        }
    }

    [HarmonyPatch(typeof(Hook), nameof(Hook.ModifyCardBeingAddedToDeck))]
    private static class ExcludeRoleCardsFromDeckModifiers
    {
        [HarmonyPrefix]
        private static bool KeepRoleCardUnmodifiedWhenAddedToDeck(CardModel card, ref CardModel __result)
        {
            if (!IsRoleCard(card)) return true;

            __result = card;
            return false;
        }
    }

    [HarmonyPatch(typeof(CardModel), "GetResultLocationForCardPlay")]
    private static class ReturnRoleCardsToHand
    {
        [HarmonyPostfix]
        private static void ReturnRoleCardToHand(CardModel __instance, ref CardLocation __result)
        {
            if (IsRoleCard(__instance))
            {
                __result = new CardLocation(__instance.Owner, PileType.Hand, CardPilePosition.Top);
                return;
            }

            if (MaskSingleton.ShouldExhaustAfterMaskedReplay(__instance))
                __result = new CardLocation(__instance.Owner, PileType.Exhaust, CardPilePosition.Bottom);
        }
    }

    [HarmonyPatch]
    private static class SlowRoleCardReturnAnimation
    {
        private static readonly FieldInfo AddedCard =
            AccessTools.Field(typeof(CardPileAddResult), "cardAdded")
            ?? throw new MissingFieldException(typeof(CardPileAddResult).FullName, "cardAdded");

        private static readonly FieldInfo OldPile =
            AccessTools.Field(typeof(CardPileAddResult), "oldPile")
            ?? throw new MissingFieldException(typeof(CardPileAddResult).FullName, "oldPile");

        private static readonly FieldInfo TargetPile =
            AccessTools.Field(typeof(CardPileAddResult), "targetPile")
            ?? throw new MissingFieldException(typeof(CardPileAddResult).FullName, "targetPile");

        private static MethodBase TargetMethod()
            => AccessTools.Method(typeof(CardPileCmd), "GetTweenForCardsChangingPiles",
                   [typeof(IEnumerable<CardPileAddResult>), typeof(bool)])
               ?? throw new MissingMethodException(typeof(CardPileCmd).FullName,
                   "GetTweenForCardsChangingPiles(IEnumerable<CardPileAddResult>, bool)");

        [HarmonyPostfix]
        private static void SlowOnlyRoleCardReturn(IEnumerable<CardPileAddResult> __0,
            ref ValueTuple<Tween, bool> __result)
        {
            var tween = __result.Item1;
            if (tween == null) return;

            foreach (var result in __0)
            {
                var card = (CardModel?)AddedCard.GetValue(result);
                var oldPile = (CardPile?)OldPile.GetValue(result);
                var targetPile = (PileType)TargetPile.GetValue(result)!;
                if (!IsRoleCard(card) || oldPile?.Type != PileType.Play || targetPile != PileType.Hand) continue;

                tween.SetSpeedScale(0.55f);
                return;
            }
        }
    }

    [HarmonyPatch(typeof(CardModel), nameof(CardModel.InvokeDrawn))]
    private static class IgnoreRoleCardDrawEvents
    {
        [HarmonyPrefix]
        private static bool DoNotInvokeRoleCardDrawn(CardModel __instance)
            => !IsRoleCard(__instance);
    }

    [HarmonyPatch]
    private static class PreventRoleCardDiscard
    {
        private static IEnumerable<MethodBase> TargetMethods()
        {
            foreach (var method in typeof(CardCmd).GetMethods(BindingFlags.Public | BindingFlags.Static))
            {
                if (method.Name is "Discard" or "DiscardAndDraw")
                    yield return method;
            }
        }

        [HarmonyPrefix]
        private static bool KeepRoleCardsOutOfDiscard(object[] __args, ref Task __result)
        {
            var roleCardArgument = __args.OfType<CardModel>().FirstOrDefault(IsRoleCard);
            if (roleCardArgument != null)
            {
                __result = Task.CompletedTask;
                return false;
            }

            for (var index = 0; index < __args.Length; index++)
            {
                if (__args[index] is not IEnumerable<CardModel> cards) continue;

                __args[index] = cards.Where(card => !IsRoleCard(card)).ToArray();
            }

            return true;
        }
    }

    [HarmonyPatch(typeof(CardCmd), nameof(CardCmd.Exhaust))]
    private static class PreventRoleCardExhaust
    {
        [HarmonyPrefix]
        private static bool KeepRoleCardOutOfExhaust(object[] __args, ref Task<CardPileAddResult?> __result)
        {
            if (!__args.OfType<CardModel>().Any(IsRoleCard)) return true;

            __result = Task.FromResult<CardPileAddResult?>(null);
            return false;
        }
    }

    private static bool ContainsRoleCard(object? argument)
    {
        if (argument is CardModel card) return IsRoleCard(card);
        if (argument is CardPlay play) return IsRoleCard(play.Card);
        return false;
    }

    private static bool RoleCannotPlay(CardModel card)
        => card is SparkleRoleCard role
           && (MaskSingleton.ActiveRole(card.Owner) != role
               || (MaskSingleton.StateOf(card.Owner)?.Level ?? 0) <= 0);

    [HarmonyPatch]
    private static class BlockRolePlayWithoutReason
    {
        private static MethodBase TargetMethod()
            => AccessTools.Method(typeof(CardModel), nameof(CardModel.CanPlay), Type.EmptyTypes)
               ?? throw new MissingMethodException(typeof(CardModel).FullName, "CanPlay()");

        [HarmonyPostfix]
        private static void RequirePositiveMaskLevel(CardModel __instance, ref bool __result)
        {
            if (RoleCannotPlay(__instance))
                __result = false;
        }
    }

    [HarmonyPatch]
    private static class BlockRolePlayWithReason
    {
        private static MethodBase TargetMethod()
            => AccessTools.Method(typeof(CardModel), nameof(CardModel.CanPlay),
                   [typeof(UnplayableReason).MakeByRefType(), typeof(AbstractModel).MakeByRefType()])
               ?? throw new MissingMethodException(typeof(CardModel).FullName,
                   "CanPlay(UnplayableReason&, AbstractModel&)");

        [HarmonyPostfix]
        private static void RequirePositiveMaskLevel(
            CardModel __instance,
            ref bool __result,
            ref UnplayableReason __0,
            ref AbstractModel? __1)
        {
            if (!RoleCannotPlay(__instance))
                return;

            __result = false;
            __0 |= UnplayableReason.BlockedByCardLogic;
            __1 = __instance;
        }
    }

    [HarmonyPatch]
    private static class BlockRoleTargetingWithoutMaskLevel
    {
        private static MethodBase TargetMethod()
            => AccessTools.Method(typeof(CardModel), nameof(CardModel.CanPlayTargeting), [typeof(Creature)])
               ?? throw new MissingMethodException(typeof(CardModel).FullName,
                   "CanPlayTargeting(Creature)");

        [HarmonyPostfix]
        private static void RequirePositiveMaskLevel(CardModel __instance, ref bool __result)
        {
            if (RoleCannotPlay(__instance))
                __result = false;
        }
    }
}
