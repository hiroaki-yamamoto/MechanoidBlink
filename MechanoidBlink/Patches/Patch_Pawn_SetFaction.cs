using HarmonyLib;
using Verse;

namespace MechanoidBlink.Patches;

/// <summary>
/// Harmony postfix patch on <see cref="Pawn.SetFaction"/> to re-evaluate and assign or remove the
/// Mechanoid Blink Hediff whenever a mechanoid changes factions (e.g. hacked or tamed under colony control).
/// </summary>
/// <remarks>
/// Executes in O(H) time and O(1) space for mechanoids (O(1) for non-mechanoids),
/// where H is the count of hediffs on the pawn.
/// </remarks>
[HarmonyPatch(typeof(Pawn), nameof(Pawn.SetFaction))]
public static class Patch_Pawn_SetFaction
{
    /// <summary>
    /// Postfix handler invoked after a pawn's faction has changed.
    /// </summary>
    /// <param name="__instance">The <see cref="Pawn"/> whose faction changed.</param>
    public static void Postfix(Pawn __instance)
    {
        MechanoidPatchHelper.UpdateIfMechanoid(__instance);
    }
}
