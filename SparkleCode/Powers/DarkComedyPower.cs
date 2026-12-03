using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using Sparkle.SparkleCode.MaskSystem;

namespace Sparkle.SparkleCode.Powers;

/// <summary>
/// U-33 Dark Comedy: whenever you are attacked, Laugh +Amount next turn.
/// "Attacked" means an enemy attack that reaches you, even if Block absorbs all of it. One attack counts once,
/// however many hits it has.
/// </summary>

public sealed class DarkComedyPower : SparklePower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override Task AfterAttack(PlayerChoiceContext choiceContext, AttackCommand command)
    {
        var player = Owner.Player;
        var attacker = command.Attacker;
        if (player == null || attacker == null || attacker.Side == Owner.Side)
            return Task.CompletedTask;

        // One AttackCommand is one attack, so the whole result set is tested once. Fully blocked hits are still
        // results, which is what "even if Block absorbs all of it" needs.
        var reachedMe = command.Results.Any(hit => hit.Any(result => result.Receiver == Owner));
        if (!reachedMe)
            return Task.CompletedTask;

        Flash();
        MaskSingleton.AddNextTurnLaughBonus(player, Amount);
        return Task.CompletedTask;
    }
}
