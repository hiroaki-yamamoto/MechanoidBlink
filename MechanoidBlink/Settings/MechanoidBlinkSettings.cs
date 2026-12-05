using System.Collections.Generic;
using MechanoidBlink.Core;
using Verse;

namespace MechanoidBlink.Settings;

/// <summary>
/// RimWorld <see cref="ModSettings"/> persistence adapter over <see cref="MechanoidBlinkSettingsState"/>.
/// Persists settings via RimWorld's Scribe system using stable XML keys.
/// </summary>
public class MechanoidBlinkSettings : ModSettings, ISettingsProvider
{
    private readonly MechanoidBlinkSettingsState state = new();

    /// <summary>
    /// Gets or sets a value indicating whether friendly mechanoids may use AutoBlink.
    /// </summary>
    public bool EnableFriendly
    {
        get => state.EnableFriendly;
        set => state.EnableFriendly = value;
    }

    /// <summary>
    /// Gets or sets a value indicating whether hostile mechanoids may use AutoBlink.
    /// </summary>
    public bool EnableHostile
    {
        get => state.EnableHostile;
        set => state.EnableHostile = value;
    }

    /// <summary>
    /// Gets a value indicating whether the allowed mechanoid type set has been initialized.
    /// </summary>
    public bool Initialized => state.Initialized;

    /// <summary>
    /// Gets a read-only view of the currently allowed mechanoid <c>defName</c>s.
    /// </summary>
    public IReadOnlySet<string> AllowedMechDefs => state.AllowedMechDefs;

    /// <summary>
    /// Checks whether the specified mechanoid <paramref name="defName"/> is allowed to blink.
    /// If settings have never been initialized, returns <see langword="true"/> by default.
    /// </summary>
    public bool IsMechTypeAllowed(string defName)
    {
        return state.IsMechTypeAllowed(defName);
    }

    /// <summary>
    /// Sets whether a specific mechanoid <paramref name="defName"/> is allowed to blink.
    /// </summary>
    public void SetMechTypeAllowed(string defName, bool allowed)
    {
        state.SetMechTypeAllowed(defName, allowed);
    }

    /// <summary>
    /// Selects all available mechanoid definitions.
    /// </summary>
    public void SelectAll(IEnumerable<string>? allDefNames)
    {
        state.SelectAll(allDefNames);
    }

    /// <summary>
    /// Deselects all mechanoids.
    /// </summary>
    public void DeselectAll()
    {
        state.DeselectAll();
    }

    /// <summary>
    /// Ensures that all available mechanoids are selected if the settings were not yet initialized.
    /// </summary>
    public void EnsureInitialized(IEnumerable<string>? availableDefNames)
    {
        state.EnsureInitialized(availableDefNames);
    }

    /// <inheritdoc />
    public override void ExposeData()
    {
        base.ExposeData();

        bool enableFriendly = state.EnableFriendly;
        bool enableHostile = state.EnableHostile;
        bool initialized = state.Initialized;

        Scribe_Values.Look(ref enableFriendly, "enableFriendly", true);
        Scribe_Values.Look(ref enableHostile, "enableHostile", false);
        Scribe_Values.Look(ref initialized, "initialized", false);

        List<string>? allowedList = Scribe.mode == LoadSaveMode.Saving
            ? state.CreateAllowedMechDefsSnapshot()
            : null;

        Scribe_Collections.Look(ref allowedList, "allowedMechDefs", LookMode.Value);

        if (Scribe.mode == LoadSaveMode.LoadingVars)
        {
            state.LoadState(enableFriendly, enableHostile, initialized, allowedList);
        }
    }
}
