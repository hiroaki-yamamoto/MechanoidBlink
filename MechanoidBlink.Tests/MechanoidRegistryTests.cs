#if HAS_RIMWORLD_RUNTIME
using System;
using System.Collections.Generic;
using MechanoidBlink.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Verse;

namespace MechanoidBlink.Tests;

[TestClass]
public class MechanoidRegistryTests
{
    [TestInitialize]
    public void InitDefOfs()
    {
        RimWorldTestHelpers.EnsureFleshTypesInitialized();
        MechanoidRegistry.ResetCache();
    }

    [TestMethod]
    public void Test_IsMechanoidDef_Null_ReturnsFalse()
    {
        Assert.IsFalse(MechanoidRegistry.IsMechanoidDef(null));
    }

    [TestMethod]
    public void Test_IsMechanoidDef_ValidMechanoidPawn_ReturnsTrue()
    {
        ThingDef def = RimWorldTestHelpers.CreateThingDef(
            defName: "Mech_Centipede_Test",
            category: ThingCategory.Pawn,
            isMechanoid: true,
            thingClass: typeof(Pawn));

        Assert.IsTrue(MechanoidRegistry.IsMechanoidDef(def), "Valid mechanoid pawn def should be recognized as mechanoid");
    }

    [TestMethod]
    public void Test_IsMechanoidDef_Corpse_ReturnsFalse()
    {
        ThingDef corpseDef = RimWorldTestHelpers.CreateThingDef(
            defName: "Corpse_Mech_Centipede_Test",
            category: ThingCategory.Item,
            isMechanoid: true,
            thingClass: typeof(Corpse));

        Assert.IsFalse(MechanoidRegistry.IsMechanoidDef(corpseDef), "Mechanoid corpse should be excluded from mechanoids list");
    }

    [TestMethod]
    public void Test_IsMechanoidDef_NonMechanoidPawn_ReturnsFalse()
    {
        ThingDef def = RimWorldTestHelpers.CreateThingDef(
            defName: "Human_Test",
            category: ThingCategory.Pawn,
            isMechanoid: false,
            thingClass: typeof(Pawn));

        Assert.IsFalse(MechanoidRegistry.IsMechanoidDef(def), "Non-mechanoid pawn should not be recognized as mechanoid");
    }

    [TestMethod]
    public void Test_IsMechanoidDef_BuildingOrItem_ReturnsFalse()
    {
        ThingDef buildingDef = new()
        {
            defName = "MechAssembler_Test",
            category = ThingCategory.Building
        };
        Assert.IsFalse(MechanoidRegistry.IsMechanoidDef(buildingDef), "Building should not be recognized as mechanoid");

        ThingDef itemDef = new()
        {
            defName = "Steel_Test",
            category = ThingCategory.Item
        };
        Assert.IsFalse(MechanoidRegistry.IsMechanoidDef(itemDef), "Item should not be recognized as mechanoid");
    }

    [TestMethod]
    public void Test_IsMechanoidDef_NullRaceProps_ReturnsFalse()
    {
        ThingDef def = new()
        {
            defName = "NoRace_Test",
            category = ThingCategory.Pawn,
            race = null
        };
        Assert.IsFalse(MechanoidRegistry.IsMechanoidDef(def));
    }

    [TestMethod]
    public void Test_AllMechanoidDefNames_ReturnsCachedListWithoutAllocations()
    {
        IReadOnlyList<string> names1 = MechanoidRegistry.AllMechanoidDefNames;
        IReadOnlyList<string> names2 = MechanoidRegistry.AllMechanoidDefNames;

        Assert.IsNotNull(names1);
        Assert.IsNotNull(names2);
        Assert.AreSame(names1, names2, "AllMechanoidDefNames should return the same cached instance on repeated calls");
    }

    [TestMethod]
    public void Test_IsMechanoidDefName_CaseInsensitiveLookup()
    {
        ThingDef def = RimWorldTestHelpers.CreateThingDef(
            defName: "Mech_Lancer_LookupTest",
            category: ThingCategory.Pawn,
            isMechanoid: true,
            thingClass: typeof(Pawn));

        MechanoidRegistryService service = new(() => new[] { def });

        Assert.IsTrue(service.IsMechanoidDefName("Mech_Lancer_LookupTest"));
        Assert.IsTrue(service.IsMechanoidDefName("mech_lancer_lookuptest"), "Lookup should be case-insensitive");
        Assert.IsFalse(service.IsMechanoidDefName("NonExistent_Def"));
        Assert.IsFalse(service.IsMechanoidDefName(null));
        Assert.IsFalse(service.IsMechanoidDefName(string.Empty));
    }

