using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Sparkle.SparkleCode.MaskSystem;

namespace Sparkle.SparkleCode.KeywordLogic;

/// <summary>The target set used by one hit in a Pop event.</summary>
public enum PopTargetingMode
{
    RandomEnemy,
    AllEnemies
}

/// <summary>
/// Implement on an active player power to change how Pop hits are targeted.
/// If any active power selects <see cref="PopTargetingMode.AllEnemies"/>, Pop uses AoE targeting.
/// Otherwise, every hit targets a freshly rolled random enemy.
/// </summary>
public interface IPopTargetingModifier
{
    PopTargetingMode PopTargetingMode { get; }
}

/// <summary>
/// Implement on an active player power to add flat damage to every Pop hit (Loud Bang, U-36).
/// The bonus joins the hit's base damage (Laugh) before Vulnerable and Trick apply, as the Deck Map (2.4) specifies.
/// Bonuses from several powers add up.
/// </summary>
public interface IPopDamageModifier
{
    int PopDamageBonus { get; }
}

internal static class PopLogic
{
    private static readonly MethodInfo SetAttackDamageProps =
        AccessTools.PropertySetter(typeof(AttackCommand), nameof(AttackCommand.DamageProps))
        ?? throw new MissingMethodException(typeof(AttackCommand).FullName, "set_DamageProps");

    /// <summary>
    /// Resolve one Pop event. True means at least one target received nonzero unblocked damage.
    /// </summary>
    public static async Task<bool> Resolve(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay,
        int hitCount = 1,
        int? laughPerHit = null)
    {
        var card = cardPlay.Card;
        var combatState = card.CombatState;
        var laugh = laughPerHit ?? MaskSingleton.CurrentLaugh(card.Owner);

        // Flat bonus on every hit (Loud Bang): part of the base damage, so Vulnerable and Trick multiply it.
        var damagePerHit = laugh + card.Owner.Creature.Powers
            .OfType<IPopDamageModifier>()
            .Sum(modifier => modifier.PopDamageBonus);
        if (damagePerHit <= 0 || hitCount <= 0 || combatState == null || !combatState.HittableEnemies.Any())
            return false;

        var targetingMode = card.Owner.Creature.Powers
            .OfType<IPopTargetingModifier>()
            .Any(modifier => modifier.PopTargetingMode == PopTargetingMode.AllEnemies)
                ? PopTargetingMode.AllEnemies
                : PopTargetingMode.RandomEnemy;

        using var laughSuppression = LaughPatches.SuppressLaughFor(card);
        var resolvedAtLeastOneHit = false;
        for (var hit = 0; hit < hitCount; hit++)
        {
            // Avoid issuing empty attacks after the last target has died. HittableEnemies is the
            // same target set used by the game's random and all-opponent attack builders.
            if (!combatState.HittableEnemies.Any())
                break;

            var attack = DamageCmd.Attack(damagePerHit).FromCard(card, cardPlay);
            attack = targetingMode switch
            {
                PopTargetingMode.RandomEnemy => attack.TargetingRandomOpponents(combatState),
                PopTargetingMode.AllEnemies => attack.TargetingAllOpponents(combatState),
                _ => throw new ArgumentOutOfRangeException(nameof(targetingMode), targetingMode, null)
            };

            // The index advances once per Pop hit. In AoE mode this one attack targets all enemies,
            // so all of them share the same odd/even Block-ignore result for this hit.
            if (hit % 2 == 0)
                SetAttackDamageProps.Invoke(attack, [attack.DamageProps | ValueProp.Unblockable]);

            await attack.Execute(choiceContext);
            resolvedAtLeastOneHit |= attack.Results.Any(hitResults =>
                hitResults.Any(damageResult => damageResult.UnblockedDamage > 0));
        }

        if (!resolvedAtLeastOneHit)
            return false;

        MaskSingleton.MarkPopDamageResolved(cardPlay);
        return true;
    }
}