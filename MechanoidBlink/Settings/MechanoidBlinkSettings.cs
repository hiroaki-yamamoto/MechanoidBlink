using System;
using System.Collections.Generic;
using MechanoidBlink.Core;
using Verse;

namespace MechanoidBlink.Settings;

/// <summary>
/// Mod settings for Mechanoid Blink, persisted via RimWorld's Scribe system.
/// Implements ISettingsProvider to support unit testing and decoupled permission checks.
/// </summary>
public class MechanoidBlinkSettings : ModSettings, ISettingsProvider
{
    public bool enableFriendly = true;
    public bool enableHostile = false;
    public HashSet<string> allowedMechDefs = new(StringComparer.OrdinalIgnoreCase);
    public bool initialized = false;

    // ISettingsProvider implementation
    bool ISettingsProvider.EnableFriendly => enableFriendly;
    bool ISettingsProvider.EnableHostile => enableHostile;

    /// <summary>
    /// Checks whether the specified mechanoid defName is allowed to blink.
    /// If settings have never been initialized, returns true by default.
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
    public void EnsureInitialized(IEnumerable<string> availableDefNames) =>
        MechanoidBlinkSettingsLogic.EnsureInitialized(ref initialized, allowedMechDefs, availableDefNames);

    public override void ExposeData()
    {
        base.ExposeData();
        Scribe_Values.Look(ref enableFriendly, "enableFriendly", true);
        Scribe_Values.Look(ref enableHostile, "enableHostile", false);
        Scribe_Values.Look(ref initialized, "initialized", false);

        List<string>? list = null;
        if (Scribe.mode == LoadSaveMode.Saving)
        {
            list = new List<string>(allowedMechDefs);
        }

        Scribe_Collections.Look(ref list, "allowedMechDefs", LookMode.Value);

        if (Scribe.mode == LoadSaveMode.LoadingVars && list != null)
        {
            allowedMechDefs = new HashSet<string>(list, StringComparer.OrdinalIgnoreCase);
        }
    }
}