    [TestMethod]
    public void Test_IsMechanoidDef_DynamicallyCreatedDef_StillRecognizedAfterCacheLoaded()
    {
        ThingDef cachedMech = RimWorldTestHelpers.CreateThingDef(
            defName: "Mech_Cached",
            category: ThingCategory.Pawn,
            isMechanoid: true,
            thingClass: typeof(Pawn));

        MechanoidRegistryService service = new(() => new[] { cachedMech });
        // Force cache build before checking a dynamically created def not in defSource.
        Assert.AreEqual(1, service.AllMechanoids.Count);

        ThingDef dynamicMech = RimWorldTestHelpers.CreateThingDef(
            defName: "Mech_Dynamic",
            category: ThingCategory.Pawn,
            isMechanoid: true,
            thingClass: typeof(Pawn));

        Assert.IsTrue(service.IsMechanoidDef(dynamicMech), "Dynamically created mechanoid def should still be classified accurately after cache build");
    }

    [TestMethod]
    public void Test_CustomRegistryInstance_CanBeInjected()
    {
        IMechanoidRegistry original = MechanoidRegistry.Instance;
        try
        {
            FakeMechanoidRegistry mock = new();
            MechanoidRegistry.Instance = mock;

            Assert.AreSame(mock, MechanoidRegistry.Instance);
            Assert.IsTrue(MechanoidRegistry.IsMechanoidDefName("MockMech"));
            Assert.IsFalse(MechanoidRegistry.IsMechanoidDefName("OtherMech"));
        }
        finally
        {
            MechanoidRegistry.Instance = original;
        }
    }

    private sealed class FakeMechanoidRegistry : IMechanoidRegistry
    {
        public IReadOnlyList<ThingDef> AllMechanoids => Array.Empty<ThingDef>();
        public IReadOnlyList<string> AllMechanoidDefNames => new[] { "MockMech" };
        public bool IsMechanoidDef(ThingDef? def) => def?.defName == "MockMech";
        public bool IsMechanoidDefName(string? defName) => defName == "MockMech";
        public void ResetCache() { }
    }
}
#else
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MechanoidBlink.Tests;

[TestClass]
public class MechanoidRegistryTests
{
    private static void SkipBecauseRimWorldMissing() =>
        Assert.Inconclusive(TestSkipReasons.RimWorldRuntimeMissing);

    [TestMethod]
    public void Test_IsMechanoidDef_Null_ReturnsFalse() => SkipBecauseRimWorldMissing();

    [TestMethod]
    public void Test_IsMechanoidDef_ValidMechanoidPawn_ReturnsTrue() => SkipBecauseRimWorldMissing();

    [TestMethod]
    public void Test_IsMechanoidDef_Corpse_ReturnsFalse() => SkipBecauseRimWorldMissing();

    [TestMethod]
    public void Test_IsMechanoidDef_NonMechanoidPawn_ReturnsFalse() => SkipBecauseRimWorldMissing();

    [TestMethod]
    public void Test_IsMechanoidDef_BuildingOrItem_ReturnsFalse() => SkipBecauseRimWorldMissing();

    [TestMethod]
    public void Test_IsMechanoidDef_NullRaceProps_ReturnsFalse() => SkipBecauseRimWorldMissing();

    [TestMethod]
    public void Test_AllMechanoidDefNames_ReturnsCachedListWithoutAllocations() => SkipBecauseRimWorldMissing();

    [TestMethod]
    public void Test_IsMechanoidDefName_CaseInsensitiveLookup() => SkipBecauseRimWorldMissing();

    [TestMethod]
    public void Test_IsMechanoidDef_DynamicallyCreatedDef_StillRecognizedAfterCacheLoaded() => SkipBecauseRimWorldMissing();

    [TestMethod]
    public void Test_CustomRegistryInstance_CanBeInjected() => SkipBecauseRimWorldMissing();
}
#endif
