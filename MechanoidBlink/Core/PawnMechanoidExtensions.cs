using Verse;

namespace MechanoidBlink.Core;

/// <summary>
/// Lightweight helper extensions for inspecting mechanoid pawn state in O(1) time and O(1) space.
/// </summary>
internal static class PawnMechanoidExtensions
{
    /// <summary>
    /// Determines whether <paramref name="pawn"/> is non-null and has mechanoid race properties.
    /// </summary>
    /// <param name="pawn">The pawn to inspect.</param>
    /// <returns><see langword="true"/> if the pawn is a mechanoid; otherwise <see langword="false"/>.</returns>
    public static bool IsMechanoidPawn(this Pawn? pawn)
    {
        return pawn?.RaceProps is { IsMechanoid: true };
    }
}
