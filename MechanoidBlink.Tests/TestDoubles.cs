using System;
using System.Collections.Generic;
using MechanoidBlink.Core;
#if HAS_RIMWORLD_RUNTIME
using System.Reflection;
using System.Runtime.CompilerServices;
using RimWorld;
using Verse;
#endif

namespace MechanoidBlink.Tests;

/// <summary>
/// Shared in-memory <see cref="ISettingsProvider"/> test double used across pure and runtime unit tests.
/// </summary>
internal sealed class FakeSettingsProvider : ISettingsProvider
{
    public bool EnableFriendly { get; set; } = true;
    public bool EnableHostile { get; set; }
    public HashSet<string> AllowedDefs { get; } = new(StringComparer.OrdinalIgnoreCase);

    public bool IsMechTypeAllowed(string defName)
    {
        return AllowedDefs.Contains(defName);
    }
}

#if HAS_RIMWORLD_RUNTIME
/// <summary>
/// Shared factory helpers for RimWorld runtime unit tests, eliminating duplicated reflection setup.
/// </summary>
internal static class RimWorldTestHelpers
{
    private static readonly FieldInfo? FleshTypeField =
        typeof(RaceProperties).GetField("fleshType", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);

    private static readonly FieldInfo? HealthStateField =
        typeof(Pawn_HealthTracker).GetField("healthState", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);

    public static Pawn_HealthTracker CreateAliveHealthTrackerWithoutHediffSet()
    {
        Pawn_HealthTracker health = (Pawn_HealthTracker)RuntimeHelpers.GetUninitializedObject(typeof(Pawn_HealthTracker));
        HealthStateField?.SetValue(health, PawnHealthState.Mobile);
        return health;
    }

    public static void EnsureFleshTypesInitialized()
    {
        if (FleshTypeDefOf.Mechanoid == null)
        {
            FleshTypeDefOf.Mechanoid = new FleshTypeDef { defName = "Mechanoid" };
        }

        if (FleshTypeDefOf.Normal == null)
        {
            FleshTypeDefOf.Normal = new FleshTypeDef { defName = "Normal" };
        }
    }

    public static ThingDef CreateThingDef(string defName, ThingCategory category, bool isMechanoid, Type thingClass)
    {
        RaceProperties raceProps = new();
        FleshTypeField?.SetValue(raceProps, isMechanoid ? FleshTypeDefOf.Mechanoid : FleshTypeDefOf.Normal);

        return new ThingDef
        {
            defName = defName,
            category = category,
            race = raceProps,
            thingClass = thingClass
        };
    }

    public static Pawn CreatePawn(string defName, bool isMechanoid, bool isCorpse = false)
    {
        ThingDef def = CreateThingDef(
            defName: defName,
            category: isCorpse ? ThingCategory.Item : ThingCategory.Pawn,
            isMechanoid: isMechanoid,
            thingClass: isCorpse ? typeof(Corpse) : typeof(Pawn));

        return new Pawn { def = def };
    }
}
#endif
