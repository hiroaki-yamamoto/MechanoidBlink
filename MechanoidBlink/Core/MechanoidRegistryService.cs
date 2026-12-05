using System;
using System.Collections.Generic;
using System.Threading;
using Verse;

namespace MechanoidBlink.Core;

/// <summary>
/// Thread-safe service implementation for discovering and caching mechanoid definitions.
/// Uses an immutable cache snapshot published via a <see langword="volatile"/> reference so
/// reads execute lock-free in O(1) time without torn reads or allocations.
/// </summary>
public class MechanoidRegistryService : IMechanoidRegistry
{
    private readonly Func<IEnumerable<ThingDef>> defSource;
    private readonly Lock cacheLock = new();
    private volatile RegistryCacheSnapshot? cache;

    /// <summary>
    /// Initializes a new instance of <see cref="MechanoidRegistryService"/>.
    /// </summary>
    /// <param name="defSource">
    /// Optional supplier of all loaded <see cref="ThingDef"/> instances.
    /// Defaults to <see cref="DefDatabase{T}.AllDefs"/> when <see langword="null"/>.
    /// </param>
    public MechanoidRegistryService(Func<IEnumerable<ThingDef>>? defSource = null)
    {
        this.defSource = defSource ?? (static () => DefDatabase<ThingDef>.AllDefs);
    }

    /// <summary>
    /// Gets all registered mechanoid ThingDefs, sorted by display label or defName.
    /// </summary>
    public IReadOnlyList<ThingDef> AllMechanoids => GetOrBuildCache().Mechanoids;

    /// <summary>
    /// Gets cached defNames of all registered mechanoids in O(1) time without allocations.
    /// </summary>
    public IReadOnlyList<string> AllMechanoidDefNames => GetOrBuildCache().DefNames;

    /// <summary>
    /// Determines whether the given <see cref="ThingDef"/> is a valid living mechanoid pawn.
    /// Executes in O(1) time via the cached set when populated, falling back to direct O(1)
    /// property evaluation for definitions not present in the cached snapshot.
    /// </summary>
    /// <param name="def">The definition to evaluate.</param>
    /// <returns><see langword="true"/> if <paramref name="def"/> is a valid living mechanoid pawn; otherwise <see langword="false"/>.</returns>
    public bool IsMechanoidDef(ThingDef? def)
    {
        if (def == null)
        {
            return false;
        }

        RegistryCacheSnapshot? snapshot = cache;
        if (snapshot != null && snapshot.DefSet.Contains(def))
        {
            return true;
        }

        return EvaluateIsMechanoidDef(def);
    }

    /// <summary>
    /// Determines whether the given <paramref name="defName"/> corresponds to a valid mechanoid pawn in O(1) time.
    /// </summary>
    /// <param name="defName">The definition name to query (case-insensitive).</param>
    /// <returns><see langword="true"/> if a registered mechanoid matches <paramref name="defName"/>; otherwise <see langword="false"/>.</returns>
    public bool IsMechanoidDefName(string? defName)
    {
        if (string.IsNullOrEmpty(defName))
        {
            return false;
        }

        return GetOrBuildCache().DefNameSet.Contains(defName);
    }

    /// <summary>
    /// Clears the cached snapshot, forcing a reload on the next query.
    /// </summary>
    public void ResetCache()
    {
        lock (cacheLock)
        {
            cache = null;
        }
    }

    /// <summary>
    /// Evaluates raw definition properties in O(1) time and O(1) space to check whether
    /// <paramref name="def"/> represents a living mechanoid pawn, excluding corpses and buildings.
    /// </summary>
    /// <param name="def">The definition to evaluate.</param>
    /// <returns><see langword="true"/> if <paramref name="def"/> represents a living mechanoid pawn; otherwise <see langword="false"/>.</returns>
    public static bool EvaluateIsMechanoidDef(ThingDef? def)
    {
        if (def == null)
        {
            return false;
        }

        bool hasRace = def.race != null;
        bool isMechanoid = hasRace && def.race!.IsMechanoid;
        bool isPawnCategory = def.category == ThingCategory.Pawn;

        // Short-circuit reflection check (IsAssignableFrom) unless the def is otherwise a candidate mechanoid pawn.
        bool isCorpse = def.IsCorpse
            || (isMechanoid
                && isPawnCategory
                && def.thingClass != null
                && typeof(Corpse).IsAssignableFrom(def.thingClass));

        return MechanoidDefClassifier.IsLivingMechanoidDef(
            hasRace: hasRace,
            isMechanoid: isMechanoid,
            isPawnCategory: isPawnCategory,
            isCorpse: isCorpse);
    }

    private RegistryCacheSnapshot GetOrBuildCache()
    {
        RegistryCacheSnapshot? snapshot = cache;
        if (snapshot != null)
        {
            return snapshot;
        }

        lock (cacheLock)
        {
            snapshot = cache;
            if (snapshot != null)
            {
                return snapshot;
            }

            snapshot = BuildCacheSnapshot(defSource());
            cache = snapshot;
            return snapshot;
        }
    }

    private static RegistryCacheSnapshot BuildCacheSnapshot(IEnumerable<ThingDef>? allDefs)
    {
        List<ThingDef> list = new();
        HashSet<ThingDef> defSet = new();
        HashSet<string> nameSet = new(StringComparer.OrdinalIgnoreCase);

        if (allDefs != null)
        {
            foreach (ThingDef def in allDefs)
            {
                if (!EvaluateIsMechanoidDef(def) || !defSet.Add(def))
                {
                    continue;
                }

                list.Add(def);
                if (!string.IsNullOrEmpty(def.defName))
                {
                    nameSet.Add(def.defName);
                }
            }
        }

        list.Sort(static (a, b) =>
        {
            string labelA = a.label ?? a.defName ?? string.Empty;
            string labelB = b.label ?? b.defName ?? string.Empty;
            return StringComparer.CurrentCultureIgnoreCase.Compare(labelA, labelB);
        });

        List<string> namesList = new(list.Count);
        for (int i = 0; i < list.Count; i++)
        {
            namesList.Add(list[i].defName);
        }

        return new RegistryCacheSnapshot(list, namesList, defSet, nameSet);
    }

    private sealed class RegistryCacheSnapshot
    {
        public RegistryCacheSnapshot(
            IReadOnlyList<ThingDef> mechanoids,
            IReadOnlyList<string> defNames,
            HashSet<ThingDef> defSet,
            HashSet<string> defNameSet)
        {
            Mechanoids = mechanoids;
            DefNames = defNames;
            DefSet = defSet;
            DefNameSet = defNameSet;
        }

        public IReadOnlyList<ThingDef> Mechanoids { get; }
        public IReadOnlyList<string> DefNames { get; }
        public HashSet<ThingDef> DefSet { get; }
        public HashSet<string> DefNameSet { get; }
    }
}
