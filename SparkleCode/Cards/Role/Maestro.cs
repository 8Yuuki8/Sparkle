using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using Sparkle.SparkleCode.Cards.Token;
using Sparkle.SparkleCode.Character;
using Sparkle.SparkleCode.Enchantment;
using Sparkle.SparkleCode.MaskSystem;

namespace Sparkle.SparkleCode.Cards.Role;

[Pool(typeof(SparkleCardPool))]
public sealed class Maestro() : SparkleRoleCard(TargetType.Self)
{
    // Index: RL-01
    
    private const int FIXED_LAUGH = 3;
    
    private const int MAX_STREAK = 3;
    
    protected override int BaseInitialRoleLevel => 1;
    public override int? MaximumRoleLevel => 1;
    public override int LevelAfterMaskedEnds => 1;
    public override int LaughForLevel(int level) => FIXED_LAUGH;

    // ---- No Masked, no Kick and Defend progression -------------------------------------------------------------
    public override bool CanGainMasked => false;
    public override bool UsesMaskTargetProgression => false;
    public override MaskedTurnEndPolicy TurnEndMaskedPolicy => MaskedTurnEndPolicy.Keep;

    public override MegaCrit.Sts2.Core.Models.EnchantmentModel UpgradeEnchantment
        => ModelDb.Enchantment<MaestroEnchantment>();
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [new LaughVar()];

    private enum Kind
    {
        None,
        RisingStar,
        Comet
    }

    private sealed class RecallState
    {
        public bool UsedThisTurn;
        public Kind LastKind;
        public int Streak;
    }

    private RecallState? PeekState()
        => MaskSingleton.StateOf(Owner)?.GetOrCreateExtension(() => new RecallState());

    // Once per turn: unplayable after the first play of the turn (a play that resolved to nothing counts).
    protected override bool IsPlayable => !IsMutable || PeekState() is not { UsedThisTurn: true };

    public override Task OnPlayerTurnStarted(PlayerChoiceContext choiceContext, Player player, RoleCombatState state)
    {
        state.GetOrCreateExtension(() => new RecallState()).UsedThisTurn = false;
        return Task.CompletedTask;
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var data = PeekState();
        if (data == null)
            return;

        data.UsedThisTurn = true;

        var recalls = Enchantment is MaestroEnchantment ? 2 : 1;
        for (var i = 0; i < recalls; i++)
        {
            var card = PickRecall(data);
            if (card == null)
                break; // nothing left in the Draw Pile: resolves to nothing

            await CardPileCmd.Add(card, PileType.Hand);
        }
    }

    private CardModel? PickRecall(RecallState data)
    {
        var drawPile = Owner.PlayerCombatState?.DrawPile;
        if (drawPile == null)
            return null;

        var stars = drawPile.Cards.Where(card => card is RisingStar).ToList();
        var comets = drawPile.Cards.Where(card => card is Comet).ToList();
        if (stars.Count == 0 && comets.Count == 0)
            return null;

        List<CardModel> candidates;
        if (stars.Count > 0 && comets.Count > 0)
        {
            // Hidden pity: only while both are in the Draw Pile. Otherwise, it is a plain random pick over every candidate.
            candidates = data.Streak >= MAX_STREAK
                ? (data.LastKind == Kind.RisingStar ? comets : stars)
                : stars.Concat(comets).ToList();
        }
        else
        {
            candidates = stars.Count > 0 ? stars : comets;
        }

        // CombatCardGeneration is the stream BaseLib itself uses. Swap it if your build has a card-selection stream.
        var pick = Owner.RunState.Rng.CombatCardGeneration.NextItem(candidates)!;

        var kind = pick is RisingStar ? Kind.RisingStar : Kind.Comet;
        data.Streak = kind == data.LastKind ? data.Streak + 1 : 1;
        data.LastKind = kind;
        return pick;
    }
}