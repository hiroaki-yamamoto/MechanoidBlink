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
    /// <param name="context">Immutable snapshot of pawn attributes.</param>
    /// <param name="isHostileToPlayer">Whether the pawn is hostile to the player faction.</param>
    /// <param name="settings">The active settings provider.</param>
    /// <returns><see langword="true"/> if blinking is permitted; otherwise <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="settings"/> is <see langword="null"/>.</exception>
    public static bool Evaluate(
        in MechanoidPermissionContext context,
        bool isHostileToPlayer,
        ISettingsProvider settings)
    {
        return Evaluate(
            in context,
            settings,
            isHostileToPlayer,
            static hostile => hostile);
    }

    /// <summary>
    /// Evaluates blink permission with lazy hostility resolution so hostility checks are only executed
    /// after lifecycle, mechanoid, and defName checks pass. Zero-allocation when paired with a static delegate.
    /// </summary>
    /// <typeparam name="TState">State passed to <paramref name="isHostileToPlayer"/>.</typeparam>
    /// <param name="context">Immutable snapshot of pawn attributes.</param>
    /// <param name="settings">The active settings provider.</param>
    /// <param name="state">State forwarded to <paramref name="isHostileToPlayer"/>.</param>
    /// <param name="isHostileToPlayer">Delegate evaluating whether the pawn is hostile to the player faction.</param>
    /// <returns><see langword="true"/> if blinking is permitted; otherwise <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="settings"/> or <paramref name="isHostileToPlayer"/> is <see langword="null"/>.</exception>
    public static bool Evaluate<TState>(
        in MechanoidPermissionContext context,
        ISettingsProvider settings,
        TState state,
        Func<TState, bool> isHostileToPlayer)
    {
        ArgumentNullException.ThrowIfNull(settings);
        ArgumentNullException.ThrowIfNull(isHostileToPlayer);

        if (!context.HasDef || context.IsDestroyedOrDead)
        {
            return false;
        }

        if (!context.HasRaceProps || !context.IsMechanoid)
        {
            return true;
        }

        if (!context.IsValidMechanoidDef)
        {
            return false;
        }

        if (string.IsNullOrEmpty(context.DefName) || !settings.IsMechTypeAllowed(context.DefName))
        {
            return false;
        }

        return isHostileToPlayer(state) ? settings.EnableHostile : settings.EnableFriendly;
    }
}
