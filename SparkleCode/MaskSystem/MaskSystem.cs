using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using Sparkle.SparkleCode.Cards.Role;
using Sparkle.SparkleCode.KeywordLogic;

namespace Sparkle.SparkleCode.MaskSystem;

/// <summary>
/// Implement on cards a Role may affect. Potion-generated Fake Kick/Fake Defend should not implement this,
/// so they can ignore Mask without a role-specific exception.
/// </summary>
public interface IMaskTarget
{
    bool InteractsWithMask => true;
}

public enum MaskedTurnEndPolicy
{
    ClearAllAndResetLevel,
    ClearAllKeepLevel,
    RemoveOneKeepLevel,
    Keep
}

/// <summary>
/// Per-player, per-combat data shared by the active Role. The Role chooses the level cap and Laugh rules;
/// extensions can keep additional combat-only data here without adding fields to a global singleton.
/// </summary>
public sealed class RoleCombatState
{
    private readonly Dictionary<Type, object> _extensionData = [];
    private readonly HashSet<CardPlay> _resolvedPopDamagePlays = new(ReferenceEqualityComparer.Instance);

    internal SparkleRoleCard? RoleCard { get; private set; }
    internal bool Initialized { get; private set; }

    public int Level { get; private set; }
    public int? MaximumLevel { get; private set; } = MaskSingleton.DefaultMaxLevel;
    public int LaughBonus { get; set; }
    public int TemporaryLaughBonus { get; set; }

    public int TimedLaughBonus { get; set; }
    public int TimedLaughTurnsRemaining { get; set; }

    /// <summary>
    /// "Laugh +N next turn" (Dark Comedy). Queued here, then moved into <see cref="TemporaryLaughBonus"/> when the
    /// enemy turn ends, so it is already live before any start-of-turn effect reads Laugh, and it is cleared with the
    /// other "this turn" bonuses when that turn ends.
    /// </summary>
    public int NextTurnLaughBonus { get; set; }

    public int? LaughOverride { get; set; }

    // A Masked stack is consumed on the first play of a replay series, but that same card must retain its boost
    // until the series finishes.
    internal CardModel? ResolvedCard;
    internal int ResolvedLevel;

    public T GetOrCreateExtension<T>(Func<T> factory) where T : class
    {
        ArgumentNullException.ThrowIfNull(factory);

        if (_extensionData.TryGetValue(typeof(T), out var existing))
            return (T)existing;

        var value = factory();
        _extensionData.Add(typeof(T), value);
        return value;
    }

    public void RemoveExtension<T>() where T : class
        => _extensionData.Remove(typeof(T));

    internal void MarkPopDamageResolved(CardPlay cardPlay)
        => _resolvedPopDamagePlays.Add(cardPlay);

    internal bool ClearPopDamageResolved(CardPlay cardPlay)
        => _resolvedPopDamagePlays.Remove(cardPlay);

    internal void ClearResolvedPopDamagePlays()
        => _resolvedPopDamagePlays.Clear();

    /// <summary>Make the queued "next turn" Laugh live: it becomes this coming turn's "this turn" bonus.</summary>
    internal void PromoteNextTurnLaughBonus()
    {
        if (NextTurnLaughBonus == 0)
            return;

        TemporaryLaughBonus = (int)Math.Clamp((long)TemporaryLaughBonus + NextTurnLaughBonus, int.MinValue, int.MaxValue);
        NextTurnLaughBonus = 0;
    }

    public void SetLevel(int level)
        => Level = ClampLevel(level);

    public void AddLevel(int amount)
    {
        var next = Math.Clamp((long)Level + amount, 0L, int.MaxValue);
        SetLevel((int)next);
    }

    internal void InitializeFor(SparkleRoleCard? role)
    {
        if (Initialized && ReferenceEquals(RoleCard, role))
            return;

        RoleCard = role;
        MaximumLevel = role == null ? MaskSingleton.DefaultMaxLevel : role.MaximumRoleLevel;
        Level = ClampLevel(role?.InitialRoleLevel ?? 0);
        LaughBonus = 0;
        TemporaryLaughBonus = 0;
        NextTurnLaughBonus = 0;
        LaughOverride = null;
        ResolvedCard = null;
        ResolvedLevel = 0;
        ClearResolvedPopDamagePlays();
        _extensionData.Clear();
        Initialized = true;
    }

    internal int ClampLevel(int level)
        => MaximumLevel is { } maximum
            ? Math.Clamp(level, 0, Math.Max(0, maximum))
            : Math.Max(0, level);

