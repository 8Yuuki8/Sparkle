using System.Reflection;
using System.Reflection.Emit;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Cards;
using MegaCrit.Sts2.Core.Nodes.Cards.Holders;
using Sparkle.SparkleCode.Cards.Role;

namespace Sparkle.SparkleCode.MaskSystem;

/// <summary>
/// Tints the hand glow of Kick and Defend by Role level, only while Fool's Mask is the Role.
///
/// The game picks the glow in NHandCardHolder.UpdateCard (and the quick pulse in NHandCardHolder.Flash):
/// it assigns NCardHighlight.playableColor first, and only afterwards lets ShouldGlowRed / ShouldGlowGold override it.
/// The transpiler swaps that single static read for <see cref="PlayableGlowFor"/>, so red and gold keep their priority,
/// unplayable cards still fade their glow out, and every other card keeps the vanilla cyan.
/// </summary>
public static class RoleLevelGlowPatches
{
    // Vanilla already owns cyan (playable), gold and crimson (red),
    // so the ramp climbs green -> violet -> white (WIP, in need of fine-tuning)
    // Index 0 is Lv 1; Lv 0 keeps NCardHighlight.playableColor.
    private static readonly Color[] LevelGlows =
    [
        new Color("#9CFF4D"), // Lv 1: lime, warm-up (Laugh 2, +1 Energy)
        new Color("#9A66FF"), // Lv 2: violet, stage lights (Laugh 4, +2 Energy)
        new Color("#FFFFFF")  // Lv 3: white-hot finale (Laugh 4, +2 Energy, replays once, then Exhausts)
    ];

    private static bool _warned;

    /// <summary>
    /// The glow this card should show instead of the vanilla cyan, or null to keep the vanilla cyan.
    /// Only the cards Fool's Mask can empower (Kick and Defend) qualify, only while Fool's Mask is the Role,
    /// and only from Role level 1 upwards.
    /// </summary>
    public static Color? GlowFor(CardModel? card)
    {
        // Cheap type check first: this runs for every playable card in hand on every hand refresh.
        if (card is not IMaskTarget { InteractsWithMask: true })
            return null;

        var state = MaskSingleton.StateOf(card.Owner);
        if (state is null || state.RoleCard is not FoolsMask role || !role.AffectsCard(card))
            return null;

        // Lv 0 keeps the default blue.
        if (state.Level <= 0)
            return null;

        return LevelGlows[Math.Min(state.Level, LevelGlows.Length) - 1];
    }

    /// <summary> What the patched methods call instead of reading <c>NCardHighlight.playableColor</c>.</summary>
    public static Color PlayableGlowFor(NHandCardHolder holder)
    {
        try
        {
            return GlowFor(holder.CardModel) ?? NCardHighlight.playableColor;
        }
        catch (Exception exception)
        {
            // This runs inside the hand UI refresh, so a bug here must never break it: fall back to vanilla.
            if (!_warned)
            {
                _warned = true;
                MainFile.Logger.Warn($"\nRole level glow failed, using the vanilla blue: {exception}\n", 2);
            }

            return NCardHighlight.playableColor;
        }
    }

    [HarmonyPatch]
    private static class UseLevelGlowInsteadOfPlayableBlue
    {
        private static readonly FieldInfo PlayableColor =
            AccessTools.Field(typeof(NCardHighlight), nameof(NCardHighlight.playableColor))
            ?? throw new MissingFieldException(typeof(NCardHighlight).FullName, nameof(NCardHighlight.playableColor));

        private static readonly MethodInfo PlayableGlowForMethod =
            AccessTools.Method(typeof(RoleLevelGlowPatches), nameof(PlayableGlowFor))
            ?? throw new MissingMethodException(typeof(RoleLevelGlowPatches).FullName, nameof(PlayableGlowFor));

        // UpdateCard paints the glow (and its fade); Flash paints the quick overlay pulse. Both start from playableColor.
        private static IEnumerable<MethodBase> TargetMethods()
        {
            yield return AccessTools.Method(typeof(NHandCardHolder), nameof(NHandCardHolder.UpdateCard))
                         ?? throw new MissingMethodException(typeof(NHandCardHolder).FullName,
                             nameof(NHandCardHolder.UpdateCard));
            yield return AccessTools.Method(typeof(NHandCardHolder), nameof(NHandCardHolder.Flash))
                         ?? throw new MissingMethodException(typeof(NHandCardHolder).FullName,
                             nameof(NHandCardHolder.Flash));
        }

        [HarmonyTranspiler]
        private static IEnumerable<CodeInstruction> SwapInLevelGlow(IEnumerable<CodeInstruction> instructions, MethodBase original)
        {
            var swapped = 0;
            foreach (var instruction in instructions)
            {
                if (!instruction.LoadsField(PlayableColor))
                {
                    yield return instruction;
                    continue;
                }

                // Important do not touch! it's LDSFLD and LDARG!!!
                // ldsfld NCardHighlight.playableColor  =>  ldarg.0 (the holder), call PlayableGlowFor(holder)
                yield return new CodeInstruction(OpCodes.Ldarg_0).MoveLabelsFrom(instruction);
                yield return new CodeInstruction(OpCodes.Call, PlayableGlowForMethod);
                
                swapped++;
            }

            if (swapped == 0)
                throw new InvalidOperationException($"\nCould not find NCardHighlight.playableColor in NHandCardHolder.{original.Name}\n.");
        }
    }
}
