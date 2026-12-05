using System;
using System.Collections.Generic;
using MechanoidBlink.Core;

namespace MechanoidBlink.Settings;

/// <summary>
/// Standalone, RimWorld-independent state container for Mechanoid Blink settings.
/// Encapsulates all settings invariants and lookup operations so core behavior is directly
/// unit-testable without RimWorld runtime assemblies.
/// </summary>
public sealed class MechanoidBlinkSettingsState : ISettingsProvider
{
    private readonly HashSet<string> allowedMechDefs = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Gets or sets a value indicating whether friendly mechanoids may use AutoBlink.
    /// Defaults to <see langword="true"/>.
    /// </summary>
    public bool EnableFriendly { get; set; } = true;

    /// <summary>
    /// Gets or sets a value indicating whether hostile mechanoids may use AutoBlink.
    /// Defaults to <see langword="false"/>.
    /// </summary>
    public bool EnableHostile { get; set; }

    /// <summary>
    /// Gets a value indicating whether the allowed mechanoid type set has been initialized.
    /// </summary>
    public bool Initialized { get; private set; }

    /// <summary>
    /// Gets a read-only view of the currently allowed mechanoid <c>defName</c>s.
    /// </summary>
    public IReadOnlySet<string> AllowedMechDefs => allowedMechDefs;

    /// <summary>
    /// Determines whether the specified mechanoid <paramref name="defName"/> is allowed to blink.
    /// Executes in O(1) time and O(1) space.
    /// </summary>
    /// <param name="defName">The mechanoid <c>defName</c> to query.</param>
    /// <returns><see langword="true"/> if allowed; otherwise <see langword="false"/>.</returns>
    public bool IsMechTypeAllowed(string? defName)
    {
        if (string.IsNullOrEmpty(defName))
        {
            return false;
        }

        if (!Initialized)
        {
            return true;
        }

        return allowedMechDefs.Contains(defName);
    }

    /// <summary>
    /// Updates whether a specific mechanoid <paramref name="defName"/> is allowed to blink.
    /// Executes in O(1) amortized time and O(1) space.
    /// </summary>
    /// <param name="defName">The mechanoid <c>defName</c> to update.</param>
    /// <param name="allowed"><see langword="true"/> to allow blinking; <see langword="false"/> to disallow.</param>
    public void SetMechTypeAllowed(string? defName, bool allowed)
    {
        if (string.IsNullOrEmpty(defName))
        {
            return;
        }

        Initialized = true;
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
    /// Replaces the allowed set with all non-empty <c>defName</c>s from <paramref name="allDefNames"/>
    /// and marks the settings as initialized.
    /// Executes in O(N) time and O(N) space where N is the count of <paramref name="allDefNames"/>.
    /// </summary>
    /// <param name="allDefNames">All available mechanoid <c>defName</c>s.</param>
    public void SelectAll(IEnumerable<string>? allDefNames)
    {
        Initialized = true;
        ReplaceAllowedMechDefs(allDefNames);
    }

    /// <summary>
    /// Clears all allowed mechanoid <c>defName</c>s and marks the settings as initialized.
    /// Executes in O(N) time and O(1) space.
    /// </summary>
    public void DeselectAll()
    {
        Initialized = true;
        allowedMechDefs.Clear();
    }

    /// <summary>
    /// Populates the allowed set with <paramref name="availableDefNames"/> only if not yet initialized.
    /// Executes in O(1) time when already initialized, or O(N) time on first initialization.
    /// </summary>
    /// <param name="availableDefNames">All available mechanoid <c>defName</c>s.</param>
    public void EnsureInitialized(IEnumerable<string>? availableDefNames)
    {
        if (!Initialized)
        {
            SelectAll(availableDefNames);
        }
    }

    /// <summary>
    /// Restores persisted values loaded from storage, clearing any stale entries and ignoring
    /// null or empty <c>defName</c> entries.
    /// </summary>
    /// <param name="enableFriendly">Persisted friendly mechanoid setting.</param>
    /// <param name="enableHostile">Persisted hostile mechanoid setting.</param>
    /// <param name="initialized">Persisted initialization flag.</param>
    /// <param name="allowedDefs">Persisted allowed mechanoid <c>defName</c>s, if any.</param>
    public void LoadState(
        bool enableFriendly,
        bool enableHostile,
        bool initialized,
        IEnumerable<string>? allowedDefs)
    {
        EnableFriendly = enableFriendly;
        EnableHostile = enableHostile;
        Initialized = initialized;
        ReplaceAllowedMechDefs(allowedDefs);
    }

    /// <summary>
    /// Creates a mutable list copy of the allowed mechanoid <c>defName</c>s for RimWorld Scribe serialization.
    /// </summary>
    /// <returns>A list containing all currently allowed mechanoid <c>defName</c>s.</returns>
    public List<string> CreateAllowedMechDefsSnapshot()
    {
        return new List<string>(allowedMechDefs);
    }

    private void ReplaceAllowedMechDefs(IEnumerable<string>? defNames)
    {
        allowedMechDefs.Clear();
        if (defNames == null)
        {
            return;
        }

        if (defNames is IReadOnlyCollection<string> readOnlyCollection)
        {
            allowedMechDefs.EnsureCapacity(readOnlyCollection.Count);
        }
        else if (defNames is ICollection<string> collection)
        {
            allowedMechDefs.EnsureCapacity(collection.Count);
        }

        foreach (string defName in defNames)
        {
            if (!string.IsNullOrEmpty(defName))
            {
                allowedMechDefs.Add(defName);
            }
        }
    }
}
