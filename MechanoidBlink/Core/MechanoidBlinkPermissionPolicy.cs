using System;

namespace MechanoidBlink.Core;

/// <summary>
/// Pure C# permission policy evaluating whether a pawn is permitted to blink
/// based on lifecycle state, mechanoid classification, faction hostility, and mod settings.
/// Executes in O(1) time and O(1) space without requiring RimWorld runtime assemblies.
/// </summary>
public static class MechanoidBlinkPermissionPolicy
{
    /// <summary>
    /// Evaluates blink permission for a pawn from pre-extracted attributes.
    /// </summary>
    /// <param name="hasDef">Whether the pawn has a non-null definition.</param>
    /// <param name="isDestroyedOrDead">Whether the pawn is destroyed or dead.</param>
    /// <param name="hasRaceProps">Whether the pawn has race properties.</param>
    /// <param name="isMechanoid">Whether the pawn's race is classified as a mechanoid.</param>
    /// <param name="isValidMechanoidDef">Whether the pawn's definition is a valid living mechanoid pawn definition.</param>
    /// <param name="defName">The pawn definition's defName.</param>
    /// <param name="isHostileToPlayer">Whether the pawn is hostile to the player faction.</param>
    /// <param name="settings">The active settings provider.</param>
    /// <returns><see langword="true"/> if blinking is permitted; otherwise <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="settings"/> is <see langword="null"/>.</exception>
    public static bool Evaluate(
        bool hasDef,
        bool isDestroyedOrDead,
        bool hasRaceProps,
        bool isMechanoid,
        bool isValidMechanoidDef,
        string? defName,
        bool isHostileToPlayer,
        ISettingsProvider settings)
    {
        return Evaluate(
            hasDef,
            isDestroyedOrDead,
            hasRaceProps,
            isMechanoid,
            isValidMechanoidDef,
            defName,
            settings,
            isHostileToPlayer,
            static hostile => hostile);
    }

    /// <summary>
    /// Evaluates blink permission with lazy hostility resolution so hostility checks are only executed
    /// after lifecycle, mechanoid, and defName checks pass. Zero-allocation when paired with a static delegate.
    /// </summary>
    /// <typeparam name="TState">State passed to <paramref name="isHostileToPlayer"/>.</typeparam>
    /// <param name="hasDef">Whether the pawn has a non-null definition.</param>
    /// <param name="isDestroyedOrDead">Whether the pawn is destroyed or dead.</param>
    /// <param name="hasRaceProps">Whether the pawn has race properties.</param>
    /// <param name="isMechanoid">Whether the pawn's race is classified as a mechanoid.</param>
    /// <param name="isValidMechanoidDef">Whether the pawn's definition is a valid living mechanoid pawn definition.</param>
    /// <param name="defName">The pawn definition's defName.</param>
    /// <param name="settings">The active settings provider.</param>
    /// <param name="state">State forwarded to <paramref name="isHostileToPlayer"/>.</param>
    /// <param name="isHostileToPlayer">Delegate evaluating whether the pawn is hostile to the player faction.</param>
    /// <returns><see langword="true"/> if blinking is permitted; otherwise <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="settings"/> or <paramref name="isHostileToPlayer"/> is <see langword="null"/>.</exception>
    public static bool Evaluate<TState>(
        bool hasDef,
        bool isDestroyedOrDead,
        bool hasRaceProps,
        bool isMechanoid,
        bool isValidMechanoidDef,
        string? defName,
        ISettingsProvider settings,
        TState state,
        Func<TState, bool> isHostileToPlayer)
    {
        if (settings == null)
        {
            throw new ArgumentNullException(nameof(settings));
        }

        if (isHostileToPlayer == null)
        {
            throw new ArgumentNullException(nameof(isHostileToPlayer));
        }

        if (!hasDef || isDestroyedOrDead)
        {
            return false;
        }

        if (!hasRaceProps || !isMechanoid)
        {
            return true;
        }

        if (!isValidMechanoidDef)
        {
            return false;
        }

        if (string.IsNullOrEmpty(defName) || !settings.IsMechTypeAllowed(defName))
        {
            return false;
        }

        return isHostileToPlayer(state) ? settings.EnableHostile : settings.EnableFriendly;
    }
}
