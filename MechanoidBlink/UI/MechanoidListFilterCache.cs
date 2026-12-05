using System;
using System.Collections.Generic;

namespace MechanoidBlink.UI;

/// <summary>
/// Pure C# cache for filtered mechanoid lists that eliminates per-frame allocations during
/// immediate-mode UI rendering while invalidating on source replacement, count changes, or query edits.
/// </summary>
/// <typeparam name="T">Item type stored in the cached list.</typeparam>
public sealed class MechanoidListFilterCache<T> where T : class
{
    private readonly Func<T, string?> getLabel;
    private readonly Func<T, string?> getDefName;
    private IReadOnlyList<T>? lastSource;
    private int lastSourceCount = -1;
    private string? lastFilter;
    private IReadOnlyList<T>? cachedResults;

    /// <summary>
    /// Initializes a new instance of <see cref="MechanoidListFilterCache{T}"/>.
    /// </summary>
    /// <param name="getLabel">Selector returning an item's display label.</param>
    /// <param name="getDefName">Selector returning an item's definition name.</param>
    /// <exception cref="ArgumentNullException">Thrown when either selector is <see langword="null"/>.</exception>
    public MechanoidListFilterCache(Func<T, string?> getLabel, Func<T, string?> getDefName)
    {
        ArgumentNullException.ThrowIfNull(getLabel);
        ArgumentNullException.ThrowIfNull(getDefName);

        this.getLabel = getLabel;
        this.getDefName = getDefName;
    }

    /// <summary>
    /// Returns the filtered view of <paramref name="source"/> for <paramref name="filter"/>.
    /// Executes in O(1) time and zero allocations on cache hits, or O(N) time when invalidated.
    /// </summary>
    /// <param name="source">Source collection of items.</param>
    /// <param name="filter">Current search query.</param>
    /// <returns>The cached or freshly computed filtered list.</returns>
    public IReadOnlyList<T> GetFiltered(IReadOnlyList<T>? source, string? filter)
    {
        int currentCount = source?.Count ?? -1;
        if (cachedResults != null
            && ReferenceEquals(source, lastSource)
            && currentCount == lastSourceCount
            && string.Equals(filter, lastFilter, StringComparison.Ordinal))
        {
            return cachedResults;
        }

        cachedResults = MechanoidSearchFilter.Filter(source, filter, getLabel, getDefName);
        lastSource = source;
        lastSourceCount = currentCount;
        lastFilter = filter;
        return cachedResults;
    }

    /// <summary>
    /// Clears all cached references and results so the next lookup recomputes from scratch.
    /// </summary>
    public void Reset()
    {
        lastSource = null;
        lastSourceCount = -1;
        lastFilter = null;
        cachedResults = null;
    }
}
