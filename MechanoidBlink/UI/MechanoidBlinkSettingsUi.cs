using System;
using System.Collections.Generic;
using MechanoidBlink.Core;
using MechanoidBlink.Settings;
using UnityEngine;
using Verse;

namespace MechanoidBlink.UI;

/// <summary>
/// Handles rendering of the Mod Options UI following native RimWorld styling.
/// Uses cached search filtering, cached display labels, and scroll-viewport culling
/// to keep per-frame rendering at O(V) time and zero string allocations, where V is the visible row count.
/// </summary>
public static class MechanoidBlinkSettingsUi
{
    private const float SectionGap = 12f;
    private const float RowGap = 8f;
    private const float BottomPadding = 10f;
    private const float ActionRowHeight = 30f;
    private const float ActionButtonWidth = 130f;
    private const float ActionSpacing = 10f;
    private const float SearchLabelWidth = 60f;
    private const float SearchLabelVerticalOffset = 4f;
    private const float SearchLabelHeight = 24f;
    private const float SearchInputSpacing = 5f;
    private const float SearchInputHeight = 28f;
    private const float MinSearchAreaWidth = 120f;
    private const float MinScrollContainerHeight = 150f;
    private const float ScrollContainerPadding = 4f;
    private const float ScrollbarWidth = 16f;
    private const float RowHeight = 28f;

    private static readonly MechanoidListFilterCache<ThingDef> FilterCache = new(
        static def => def.label,
        static def => def.defName);

    private static readonly Dictionary<ThingDef, string> DisplayLabelCache = new();
    private static IReadOnlyList<ThingDef>? lastLabelCacheSource;
    private static Vector2 scrollPosition = Vector2.zero;
    private static string filterText = string.Empty;

    /// <summary>
    /// Filters a collection of mechanoid <see cref="ThingDef"/>s by label or defName without mutating the source.
    /// Returns the original list directly when <paramref name="filter"/> is empty, avoiding allocations.
    /// </summary>
    /// <param name="allMechs">All mechanoid definitions to filter.</param>
    /// <param name="filter">Case-insensitive search query.</param>
    /// <returns>Matching mechanoid definitions.</returns>
    public static IReadOnlyList<ThingDef> FilterMechanoids(IReadOnlyList<ThingDef> allMechs, string? filter)
    {
        return MechanoidSearchFilter.Filter(
            allMechs,
            filter,
            static def => def.label,
            static def => def.defName);
    }

    /// <summary>
    /// Resets cached UI filter results and display labels (used for unit testing or def reloads).
    /// </summary>
    public static void ResetFilterCache()
    {
        FilterCache.Reset();
        DisplayLabelCache.Clear();
        lastLabelCacheSource = null;
    }

    /// <summary>
    /// Renders the complete Mechanoid Blink settings window inside <paramref name="inRect"/>.
    /// </summary>
    /// <param name="inRect">Available drawing rectangle provided by RimWorld's mod settings window.</param>
    /// <param name="settings">Active mod settings instance.</param>
    public static void DoSettingsWindowContents(Rect inRect, MechanoidBlinkSettings settings)
    {
        if (settings == null)
        {
            return;
        }

        // Ensure default initialization with all available mechanoids if not yet initialized.
        settings.EnsureInitialized(MechanoidRegistry.AllMechanoidDefNames);

        Listing_Standard listing = new();
        listing.Begin(inRect);

        DrawFactionToggles(listing, settings);
        listing.Gap(SectionGap);

        listing.Label("MechanoidBlink_SelectMechanoids".Translate());
        DrawActionRow(listing, settings);
        listing.Gap(RowGap);

        float remainingHeight = inRect.height - listing.CurHeight - BottomPadding;
        Rect scrollContainerRect = listing.GetRect(Math.Max(MinScrollContainerHeight, remainingHeight));
        Widgets.DrawMenuSection(scrollContainerRect);

        DrawMechanoidList(scrollContainerRect.ContractedBy(ScrollContainerPadding), settings);

        listing.End();
    }

    private static void DrawFactionToggles(Listing_Standard listing, MechanoidBlinkSettings settings)
    {
        bool enableFriendly = settings.EnableFriendly;
        bool enableHostile = settings.EnableHostile;

        listing.CheckboxLabeled(
            "MechanoidBlink_EnableFriendly".Translate(),
            ref enableFriendly,
            "MechanoidBlink_EnableFriendly_Desc".Translate());

        listing.CheckboxLabeled(
            "MechanoidBlink_EnableHostile".Translate(),
            ref enableHostile,
            "MechanoidBlink_EnableHostile_Desc".Translate());

        if (enableFriendly != settings.EnableFriendly || enableHostile != settings.EnableHostile)
        {
            settings.EnableFriendly = enableFriendly;
            settings.EnableHostile = enableHostile;
            MechanoidBlinkHediffManager.UpdateAllMechanoids();
        }
    }