    internal void SetMaximumLevel(int? maximumLevel)
    {
        MaximumLevel = maximumLevel is < 0 ? 0 : maximumLevel;
        Level = ClampLevel(Level);
    }
}

/// <summary>
/// Owns combat timing and shared helpers for Role-controlled level, Laugh, and Masked behavior.
/// Specific rules are supplied by the active SparkleRoleCard; MaskedPower owns its stack count.
/// </summary>
public sealed class MaskSingleton : CustomSingletonModel
{
    public const int DefaultMaxLevel = 3;

    public static int BaseLaugh(int level) => level <= 1 ? 2 : 4;
    public static int EnergyTax(int level) => level <= 1 ? 0 : level == 2 ? 1 : 2;
    public static bool Replays(int level) => level >= 3;

    public MaskSingleton() : base(HookType.Combat)
    {
        MainFile.Logger.Info("\n\n[Sparkle] MaskSingleton subscribed to combat hooks. Celebrate\n\n");
    }

    private static readonly NotNullSpireField<PlayerCombatState, RoleCombatState> States = new(() => new RoleCombatState());

    public static SparkleRoleCard? ActiveRole(Player? player)
        => player?.PlayerCombatState?.AllCards.OfType<SparkleRoleCard>().FirstOrDefault();

    public static RoleCombatState? StateOf(Player? player)
    {
        var combatState = player?.PlayerCombatState;
        if (combatState == null)
            return null;

        var state = States[combatState];
        state.InitializeFor(ActiveRole(player));
        return state;
    }

    public static MaskedPower? MaskedStatus(Player? player)
        => player?.Creature.Powers.OfType<MaskedPower>().FirstOrDefault(power => power.StackCount > 0);

    public static bool IsMasked(Player? player) => MaskedStatus(player) != null;

    /// <summary>Record a resolved Pop attack for the card play currently producing it.</summary>
    public static void MarkPopDamageResolved(CardPlay cardPlay)
    {
        var card = cardPlay.Card;
        if (card is SparkleRoleCard)
            return;

        StateOf(card.Owner)?.MarkPopDamageResolved(cardPlay);
    }

    /// <summary>
    /// The game chooses a card's result pile before BeforeCardPlayed runs, so this must be derived
    /// from the current Masked state rather than marked during the replay itself.
    /// </summary>
    internal static bool ShouldExhaustAfterMaskedReplay(CardModel card)
    {
        var level = BoostLevel(card);
        var role = StateOf(card.Owner)?.RoleCard;
        return level > 0
               && role != null
               && role.AdditionalPlaysForLevel(level) > 0
               && role.ExhaustsAfterReplayAtLevel(level);
    }

    private static bool Eligible(CardModel? card, SparkleRoleCard? role)
    {
        if (card is null || role is null)
            return false;

        return role.AffectsCard(card);
    }

    private static int ResetLevel(Player player)
    {
        var state = StateOf(player);
        return state?.ClampLevel(state.RoleCard?.LevelAfterMaskedEnds ?? 0) ?? 0;
    }

    /// <summary>Set the active Role's level while respecting its configured cap (or lack of one).</summary>
    public static void SetLevel(Player player, int level)
    {
        var state = StateOf(player);
        if (state != null)
            state.SetLevel(level);
    }

    public static void AddLevel(Player player, int amount)
    {
        var state = StateOf(player);
        if (state == null)
            return;

        state.AddLevel(amount);
    }

    public static void SetMaximumLevel(Player player, int? maximumLevel)
    {
        var state = StateOf(player);
        if (state == null)
            return;

        state.SetMaximumLevel(maximumLevel);
    }

    public static void AddMaximumLevel(Player player, int amount)
    {
        var state = StateOf(player);
        if (state == null || state.MaximumLevel == null)
            return;

        var maximum = state.MaximumLevel.Value;
        state.SetMaximumLevel(Math.Max(0, (int)Math.Clamp((long)maximum + amount, 0L, int.MaxValue)));
    }

    public static void AddLaughBonus(Player player, int amount)
    {
        var state = StateOf(player);
        if (state != null)
            state.LaughBonus = (int)Math.Clamp((long)state.LaughBonus + amount, int.MinValue, int.MaxValue);
    }

    public static void AddTemporaryLaughBonus(Player player, int amount)
    {
        var state = StateOf(player);
        if (state != null)
        {
            state.TemporaryLaughBonus = (int)Math.Clamp((long)state.TemporaryLaughBonus + amount, int.MinValue, int.MaxValue);
        }
    }

