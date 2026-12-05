using System;
using System.Collections.Generic;
using MechanoidBlink.Core;

namespace MechanoidBlink.Settings;

/// <summary>
/// Pure C# helper operations for mechanoid blink settings state management.
/// Decoupled from RimWorld's <c>ModSettings</c> so core settings behavior can be unit-tested
/// without RimWorld runtime assemblies.
/// </summary>
public static class MechanoidBlinkSettingsLogic
{
    /// <summary>
    /// Determines whether the specified mechanoid <paramref name="defName"/> is allowed to blink.
    /// Executes in O(1) time and O(1) space.
    /// </summary>
    /// <param name="initialized">Whether the allowed mechanoid set has been initialized.</param>
    /// <param name="allowedMechDefs">The set of allowed mechanoid defNames.</param>
    /// <param name="defName">The mechanoid defName to check.</param>
    /// <returns><see langword="true"/> if allowed; otherwise <see langword="false"/>.</returns>
    public static bool IsMechTypeAllowed(bool initialized, HashSet<string> allowedMechDefs, string? defName)
    {
        if (string.IsNullOrEmpty(defName))
        {
            return false;
        }

        if (!initialized)
        {
            return true;
        }

        return allowedMechDefs.Contains(defName);
    }

    /// <summary>
    /// Updates whether a specific mechanoid <paramref name="defName"/> is allowed to blink.
    /// Executes in O(1) amortized time and O(1) space.
    /// </summary>
    /// <param name="initialized">Tracks whether settings have been initialized; set to <see langword="true"/> on valid input.</param>
    /// <param name="allowedMechDefs">The set of allowed mechanoid defNames.</param>
    /// <param name="defName">The mechanoid defName to update.</param>
    /// <param name="allowed"><see langword="true"/> to allow blinking; <see langword="false"/> to disallow.</param>
    public static void SetMechTypeAllowed(ref bool initialized, HashSet<string> allowedMechDefs, string? defName, bool allowed)
    {
        if (string.IsNullOrEmpty(defName))
        {
            return;
        }

        initialized = true;
        if (allowed)
        {
            allowedMechDefs.Add(defName);
        }
        else
        {
            allowedMechDefs.Remove(defName);
        }
    }

    /// <summary>
    /// Replaces the allowed set with all non-empty defNames from <paramref name="allDefNames"/>.
    /// Executes in O(N) time and O(N) space where N is the count of defNames.
    /// </summary>
    /// <param name="initialized">Set to <see langword="true"/>.</param>
    /// <param name="allowedMechDefs">The set to populate.</param>
    /// <param name="allDefNames">All available mechanoid defNames.</param>
    public static void SelectAll(ref bool initialized, HashSet<string> allowedMechDefs, IEnumerable<string>? allDefNames)
    {
        initialized = true;
        allowedMechDefs.Clear();
        if (allDefNames == null)
        {
            return;
        }

        if (allDefNames is IReadOnlyCollection<string> readOnlyCollection)
        {
            allowedMechDefs.EnsureCapacity(readOnlyCollection.Count);
        }
        else if (allDefNames is ICollection<string> collection)
        {
            allowedMechDefs.EnsureCapacity(collection.Count);
        }

        foreach (string defName in allDefNames)
        {
            if (!string.IsNullOrEmpty(defName))
            {
                allowedMechDefs.Add(defName);
            }
        }
    }

    /// <summary>
    /// Clears all allowed mechanoid defNames and marks the settings as initialized.
    /// Executes in O(N) time and O(1) space.
    /// </summary>
    /// <param name="initialized">Set to <see langword="true"/>.</param>
    /// <param name="allowedMechDefs">The set to clear.</param>
    public static void DeselectAll(ref bool initialized, HashSet<string> allowedMechDefs)
    {
        initialized = true;
        allowedMechDefs.Clear();
    }

    /// <summary>
    /// Populates the allowed set with <paramref name="availableDefNames"/> only if not yet initialized.
    /// Executes in O(1) time when already initialized, or O(N) time on first initialization.
    /// </summary>
    /// <param name="initialized">Initialization state flag.</param>
    /// <param name="allowedMechDefs">The set of allowed mechanoid defNames.</param>
    /// <param name="availableDefNames">All available mechanoid defNames.</param>
    public static void EnsureInitialized(ref bool initialized, HashSet<string> allowedMechDefs, IEnumerable<string>? availableDefNames)
    {
        if (!initialized)
        {
            SelectAll(ref initialized, allowedMechDefs, availableDefNames);
        }
    }
}

/// <summary>
/// Standalone, RimWorld-independent representation of Mechanoid Blink settings implementing <see cref="ISettingsProvider"/>.
/// </summary>
public sealed class MechanoidBlinkSettingsState : ISettingsProvider
{
    public bool enableFriendly = true;
    public bool enableHostile = false;
    public HashSet<string> allowedMechDefs = new(StringComparer.OrdinalIgnoreCase);
    public bool initialized = false;

    bool ISettingsProvider.EnableFriendly => enableFriendly;
    bool ISettingsProvider.EnableHostile => enableHostile;

    /// <summary>
    /// Checks whether the specified mechanoid defName is allowed to blink.
    /// </summary>
    public bool IsMechTypeAllowed(string defName) =>
        MechanoidBlinkSettingsLogic.IsMechTypeAllowed(initialized, allowedMechDefs, defName);

    /// <summary>
    /// Sets whether a specific mechanoid defName is allowed to blink.
    /// </summary>
    public void SetMechTypeAllowed(string defName, bool allowed) =>
        MechanoidBlinkSettingsLogic.SetMechTypeAllowed(ref initialized, allowedMechDefs, defName, allowed);

    /// <summary>
    /// Selects all available mechanoid defs.
    /// </summary>
    public void SelectAll(IEnumerable<string>? allDefNames) =>
        MechanoidBlinkSettingsLogic.SelectAll(ref initialized, allowedMechDefs, allDefNames);

    /// <summary>
    /// Deselects all mechanoids.
    /// </summary>
    public void DeselectAll() =>
        MechanoidBlinkSettingsLogic.DeselectAll(ref initialized, allowedMechDefs);

    /// <summary>
    /// Ensures that all available mechanoids are selected if the settings were not yet initialized.
    /// </summary>
    public void EnsureInitialized(IEnumerable<string>? availableDefNames) =>
        MechanoidBlinkSettingsLogic.EnsureInitialized(ref initialized, allowedMechDefs, availableDefNames);
}
