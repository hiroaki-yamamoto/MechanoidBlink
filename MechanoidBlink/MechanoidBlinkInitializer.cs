using System;
using HarmonyLib;
using MechanoidBlink.Core;
using Verse;

namespace MechanoidBlink;

/// <summary>
/// Startup initializer executed after all Defs and mods are loaded.
/// Applies Harmony patches and synchronizes mechanoid blink Hediffs.
/// </summary>
/// <remarks>
/// Initialization stages are isolated so a failure in one stage logs an error without blocking
/// the remaining stages, and repeated calls to <see cref="Initialize"/> are idempotent.
/// </remarks>
[StaticConstructorOnStartup]
public static class MechanoidBlinkInitializer
{
    /// <summary>
    /// Unique Harmony identifier used for all patches registered by Mechanoid Blink.
    /// </summary>
    public const string HarmonyId = "mechanoidblink.patch";

    static MechanoidBlinkInitializer()
    {
        Initialize();
    }

    /// <summary>
    /// Applies Harmony patches, initializes settings defaults, and synchronizes the Mechanoid Blink
    /// Hediff across any already-spawned mechanoids.
    /// </summary>
    public static void Initialize()
    {
        ApplyHarmonyPatches();
        InitializeSettings();
        SyncActiveMechanoids();
    }

    /// <summary>
    /// Applies Harmony patches if not already applied.
    /// </summary>
    public static void ApplyHarmonyPatches()
    {
        RunStage("applying Harmony patches", static () =>
        {
            if (Harmony.HasAnyPatches(HarmonyId))
            {
                return;
            }

            Harmony harmony = new(HarmonyId);
            harmony.PatchAll(typeof(MechanoidBlinkInitializer).Assembly);
            Log.Message("[MechanoidBlink] Harmony patches applied successfully.");
        });
    }

    /// <summary>
    /// Initializes mod settings with all available mechanoids if not previously initialized.
    /// </summary>
    public static void InitializeSettings()
    {
        RunStage("initializing mechanoid settings", static () =>
        {
            MechanoidBlinkMod.Settings?.EnsureInitialized(MechanoidRegistry.AllMechanoidDefNames);
        });
    }

    /// <summary>
    /// Synchronizes the Mechanoid Blink Hediff across all active mechanoids.
    /// </summary>
    public static void SyncActiveMechanoids()
    {
        RunStage("synchronizing active mechanoids", static () =>
        {
            MechanoidBlinkHediffManager.UpdateAllMechanoids();
        });
    }

    private static void RunStage(string stageDescription, Action action)
    {
        try
        {
            action();
        }
        catch (Exception ex)
        {
            Log.Error($"[MechanoidBlink] Exception while {stageDescription}: {ex}");
        }
    }
}
