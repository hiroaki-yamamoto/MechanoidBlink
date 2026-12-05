using HarmonyLib;
using Verse;

namespace MechanoidBlink.Patches;

/// <summary>
/// Harmony postfix patch on <see cref="Pawn.SpawnSetup"/> to evaluate and assign the Mechanoid Blink Hediff
/// the moment a mechanoid appears on a map (raids, mech clusters, gestation, drop pod arrivals).
/// </summary>
/// <remarks>
/// Executes in O(H) time and O(1) space for mechanoids (O(1) for non-mechanoids),
/// where H is the count of hediffs on the pawn.
/// </remarks>
[HarmonyPatch(typeof(Pawn), nameof(Pawn.SpawnSetup))]
public static class Patch_Pawn_SpawnSetup
{
    /// <summary>
    /// Postfix handler invoked after a pawn is spawned into a map.
    /// </summary>
    /// <param name="__instance">The <see cref="Pawn"/> that has just been spawned.</param>
    public static void Postfix(Pawn __instance)
    {
        MechanoidPatchHelper.UpdateIfMechanoid(__instance);
    }
}
