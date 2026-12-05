using RimWorld;
using Verse;

namespace MechanoidBlink.Core;

/// <summary>
/// Default implementation of <see cref="IFactionHostilityChecker"/> using native RimWorld faction logic.
/// </summary>
public sealed class RimWorldFactionHostilityChecker : IFactionHostilityChecker
{
    /// <summary>
    /// Shared singleton instance.
    /// </summary>
    public static readonly RimWorldFactionHostilityChecker Instance = new();

    /// <inheritdoc />
    public bool IsHostileToPlayer(Pawn pawn)
    {
        if (pawn == null)
        {
            return false;
        }

        Faction? playerFaction = Faction.OfPlayer;
        if (playerFaction == null)
        {
            // When player faction is not yet initialized, treat any non-player faction pawn as hostile.
            return pawn.Faction != null && !pawn.Faction.IsPlayer;
        }

        return pawn.HostileTo(playerFaction);
    }
}
