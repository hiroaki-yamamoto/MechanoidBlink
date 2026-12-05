using System;
using System.Collections.Generic;
using Verse;

namespace MechanoidBlink.Core;

/// <summary>
/// Static registry facade responsible for discovering and caching all mechanoid types.
/// Delegates queries to an injectable <see cref="IMechanoidRegistry"/> instance for testability.
/// </summary>
public static class MechanoidRegistry
{
    private static IMechanoidRegistry instance = new MechanoidRegistryService();

    /// <summary>
    /// Gets or sets the active <see cref="IMechanoidRegistry"/> implementation.
    /// Can be swapped during unit tests for mock implementations.
    /// </summary>
    /// <exception cref="ArgumentNullException">Thrown when assigning <see langword="null"/>.</exception>
    public static IMechanoidRegistry Instance
    {
        get => instance;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            instance = value;
        }
    }

    /// <summary>
    /// Gets all mechanoid ThingDefs registered in the game, ordered by label or defName.
    /// </summary>
    public static IReadOnlyList<ThingDef> AllMechanoids => Instance.AllMechanoids;

    /// <summary>
    /// Gets all mechanoid defNames without creating new allocations.
    /// </summary>
    public static IReadOnlyList<string> AllMechanoidDefNames => Instance.AllMechanoidDefNames;

    /// <summary>
    /// Determines whether the given <see cref="ThingDef"/> is a valid mechanoid pawn according to RimWorld's framework.
    /// Executes in O(1) time.
    /// </summary>
    public static bool IsMechanoidDef(ThingDef? def) => Instance.IsMechanoidDef(def);

    /// <summary>
    /// Determines whether the given <paramref name="defName"/> corresponds to a valid mechanoid pawn in O(1) time.
    /// </summary>
    public static bool IsMechanoidDefName(string? defName) => Instance.IsMechanoidDefName(defName);

    /// <summary>
    /// Clears the cached list of mechanoids, forcing a reload on the next query.
    /// </summary>
    public static void ResetCache() => Instance.ResetCache();
}
