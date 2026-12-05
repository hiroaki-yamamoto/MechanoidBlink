using Verse;

namespace MechanoidBlink.Core;

/// <summary>
/// Abstraction for determining whether a pawn is hostile to the player faction,
/// enabling isolated unit testing without RimWorld faction manager state.
/// </summary>
public interface IFactionHostilityChecker
{
    /// <summary>
    /// Determines whether <paramref name="pawn"/> is currently hostile to the player faction.
    /// </summary>
    /// <param name="pawn">The pawn to evaluate.</param>
    /// <returns><see langword="true"/> if the pawn is hostile to the player; otherwise <see langword="false"/>.</returns>
    bool IsHostileToPlayer(Pawn pawn);
}
