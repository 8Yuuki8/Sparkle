using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using Sparkle.SparkleCode.Character;
using Sparkle.SparkleCode.Enchantment;
using Sparkle.SparkleCode.MaskSystem;

namespace Sparkle.SparkleCode.Cards.Role;

/// <summary>
/// Sparxie: "the straight man is the Weak one". Role level rises with Trick cards and falls at turn end.
/// Playing it gives Weak (which Trick cards turn into a bonus) and Laugh worth of Strength for the turn.
/// </summary>
public class Sparxie() : SparkleRoleCard(TargetType.Self)
{
    // Index: RL-03

    // TODO: pick Sparxie's palette. These are placeholders copied from Hanabi.
    protected override float FrameHue => 0.953f;
    protected override float FrameSaturation => 1.172f;

    protected override float BannerHue => 0.44f;
    protected override float BannerSaturation => 0.459f;

    /// <summary>Per-combat data kept on the shared RoleCombatState.</summary>
    private sealed class SparxieState
    {
        /// <summary>Player turns started this combat.</summary>
        public int PlayerTurns { get; set; }

        /// <summary>PlayerTurns when Sparxie was last played, for the every-other-turn rule.</summary>
        public int? LastPlayedTurn { get; set; }

        /// <summary>Strength Sparxie granted this turn, taken back at turn end.</summary>
        public int StrengthGranted { get; set; }
    }

    protected override HashSet<CardTag> CanonicalTags => [SparkleCardTags.RoleCard];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new MaskLevelVar(),
        new LaughVar()
    ];

    /// <summary>The enchantment The Tavern's Upgrade option applies to Sparxie.</summary>
    public override EnchantmentModel UpgradeEnchantment
        => ModelDb.Enchantment<Sparxicle>();

    // Sparxie does not use Kick/Defend progression or Masked, so stray Masked stacks must never move its level.
    public override bool UsesMaskTargetProgression => false;

    public override MaskedTurnEndPolicy TurnEndMaskedPolicy => MaskedTurnEndPolicy.Keep;

    // Masked cannot be gained under Sparxie (see MaskedPower.AddStacks).
    public override bool CanGainMasked => false;

    /// <summary>
    /// Playable at Role level 1 or higher, and only every other turn: not on the turn after it was played.
    /// </summary>
    protected override bool IsPlayable
    {
        get
        {
            if (!IsMutable)
                return true;

            var state = MaskSingleton.StateOf(Owner);
            if (state == null)
                return true;

            if (state.Level <= 0)
                return false;

            var sparxie = state.GetOrCreateExtension(static () => new SparxieState());
            return sparxie.LastPlayedTurn is not { } last || sparxie.PlayerTurns - last >= 2;
        }
    }

    public override Task OnPlayerTurnStarted(
        PlayerChoiceContext choiceContext,
        Player player,
        RoleCombatState state)
    {
        state.GetOrCreateExtension(static () => new SparxieState()).PlayerTurns++;
        return Task.CompletedTask;
    }

    public override async Task OnPlayerTurnEnded(
        PlayerChoiceContext choiceContext,
        Player player,
        RoleCombatState state)
    {
        var sparxie = state.GetOrCreateExtension(static () => new SparxieState());

        // "Strength this turn": take back exactly what Sparxie granted, so other Strength stays untouched.
        if (sparxie.StrengthGranted != 0)
        {
            var granted = sparxie.StrengthGranted;
            sparxie.StrengthGranted = 0;
            await PowerCmd.Apply<StrengthPower>(choiceContext, player.Creature, -granted, player.Creature, this);
        }

        // Sparxicle: Role level no longer falls.
        if (Enchantment is not Sparxicle)
            state.AddLevel(-1);
    }

    public override Task OnOtherCardPlayed(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay,
        bool popDamageResolved,
        RoleCombatState state)
    {
        // +1 per Trick card played. Replays of the same card count once.
        if (cardPlay.IsFirstInSeries && cardPlay.Card.Keywords.Contains(SparkleKeywords.Trick))
            state.AddLevel(1);

        return Task.CompletedTask;
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        var player = play.Player;
        var state = MaskSingleton.StateOf(player);
        if (state == null || MaskSingleton.ActiveRole(player) is not Sparxie || state.Level <= 0)
            return;

        // Snapshot Laugh before anything changes, and record the play for the every-other-turn rule.
        var laugh = MaskSingleton.CurrentLaugh(player);
        var sparxie = state.GetOrCreateExtension(static () => new SparxieState());
        sparxie.LastPlayedTurn = sparxie.PlayerTurns;

        await PowerCmd.Apply<WeakPower>(choiceContext, player.Creature, 1, player.Creature, this);

        if (laugh > 0)
        {
            sparxie.StrengthGranted += laugh;
            await PowerCmd.Apply<StrengthPower>(choiceContext, player.Creature, laugh, player.Creature, this);
        }
    }
}