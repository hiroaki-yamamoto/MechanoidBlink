using System;
using Verse;

namespace MechanoidBlink.Core;

/// <summary>
/// Manages the application, removal, and synchronization of the Mechanoid Blink Hediff
/// on mechanoid pawns according to mod settings and game events.
/// Static facade delegating to an injectable <see cref="IMechanoidBlinkHediffManager"/> instance.
/// </summary>
public static class MechanoidBlinkHediffManager
{
    /// <summary>
    /// The primary defName of the Mechanoid Blink Hediff.
    /// </summary>
    public const string HediffDefName = "MechanoidBlink_Hediff";

    /// <summary>
    /// Fallback defName for the Mechanoid Blink Hediff.
    /// </summary>
    public const string FallbackHediffDefName = "MechanoidBlink";

    private static IMechanoidBlinkHediffManager instance = new RimWorldMechanoidBlinkHediffManager();

    /// <summary>
    /// Gets or sets the active manager implementation.
    /// Allows mocking and dependency injection during unit testing.
    /// </summary>
    /// <exception cref="ArgumentNullException">Thrown when assigning <see langword="null"/>.</exception>
    public static IMechanoidBlinkHediffManager Instance
    {
        get => instance;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            instance = value;
        }
    }

    /// <summary>
    /// Resolves the <see cref="HediffDef"/> registered for Mechanoid Blink in O(1) time.
    /// </summary>
    public static HediffDef? GetHediffDef() => Instance.GetHediffDef();

    /// <summary>
    /// Resets the cached <see cref="HediffDef"/> reference.
    /// </summary>
    public static void ResetCache() => Instance.ResetCache();

    /// <summary>
    /// Determines whether the specified <paramref name="pawn"/> currently possesses the Mechanoid Blink Hediff.
    /// </summary>
    public static bool HasHediff(Pawn? pawn) => Instance.HasHediff(pawn);

    /// <summary>
    /// Applies the Mechanoid Blink Hediff to the specified <paramref name="pawn"/> if not already present.
    /// </summary>
    public static bool ApplyHediff(Pawn? pawn) => Instance.ApplyHediff(pawn);

    /// <summary>
    /// Removes the Mechanoid Blink Hediff from the specified <paramref name="pawn"/> if present in a single pass.
    /// </summary>
    public static bool RemoveHediff(Pawn? pawn) => Instance.RemoveHediff(pawn);

    /// <summary>
    /// Evaluates whether the given <paramref name="pawn"/> should have the Mechanoid Blink Hediff,
    /// applying or removing it accordingly.
    /// </summary>
    public static void UpdateMechanoid(Pawn? pawn) => Instance.UpdateMechanoid(pawn);

    /// <summary>
    /// Batch-updates all mechanoids across all loaded maps and living world pawns.
    /// </summary>
    public static void UpdateAllMechanoids() => Instance.UpdateAllMechanoids();
}
