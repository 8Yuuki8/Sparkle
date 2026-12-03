using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Sparkle.SparkleCode.Character;
using Sparkle.SparkleCode.Enchantment;
using Sparkle.SparkleCode.KeywordLogic;
using Sparkle.SparkleCode.MaskSystem;

namespace Sparkle.SparkleCode.Cards.Role;

public class Hanabi() : SparkleRoleCard(TargetType.None)
{
    // Index: RL-01
    
    // Keep Hanabi visually distinct from Fool's Mask: a near-black brown frame with a muted purple banner.
    protected override float FrameHue => 0.953f;
    protected override float FrameSaturation => 1.172f;

    protected override float BannerHue => 0.44f;
    protected override float BannerSaturation => 0.459f;

    private sealed class TurnState
    {
        public bool IsPlayerTurnActive { get; set; }
        public bool PlayedDamagingPop { get; set; }
    }

    protected override HashSet<CardTag> CanonicalTags => [SparkleCardTags.RoleCard];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new MaskLevelVar(),
        new LaughVar(),
        new HanabiPopCountVar()
    ];

    public override int? MaximumRoleLevel => null;

    /// <summary>The enchantment The Tavern's Upgrade option applies to Hanabi.</summary>
    public override MegaCrit.Sts2.Core.Models.EnchantmentModel UpgradeEnchantment
        => MegaCrit.Sts2.Core.Models.ModelDb.Enchantment<BaloonParty>();

    // Streamer Prep: starts each combat at Role level 3 instead of 0.
    public override int InitialRoleLevel => Enchantment is BaloonParty ? 3 : BaseInitialRoleLevel;

    public override bool UsesMaskTargetProgression => false;

    public override int LaughLevelForCurrentState(RoleCombatState state, int maskedStacks)
        => MaskSingleton.PopCount(state.Level, maskedStacks);

    public override MaskedTurnEndPolicy TurnEndMaskedPolicy
        => MaskedTurnEndPolicy.RemoveOneKeepLevel;

    public override async Task OnPlayerTurnStarted(
        PlayerChoiceContext choiceContext,
        Player player,
        RoleCombatState state)
    {
        var turnState = state.GetOrCreateExtension(static () => new TurnState());
        turnState.IsPlayerTurnActive = true;
        turnState.PlayedDamagingPop = false;

        await MaskedPower.AddStacks(choiceContext, player.Creature, 1, player.Creature, this);
    }

    public override Task OnPlayerTurnEnded(
        PlayerChoiceContext choiceContext,
        Player player,
        RoleCombatState state)
    {
        var turnState = state.GetOrCreateExtension(static () => new TurnState());
        if (turnState.IsPlayerTurnActive && !turnState.PlayedDamagingPop)
            state.AddLevel(-1);

        turnState.IsPlayerTurnActive = false;
        turnState.PlayedDamagingPop = false;
        return Task.CompletedTask;
    }

    public override Task OnOtherCardPlayed(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay,
        bool popDamageResolved,
        RoleCombatState state)
    {
        var turnState = state.GetOrCreateExtension(static () => new TurnState());
        if (turnState.IsPlayerTurnActive && popDamageResolved)
        {
            state.AddLevel(2);
            turnState.PlayedDamagingPop = true;
        }

        return Task.CompletedTask;
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        var player = play.Player;
        var state = MaskSingleton.StateOf(player);
        if (state == null || MaskSingleton.ActiveRole(player) is not Hanabi || state.Level <= 0)
            return;

        var masked = MaskSingleton.MaskedStatus(player);
        var maskedStacks = masked?.StackCount ?? 0;
        var hitCount = MaskSingleton.PopCount(state.Level, maskedStacks);
        var laugh = MaskSingleton.CurrentLaugh(player);

        // Snapshot the values, then spend them before resolving the resulting single Pop event.
        MaskSingleton.SetLevel(player, 0);
        if (masked != null)
            await masked.ClearAll();

        await PopLogic.Resolve(choiceContext, play, hitCount, laugh);
    }
}