    /// <summary>
    /// Laugh +<paramref name="amount"/> on the player's next turn only. Works from either side's turn: the bonus is
    /// queued, and goes live when the enemy turn ends (see <see cref="RoleCombatState.NextTurnLaughBonus"/>).
    /// </summary>
    public static void AddNextTurnLaughBonus(Player player, int amount)
    {
        var state = StateOf(player);
        if (state == null || amount <= 0)
            return;

        state.NextTurnLaughBonus = (int)Math.Clamp((long)state.NextTurnLaughBonus + amount, 0L, int.MaxValue);
    }
    
    public static void AddTimedLaughBonus(Player player, int amount, int duration)
    {
        var state = StateOf(player);

        if (state == null || amount <= 0 || duration <= 0)
            return;

        state.TimedLaughBonus += amount;
        state.TimedLaughTurnsRemaining = duration;
    }
    
    public static void SetLaughOverride(Player player, int? value)
    {
        var state = StateOf(player);
        if (state != null)
            state.LaughOverride = value;
    }

    // ------------------------------------------------------------------------------------------------
    // Role and Laugh queries
    // ------------------------------------------------------------------------------------------------

    public static int BoostLevel(CardModel? card)
    {
        if (card == null)
            return 0;

        var state = StateOf(card.Owner);
        var role = state?.RoleCard;
        if (state == null || !Eligible(card, role))
            return 0;

        if (state.ResolvedCard == card)
            return state.ResolvedLevel;

        return IsMasked(card.Owner) ? state.Level : 0;
    }

    public static int LaughValue(RoleCombatState state, int level)
    {
        if (state.LaughOverride is { } fixedValue)
            return Math.Max(0, fixedValue);

        var baseValue = state.RoleCard?.LaughForLevel(level) ?? BaseLaugh(level);

        return Math.Max(0, baseValue + state.LaughBonus + state.TemporaryLaughBonus + state.TimedLaughBonus);
    }

    public static int LaughForLevel(Player? player, int level)
    {
        var state = StateOf(player);
        return state == null ? 0 : LaughValue(state, level);
    }

    /// <summary>Calculate the number of Pop hits represented by a Role level and Masked stacks.</summary>
    public static int PopCount(int roleLevel, int maskedStacks)
        => (int)Math.Clamp((long)Math.Max(0, roleLevel) + Math.Max(0, maskedStacks), 0L, int.MaxValue);

    /// <summary>Current Role level plus Masked stacks, for Role card descriptions.</summary>
    public static int CurrentPopCount(Player? player)
    {
        var state = StateOf(player);
        return state == null ? 0 : PopCount(state.Level, MaskedStatus(player)?.StackCount ?? 0);
    }

    /// <summary>Flat Laugh this card receives from its current Role's Masked behavior.</summary>
    public static int LaughBonusFor(CardModel? card)
    {
        var level = BoostLevel(card);
        if (level <= 0 || card == null)
            return 0;

        var state = StateOf(card.Owner);
        return state == null ? 0 : LaughValue(state, level);
    }

    /// <summary>Laugh at the active Role's current level, for card text and Pop.</summary>
    public static int CurrentLaugh(Player? player)
    {
        var state = StateOf(player);
        if (state == null)
            return 0;

        var effectiveLevel = state.RoleCard?.LaughLevelForCurrentState(
            state, MaskedStatus(player)?.StackCount ?? 0) ?? state.Level;
        return LaughValue(state, effectiveLevel);
    }

    // ------------------------------------------------------------------------------------------------
    // Masked status helpers
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Fool's Mask's play behavior: gain one stack when unmasked, or clear all stacks while keeping Role level.
    /// Other Roles can implement their own behavior directly on their card model.
    /// </summary>
    public static async Task OnMaskPlayed(PlayerChoiceContext choiceContext, CardPlay play)
    {
        var player = play.Player;
        var masked = MaskedStatus(player);
        if (masked != null)
            await masked.ClearAll();
        else
            await MaskedPower.AddStacks(choiceContext, player.Creature, 1, player.Creature, play.Card);
    }

