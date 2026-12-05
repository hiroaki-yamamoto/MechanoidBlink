using System;
using System.Collections.Generic;
using RimWorld.Planet;
using Verse;

namespace MechanoidBlink.Core;

/// <summary>
/// Default implementation of <see cref="IMechanoidBlinkHediffManager"/> using RimWorld engine primitives.
/// Supports dependency injection for permission checking and registry lookups while defaulting to the
/// active mod singletons.
/// </summary>
public class RimWorldMechanoidBlinkHediffManager : IMechanoidBlinkHediffManager
{
    private const float DefaultHediffSeverity = 1.0f;

    private readonly Func<IMechanoidBlinkPermissionChecker?> permissionCheckerProvider;
    private readonly Func<IMechanoidRegistry> mechanoidRegistryProvider;
    private HediffDef? cachedHediffDef;

    /// <summary>
    /// Initializes a new instance of <see cref="RimWorldMechanoidBlinkHediffManager"/>.
    /// </summary>
    /// <param name="permissionCheckerProvider">
    /// Optional supplier returning the active <see cref="IMechanoidBlinkPermissionChecker"/>.
    /// Defaults to reading <see cref="MechanoidBlinkMod.PermissionChecker"/>.
    /// </param>
    /// <param name="mechanoidRegistryProvider">
    /// Optional supplier returning the active <see cref="IMechanoidRegistry"/>.
    /// Defaults to reading <see cref="MechanoidRegistry.Instance"/>.
    /// </param>
    public RimWorldMechanoidBlinkHediffManager(
        Func<IMechanoidBlinkPermissionChecker?>? permissionCheckerProvider = null,
        Func<IMechanoidRegistry>? mechanoidRegistryProvider = null)
    {
        this.permissionCheckerProvider = permissionCheckerProvider ?? (static () => MechanoidBlinkMod.PermissionChecker);
        this.mechanoidRegistryProvider = mechanoidRegistryProvider ?? (static () => MechanoidRegistry.Instance);
    }

    /// <summary>
    /// Resolves the <see cref="HediffDef"/> registered for Mechanoid Blink in O(1) time.
    /// </summary>
    public virtual HediffDef? GetHediffDef()
    {
        if (cachedHediffDef != null)
        {
            return cachedHediffDef;
        }

        cachedHediffDef = DefDatabase<HediffDef>.GetNamedSilentFail(MechanoidBlinkHediffManager.HediffDefName)
            ?? DefDatabase<HediffDef>.GetNamedSilentFail(MechanoidBlinkHediffManager.FallbackHediffDefName);

        return cachedHediffDef;
    }

    /// <summary>
    /// Resets the cached <see cref="HediffDef"/> reference.
    /// </summary>
    public virtual void ResetCache()
    {
        cachedHediffDef = null;
    }

    /// <summary>
    /// Determines whether the specified <paramref name="pawn"/> currently possesses the Mechanoid Blink Hediff.
    /// Executes in O(H) time and O(1) space where H is the count of hediffs on the pawn.
    /// </summary>
    /// <param name="pawn">The pawn to inspect.</param>
    /// <returns><see langword="true"/> if the pawn has the Hediff; otherwise <see langword="false"/>.</returns>
    public virtual bool HasHediff(Pawn? pawn)
    {
        if (pawn?.health?.hediffSet == null)
        {
            return false;
        }

        HediffDef? def = GetHediffDef();
        return def != null && pawn.health.hediffSet.GetFirstHediffOfDef(def) != null;
    }

    /// <summary>
    /// Applies the Mechanoid Blink Hediff to the specified <paramref name="pawn"/> if not already present.
    /// Executes in O(H) time and O(1) space.
    /// </summary>
    /// <param name="pawn">The pawn to receive the Hediff.</param>
    /// <returns><see langword="true"/> if the Hediff was newly applied; otherwise <see langword="false"/>.</returns>
    public virtual bool ApplyHediff(Pawn? pawn)
    {
        if (pawn?.health?.hediffSet == null || pawn.Destroyed || pawn.Dead)
        {
            return false;
        }

        HediffDef? def = GetHediffDef();
        if (def == null)
        {
            Log.Error("[MechanoidBlink] Cannot apply Mechanoid Blink Hediff: HediffDef not found.");
            return false;
        }

        if (pawn.health.hediffSet.GetFirstHediffOfDef(def) != null)
        {
            return false;
        }

        Hediff hediff = HediffMaker.MakeHediff(def, pawn, null);
        hediff.Severity = DefaultHediffSeverity;
        pawn.health.AddHediff(hediff);
        return true;
    }

