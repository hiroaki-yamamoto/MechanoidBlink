using System;
using System.Collections.Generic;

namespace MechanoidBlink.UI;

/// <summary>
/// Pure C# search filter for mechanoid lists used by the settings UI.
/// Decoupled from Unity/RimWorld types so filtering logic can be tested without RimWorld runtime assemblies.
/// </summary>
public static class MechanoidSearchFilter
{
    /// <summary>
    /// Filters a collection of items by case-insensitive substring match against label or defName.
    /// Returns the original collection directly (zero allocations) when <paramref name="filter"/> is null or whitespace.
    /// Executes in O(1) time when <paramref name="filter"/> is empty, or O(N) time and O(M) space where M is the match count.
    /// </summary>
    /// <typeparam name="T">Item type to filter.</typeparam>
    /// <param name="items">Source items to filter.</param>
    /// <param name="filter">Search query string.</param>
    /// <param name="getLabel">Selector returning the item's display label.</param>
    /// <param name="getDefName">Selector returning the item's defName.</param>
    /// <returns>The filtered read-only list of matching items.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="getLabel"/> or <paramref name="getDefName"/> is <see langword="null"/>.</exception>
    public static IReadOnlyList<T> Filter<T>(
        IReadOnlyList<T>? items,
        string? filter,
        Func<T, string?> getLabel,
        Func<T, string?> getDefName) where T : class
    {
        if (getLabel == null)
        {
            throw new ArgumentNullException(nameof(getLabel));
        }

        if (getDefName == null)
        {
            throw new ArgumentNullException(nameof(getDefName));
        }

        if (items == null || items.Count == 0)
        {
            return Array.Empty<T>();
        }

        if (string.IsNullOrWhiteSpace(filter))
        {
            return items;
        }

        var results = new List<T>();
        for (int i = 0; i < items.Count; i++)
        {
            T? item = items[i];
            if (item == null)
            {
                continue;
            }

            string? label = getLabel(item);
            string? defName = getDefName(item);
            if ((label != null && label.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0) ||
                (defName != null && defName.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0))
            {
                results.Add(item);
            }
        }

        return results;
    }
}