    private static void DrawActionRow(Listing_Standard listing, MechanoidBlinkSettings settings)
    {
        Rect actionRow = listing.GetRect(ActionRowHeight);

        Rect selectAllRect = new(actionRow.x, actionRow.y, ActionButtonWidth, ActionRowHeight);
        if (Widgets.ButtonText(selectAllRect, "MechanoidBlink_SelectAll".Translate()))
        {
            settings.SelectAll(MechanoidRegistry.AllMechanoidDefNames);
            MechanoidBlinkHediffManager.UpdateAllMechanoids();
        }

        Rect deselectAllRect = new(selectAllRect.xMax + ActionSpacing, actionRow.y, ActionButtonWidth, ActionRowHeight);
        if (Widgets.ButtonText(deselectAllRect, "MechanoidBlink_DeselectAll".Translate()))
        {
            settings.DeselectAll();
            MechanoidBlinkHediffManager.UpdateAllMechanoids();
        }

        float searchStartX = deselectAllRect.xMax + (ActionSpacing * 2f);
        float searchWidth = actionRow.xMax - searchStartX;
        if (searchWidth > MinSearchAreaWidth)
        {
            Rect searchLabelRect = new(searchStartX, actionRow.y + SearchLabelVerticalOffset, SearchLabelWidth, SearchLabelHeight);
            Widgets.Label(searchLabelRect, "MechanoidBlink_Search".Translate());

            float inputX = searchLabelRect.xMax + SearchInputSpacing;
            Rect searchInputRect = new(inputX, actionRow.y, actionRow.xMax - inputX, SearchInputHeight);
            filterText = Widgets.TextField(searchInputRect, filterText);
        }
    }

    private static void DrawMechanoidList(Rect outRect, MechanoidBlinkSettings settings)
    {
        // MechanoidRegistry.AllMechanoids strictly excludes corpses.
        IReadOnlyList<ThingDef> allMechs = MechanoidRegistry.AllMechanoids;
        IReadOnlyList<ThingDef> filteredMechs = FilterCache.GetFiltered(allMechs, filterText);
        EnsureDisplayLabelsCached(allMechs);

        float viewHeight = filteredMechs.Count * RowHeight;
        Rect viewRect = new(0f, 0f, outRect.width - ScrollbarWidth, viewHeight);

        Widgets.BeginScrollView(outRect, ref scrollPosition, viewRect);

        if (filteredMechs.Count > 0)
        {
            // Viewport culling: render only rows intersecting the visible scroll region (O(V) per frame).
            int firstVisible = Math.Max(0, (int)Math.Floor(scrollPosition.y / RowHeight));
            int lastVisible = Math.Min(
                filteredMechs.Count - 1,
                (int)Math.Ceiling((scrollPosition.y + outRect.height) / RowHeight));

            for (int i = firstVisible; i <= lastVisible; i++)
            {
                DrawMechanoidRow(filteredMechs[i], i, viewRect.width, settings);
            }
        }

        Widgets.EndScrollView();
    }

    private static void DrawMechanoidRow(ThingDef def, int index, float rowWidth, MechanoidBlinkSettings settings)
    {
        Rect rowRect = new(0f, index * RowHeight, rowWidth, RowHeight);

        if (index % 2 == 1)
        {
            Widgets.DrawLightHighlight(rowRect);
        }

        bool isChecked = settings.IsMechTypeAllowed(def.defName);
        bool newChecked = isChecked;

        string displayLabel = GetDisplayLabel(def);
        Widgets.CheckboxLabeled(rowRect, displayLabel, ref newChecked);

        if (newChecked != isChecked)
        {
            settings.SetMechTypeAllowed(def.defName, newChecked);
            MechanoidBlinkHediffManager.UpdateAllMechanoids();
        }

        if (!string.IsNullOrEmpty(def.description))
        {
            TooltipHandler.TipRegion(rowRect, def.description);
        }
    }

    private static void EnsureDisplayLabelsCached(IReadOnlyList<ThingDef> allMechs)
    {
        if (ReferenceEquals(allMechs, lastLabelCacheSource))
        {
            return;
        }

        DisplayLabelCache.Clear();
        for (int i = 0; i < allMechs.Count; i++)
        {
            ThingDef def = allMechs[i];
            DisplayLabelCache[def] = FormatDisplayLabel(def);
        }

        lastLabelCacheSource = allMechs;
    }

    private static string GetDisplayLabel(ThingDef def)
    {
        if (!DisplayLabelCache.TryGetValue(def, out string? displayLabel))
        {
            displayLabel = FormatDisplayLabel(def);
            DisplayLabelCache[def] = displayLabel;
        }

        return displayLabel;
    }

    private static string FormatDisplayLabel(ThingDef def)
    {
        string labelText = def.LabelCap.Resolve();
        if (string.IsNullOrEmpty(labelText))
        {
            labelText = def.defName;
        }

        string? sourceMod = def.modContentPack?.Name;
        return string.IsNullOrEmpty(sourceMod)
            ? labelText
            : $"{labelText} ({sourceMod})";
    }
}
