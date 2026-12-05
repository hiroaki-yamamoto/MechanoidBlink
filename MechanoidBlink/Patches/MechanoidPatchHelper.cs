using MechanoidBlink.Core;
using Verse;

namespace MechanoidBlink.Patches;

/// <summary>
/// Shared dispatch helper for Harmony patches that synchronize the Mechanoid Blink Hediff
/// when a mechanoid pawn changes lifecycle, faction, or mental state.
/// </summary>
internal static class MechanoidPatchHelper
{
    /// <summary>
    /// Updates the Mechanoid Blink Hediff if <paramref name="pawn"/> is a mechanoid.
    /// Executes in O(1) time for non-mechanoids and O(H) time for mechanoids.
    /// </summary>
    /// <param name="pawn">The pawn affected by a patched game event.</param>
    public static void UpdateIfMechanoid(Pawn? pawn)
    {
        if (pawn.IsMechanoidPawn())
        {
            MechanoidBlinkHediffManager.UpdateMechanoid(pawn);
        }
    }
}