    /// <summary>
    /// Removes the Mechanoid Blink Hediff from the specified <paramref name="pawn"/> if present in a single pass.
    /// Executes in O(H) time and O(1) space without redundant presence checks.
    /// </summary>
    /// <param name="pawn">The pawn from which to remove the Hediff.</param>
    /// <returns><see langword="true"/> if an existing Hediff was removed; otherwise <see langword="false"/>.</returns>
    public virtual bool RemoveHediff(Pawn? pawn)
    {
        if (pawn?.health?.hediffSet == null)
        {
            return false;
        }

        HediffDef? def = GetHediffDef();
        if (def == null)
        {
            return false;
        }

        Hediff? hediff = pawn.health.hediffSet.GetFirstHediffOfDef(def);
        if (hediff == null)
        {
            return false;
        }

        pawn.health.RemoveHediff(hediff);
        return true;
    }

    /// <summary>
    /// Evaluates whether the given <paramref name="pawn"/> should have the Mechanoid Blink Hediff,
    /// applying or removing it accordingly in O(H) time and O(1) space.
    /// </summary>
    /// <param name="pawn">The pawn to synchronize.</param>
    public virtual void UpdateMechanoid(Pawn? pawn)
    {
        if (pawn == null || pawn.def == null || pawn.health == null)
        {
            return;
        }

        IMechanoidRegistry registry = mechanoidRegistryProvider();
        bool isEligibleMechanoid = !pawn.Destroyed
            && !pawn.Dead
            && pawn.IsMechanoidPawn()
            && registry.IsMechanoidDef(pawn.def);

        if (!isEligibleMechanoid)
        {
            RemoveHediff(pawn);
            return;
        }

        IMechanoidBlinkPermissionChecker? checker = permissionCheckerProvider();
        if (checker != null && checker.IsBlinkAllowed(pawn))
        {
            ApplyHediff(pawn);
        }
        else
        {
            RemoveHediff(pawn);
        }
    }

    /// <summary>
    /// Batch-updates all mechanoids across all loaded maps and living world pawns in O(N) time and O(1) space.
    /// </summary>
    public virtual void UpdateAllMechanoids()
    {
        if (Current.Game == null)
        {
            return;
        }

        UpdateMapMechanoids(Current.Game.Maps);
        UpdateWorldMechanoids(Current.Game.World?.worldPawns);
    }

    private void UpdateMapMechanoids(List<Map>? maps)
    {
        if (maps == null)
        {
            return;
        }

        for (int i = 0; i < maps.Count; i++)
        {
            IReadOnlyList<Pawn>? pawns = maps[i]?.mapPawns?.AllPawnsSpawned;
            if (pawns == null)
            {
                continue;
            }

            for (int j = 0; j < pawns.Count; j++)
            {
                Pawn pawn = pawns[j];
                if (pawn.IsMechanoidPawn())
                {
                    UpdateMechanoid(pawn);
                }
            }
        }
    }

    private void UpdateWorldMechanoids(WorldPawns? worldPawns)
    {
        if (worldPawns == null)
        {
            return;
        }

        try
        {
            IEnumerable<Pawn>? allWorldPawns = worldPawns.AllPawnsAlive;
            if (allWorldPawns == null)
            {
                return;
            }

            foreach (Pawn pawn in allWorldPawns)
            {
                if (pawn.IsMechanoidPawn())
                {
                    UpdateMechanoid(pawn);
                }
            }
        }
        catch (Exception ex)
        {
            Log.Warning($"[MechanoidBlink] Error synchronizing world mechanoids: {ex.Message}");
        }
    }
}
