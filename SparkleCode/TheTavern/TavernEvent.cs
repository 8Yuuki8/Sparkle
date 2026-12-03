using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.Runs;
using Sparkle.SparkleCode.Cards.Role;
using Sparkle.SparkleCode.MaskSystem;

namespace Sparkle.SparkleCode.TheTavern;

/// <summary>
/// The Tavern: a forced-only event offered right after the Act 2 and Act 3 Ancient events
/// (see TavernTriggerPatch). autoAdd:false keeps it out of the random event pools.
/// Options: Upgrade (applies the Role's own enchantment, SparkleRoleCard.UpgradeEnchantment, once; Role cards
/// cannot be upgraded the normal way), Morph it into another random Role, or Skip
/// (Skip only appears once the Role card already has its enchantment; Upgrade is then locked).
/// In co-op every player gets their own instance of this event. Players with no Role card, or who already
/// resolved this act's Tavern (for example, after a reload), see a single Leave option instead.
/// </summary>
public sealed class TavernEvent() : CustomEventModel(autoAdd: false)
{
    private CardModel? _role;
    private CardModel? _morphTarget;

    private int ActIndex => ((RunState)Owner!.RunState).CurrentActIndex;

    // Pray for a good art commission.
    public override string? CustomInitialPortraitPath => ImageHelper.GetImagePath("events/tavern_event.png");
    public override string? CustomBackgroundScenePath => SceneHelper.GetScenePath("events/background_scenes/tavern_event");

    protected override IReadOnlyList<EventOption> GenerateInitialOptions()
    {
        _role = TavernRoles.Find(Owner!);

        // Never throw here: in a mixed party another character has no Role card, and an exception while the event
        // is created would break the room for everyone.
        if (_role is not SparkleRoleCard role || TavernState.IsHandled(Owner!, ActIndex))
        {
            return [Option(Leave)];
        }

        // Rolled once, from the run seed and this player's id, so a reload cannot reroll it,
        // and two Sparkle players do not mirror each other.
        _morphTarget = TavernRoles.RollMorphTarget(Owner!, _role);

        // "Already upgraded" means the Role card carries its enchantment. CardCmd.Enchant throws when CanEnchant is
        // false, so Upgrade is only offered when it can succeed.
        var upgrade = role.UpgradeEnchantment;
        bool enchanted = role.Enchantment != null;

        var options = new List<EventOption>
        {
            enchanted || !upgrade.CanEnchant(role)
                ? LockedOption("UPGRADE_LOCKED")
                : Option(Upgrade, upgrade.HoverTips)
        };

        if (_morphTarget != null)
        {
            options.Add(Option(Morph));
        }

        if (enchanted)
        {
            options.Add(Option(Skip));
        }

        return options;
    }
    

    public Task Upgrade()
    {
        var role = (SparkleRoleCard)_role!;

        // ToMutable() needs the canonical model, so the enchantment is never created with `new`.
        // CardCmd.Enchant is synchronous and touches no piles, so (unlike Morph's Transform) it needs no
        // RoleCardMutationScope.
        CardCmd.Enchant(role.UpgradeEnchantment.ToMutable(), role, 1m);

        // Unlike CardCmd.Upgrade, Enchant plays no effect of its own: show the Role card in the event's preview.
        CardCmd.Preview(role, style: CardPreviewStyle.EventLayout);

        Commit();
        SetEventFinished(PageDescription("UPGRADE"));
        return Task.CompletedTask;
    }

    public async Task Morph()
    {
        using (RoleCardMutationScope.Allow(_role!))
        {
            CardModel replacement = Owner!.RunState.CreateCard(_morphTarget!, Owner!);

            await CardCmd.Transform(_role!, replacement, CardPreviewStyle.EventLayout);
        }

        Commit();
        SetEventFinished(PageDescription("MORPH"));
    }

    public Task Skip()
    {
        Commit();
        SetEventFinished(PageDescription("SKIP"));
        return Task.CompletedTask;
    }

    public Task Leave()
    {
        SetEventFinished(PageDescription("LEAVE"));
        return Task.CompletedTask;
    }

    // Marks this act's Tavern as handled. Called only when a choice commits, so quitting mid-event
    // simply offers the Tavern again after the Ancient's Proceed.
    private void Commit() => TavernState.MarkHandled(Owner!, ActIndex);
}