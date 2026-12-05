using MechanoidBlink.Core;
using MechanoidBlink.Settings;
using MechanoidBlink.UI;
using UnityEngine;
using Verse;

namespace MechanoidBlink;

/// <summary>
/// RimWorld Mod entry point for Mechanoid Blink.
/// </summary>
public class MechanoidBlinkMod : Mod
{
    /// <summary>
    /// Gets the active mod instance once RimWorld initializes mods.
    /// </summary>
    public static MechanoidBlinkMod? Instance { get; private set; }

    /// <summary>
    /// Gets the loaded mod settings instance once initialized.
    /// </summary>
    public static MechanoidBlinkSettings? Settings { get; private set; }

    /// <summary>
    /// Gets or sets the active permission checker used by Hediff synchronization.
    /// </summary>
    public static IMechanoidBlinkPermissionChecker? PermissionChecker { get; set; }

    public MechanoidBlinkMod(ModContentPack content) : base(content)
    {
        Instance = this;
        Settings = GetSettings<MechanoidBlinkSettings>();
        PermissionChecker = new MechanoidBlinkPermissionChecker(Settings, RimWorldFactionHostilityChecker.Instance);
    }

    /// <inheritdoc />
    public override string SettingsCategory()
    {
        return "MechanoidBlink_ModName".Translate();
    }

    /// <inheritdoc />
    public override void DoSettingsWindowContents(Rect inRect)
    {
        base.DoSettingsWindowContents(inRect);
        if (Settings != null)
        {
            MechanoidBlinkSettingsUi.DoSettingsWindowContents(inRect, Settings);
        }
    }

    /// <summary>
    /// Persists mod settings and batch-updates all active mechanoids so newly enabled
    /// or disabled mechanoids immediately receive or lose the Mechanoid Blink Hediff.
    /// </summary>
    public override void WriteSettings()
    {
        base.WriteSettings();
        MechanoidBlinkHediffManager.UpdateAllMechanoids();
    }
}
