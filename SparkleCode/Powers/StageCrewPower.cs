using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Sparkle.SparkleCode.MaskSystem;

namespace Sparkle.SparkleCode.Powers;

public sealed class StageCrewPower : CustomPowerModel
{
    private const int LAUGH_GAIN = 1;
    private const int BLOCK_GAIN = 2;

    private enum Played
    {
        None,
        Attack,
        Skill,
        Other
    }

    private sealed class Data
    {
        public Played Previous;
    }

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("LaughGain", LAUGH_GAIN),
        new DynamicVar("BlockGain", BLOCK_GAIN)
    ];

    protected override object InitInternalData() => new Data();

    private Data State => GetInternalData<Data>();

    public override Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player.Creature == Owner)
            State.Previous = Played.None;
        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var card = cardPlay.Card;
        if (!cardPlay.IsFirstInSeries
            || card.Owner.Creature != Owner
            || RoleCardPatches.IsRoleCard(card))
        {
            return;
        }

        var previous = State.Previous;
        State.Previous = card.Type switch
        {
            CardType.Attack => Played.Attack,
            CardType.Skill => Played.Skill,
            _ => Played.Other
        };

        // Powers run before MaskSingleton in the hook order, so a Skill that also Pops reads the Laugh gained here.
        if (card.Type == CardType.Skill && previous == Played.Attack)
            MaskSingleton.AddTemporaryLaughBonus(Owner.Player!, LAUGH_GAIN);
        else if (card.Type == CardType.Attack && previous == Played.Skill)
            await CreatureCmd.GainBlock(Owner, BLOCK_GAIN, ValueProp.Unpowered, null);
    }
}