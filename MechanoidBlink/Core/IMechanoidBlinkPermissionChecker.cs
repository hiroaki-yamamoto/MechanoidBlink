using Verse;

namespace MechanoidBlink.Core;

/// <summary>
/// Interface for checking whether a mechanoid pawn is permitted to use AutoBlink.
/// </summary>
public interface IMechanoidBlinkPermissionChecker
{
    /// <summary>
    /// Checks whether the specified <paramref name="pawn"/> is allowed to use AutoBlink.
    /// </summary>
    /// <param name="pawn">The pawn to check.</param>
    /// <returns><see langword="true"/> if allowed to blink; otherwise <see langword="false"/>.</returns>
    bool IsBlinkAllowed(Pawn pawn);
}