    // ------------------------------------------------------------------------------------------------
    // Hooks
    // ------------------------------------------------------------------------------------------------

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        var state = StateOf(player);
        if (state?.RoleCard != null)
            await state.RoleCard.OnPlayerTurnStarted(choiceContext, player, state);
    }

    public override Task BeforeCardPlayed(CardPlay cardPlay)
    {
        var card = cardPlay.Card;
        var state = StateOf(card.Owner);
        if (state == null)
            return Task.CompletedTask;

        // A nested or overlapping card play may still have a Pop result waiting for its own
        // AfterCardPlayed hook. Clear only this play's stale Pop marker.
        state.ClearPopDamageResolved(cardPlay);

        if (state.ResolvedCard != null && state.ResolvedCard != card)
        {
            state.ResolvedCard = null;
            state.ResolvedLevel = 0;
        }

        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var card = cardPlay.Card;
        var state = StateOf(card.Owner);
        var popDamageResolved = state?.ClearPopDamageResolved(cardPlay) == true;
        if (!popDamageResolved && card.Keywords.Contains(SparkleKeywords.Pop))
            popDamageResolved = await PopLogic.Resolve(choiceContext, cardPlay);

        if (state != null)
            popDamageResolved |= state.ClearPopDamageResolved(cardPlay);

        var role = state?.RoleCard;
        if (state == null || role == null)
            return;

        await role.OnOtherCardPlayed(choiceContext, cardPlay, popDamageResolved, state);

        if (!role.UsesMaskTargetProgression || !Eligible(card, role))
            return;

        if (state.ResolvedCard == card)
        {
            if (cardPlay.IsLastInSeries)
            {
                state.ResolvedCard = null;
                state.ResolvedLevel = 0;
            }

            return;
        }

        // Replay iterations are part of one Fool's Mask target-card action.
        if (!cardPlay.IsFirstInSeries)
            return;

        var masked = MaskedStatus(card.Owner);
        if (masked != null)
        {
            state.ResolvedCard = card;
            state.ResolvedLevel = state.Level;

            var removedLastStack = await masked.SpendOne();
            if (removedLastStack)
                state.SetLevel(ResetLevel(card.Owner));

            if (cardPlay.IsLastInSeries)
            {
                state.ResolvedCard = null;
                state.ResolvedLevel = 0;
            }
        }
        else if (state.MaximumLevel == null || state.Level < state.MaximumLevel.Value)
        {
            AddLevel(card.Owner, 1);
        }
    }

    public override bool TryModifyEnergyCostInCombat(CardModel card, decimal originalCost, out decimal modifiedCost)
    {
        modifiedCost = originalCost;
        if (card.Pile?.Type is not (PileType.Hand or PileType.Play))
            return false;

        var level = BoostLevel(card);
        var state = StateOf(card.Owner);
        var tax = state?.RoleCard?.EnergyTaxForLevel(level) ?? 0;
        if (tax <= 0)
            return false;

        modifiedCost = originalCost + tax;
        return true;
    }

    public override int ModifyCardPlayCount(CardModel card, Creature? target, int playCount)
    {
        var state = StateOf(card.Owner);
        var level = BoostLevel(card);
        var extraPlays = state?.RoleCard?.AdditionalPlaysForLevel(level) ?? 0;
        return extraPlays > 0 ? playCount + extraPlays : playCount;
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (side == CombatSide.Enemy)
        {
            // "Laugh +N next turn" goes live as the enemy turn ends, so it is already in place when the next player
            // turn starts, ahead of every start-of-turn effect (Opening Night reads it).
            var combatState = participants.Select(enemy => enemy.CombatState).FirstOrDefault(cs => cs != null);
            foreach (var owner in combatState?.Players ?? Array.Empty<Player>())
                StateOf(owner)?.PromoteNextTurnLaughBonus();

            return;
        }

        if (side != CombatSide.Player)
            return;

        foreach (var creature in participants)
        {
            var player = creature.Player;
            var state = StateOf(player);
            if (player == null || state?.RoleCard == null)
                continue;
            
            state.ResolvedCard = null;
            state.ResolvedLevel = 0;
            var role = state.RoleCard;
            await role.OnPlayerTurnEnded(choiceContext, player, state);

            state.TemporaryLaughBonus = 0;
            if (state.TimedLaughTurnsRemaining > 0)
            {
                state.TimedLaughTurnsRemaining--;

                if (state.TimedLaughTurnsRemaining <= 0)
                {
                    state.TimedLaughTurnsRemaining = 0;
                    state.TimedLaughBonus = 0;
                }
            }
            
            var masked = MaskedStatus(player);
            switch (role.TurnEndMaskedPolicy)
            {
                case MaskedTurnEndPolicy.ClearAllAndResetLevel when masked != null:
                    await masked.ClearAll();
                    state.SetLevel(ResetLevel(player));
                    break;
                case MaskedTurnEndPolicy.ClearAllKeepLevel when masked != null:
                    await masked.ClearAll();
                    break;
                case MaskedTurnEndPolicy.RemoveOneKeepLevel when masked != null:
                    await masked.RemoveOne();
                    break;
            }
        }
    }
}