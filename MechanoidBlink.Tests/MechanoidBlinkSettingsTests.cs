#if HAS_RIMWORLD_RUNTIME
using System.Collections.Generic;
using MechanoidBlink.Settings;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MechanoidBlink.Tests;

[TestClass]
public class MechanoidBlinkSettingsTests
{
    [TestMethod]
    public void Test_DefaultValues()
    {
        MechanoidBlinkSettings settings = new();
        Assert.IsTrue(settings.EnableFriendly, "Default EnableFriendly should be true");
        Assert.IsFalse(settings.EnableHostile, "Default EnableHostile should be false");
        Assert.IsFalse(settings.Initialized, "Default Initialized should be false");
        Assert.AreEqual(0, settings.AllowedMechDefs.Count, "Default AllowedMechDefs should be empty");
    }

    [TestMethod]
    public void Test_Uninitialized_AllowsAll()
    {
        MechanoidBlinkSettings settings = new();
        Assert.IsTrue(settings.IsMechTypeAllowed("Mech_Centipede"), "Uninitialized should allow Mech_Centipede");
        Assert.IsTrue(settings.IsMechTypeAllowed("Mech_Lancer"), "Uninitialized should allow Mech_Lancer");
        Assert.IsFalse(settings.IsMechTypeAllowed(""), "Empty defName should not be allowed");
        Assert.IsFalse(settings.IsMechTypeAllowed(null!), "Null defName should not be allowed");
    }

    [TestMethod]
    public void Test_SelectAll()
    {
        MechanoidBlinkSettings settings = new();
        List<string> allDefs = new() { "Mech_Centipede", "Mech_Lancer", "Mech_Scyther" };
        settings.SelectAll(allDefs);

        Assert.IsTrue(settings.Initialized, "SelectAll should mark Initialized as true");
        Assert.IsTrue(settings.IsMechTypeAllowed("Mech_Centipede"), "Centipede should be allowed");
        Assert.IsTrue(settings.IsMechTypeAllowed("Mech_Lancer"), "Lancer should be allowed");
        Assert.IsTrue(settings.IsMechTypeAllowed("Mech_Scyther"), "Scyther should be allowed");
        Assert.IsFalse(settings.IsMechTypeAllowed("Mech_Pikeman"), "Pikeman was not in list, should not be allowed");
    }

    [TestMethod]
    public void Test_DeselectAll()
    {
        MechanoidBlinkSettings settings = new();
        List<string> allDefs = new() { "Mech_Centipede", "Mech_Lancer" };
        settings.SelectAll(allDefs);
        settings.DeselectAll();

        Assert.IsTrue(settings.Initialized, "DeselectAll should mark Initialized as true");
        Assert.IsFalse(settings.IsMechTypeAllowed("Mech_Centipede"), "Centipede should not be allowed after DeselectAll");
        Assert.IsFalse(settings.IsMechTypeAllowed("Mech_Lancer"), "Lancer should not be allowed after DeselectAll");
    }

    [TestMethod]
    public void Test_SetMechTypeAllowed()
    {
        MechanoidBlinkSettings settings = new();
        settings.SelectAll(new[] { "Mech_Centipede" });

        settings.SetMechTypeAllowed("Mech_Lancer", true);
        Assert.IsTrue(settings.IsMechTypeAllowed("Mech_Lancer"), "Lancer should now be allowed");

        settings.SetMechTypeAllowed("Mech_Centipede", false);
        Assert.IsFalse(settings.IsMechTypeAllowed("Mech_Centipede"), "Centipede should now be disallowed");
    }

    [TestMethod]
    public void Test_EnsureInitialized()
    {
        MechanoidBlinkSettings settings = new();
        string[] availableDefs = new[] { "Mech_Centipede", "Mech_Lancer" };

        settings.EnsureInitialized(availableDefs);
        Assert.IsTrue(settings.Initialized, "EnsureInitialized should mark Initialized as true");
        Assert.IsTrue(settings.IsMechTypeAllowed("Mech_Centipede"), "Centipede should be allowed");

        settings.SetMechTypeAllowed("Mech_Centipede", false);
        settings.EnsureInitialized(availableDefs);
        Assert.IsFalse(settings.IsMechTypeAllowed("Mech_Centipede"), "Second EnsureInitialized should not reset user setting");
    }

    [TestMethod]
    public void Test_SelectAll_NullCollection_DoesNotThrow()
    {
        MechanoidBlinkSettings settings = new();
        settings.SelectAll(null);
        Assert.IsTrue(settings.Initialized);
        Assert.AreEqual(0, settings.AllowedMechDefs.Count);
    }

    [TestMethod]
    public void Test_SelectAll_FiltersOutNullOrEmpty()
    {
        MechanoidBlinkSettings settings = new();
        settings.SelectAll(new[] { "Mech_Centipede", "", null!, "Mech_Lancer" });
        Assert.IsTrue(settings.IsMechTypeAllowed("Mech_Centipede"));
        Assert.IsTrue(settings.IsMechTypeAllowed("Mech_Lancer"));
        Assert.AreEqual(2, settings.AllowedMechDefs.Count);
    }

    [TestMethod]
    public void Test_SetMechTypeAllowed_NullOrEmpty_Ignored()
    {
        MechanoidBlinkSettings settings = new();
        settings.SetMechTypeAllowed("", true);
        settings.SetMechTypeAllowed(null!, true);
        Assert.AreEqual(0, settings.AllowedMechDefs.Count);
    }

    [TestMethod]
    public void Test_IsMechTypeAllowed_CaseInsensitive()
    {
        MechanoidBlinkSettings settings = new();
        settings.SelectAll(new[] { "Mech_Centipede" });
        Assert.IsTrue(settings.IsMechTypeAllowed("mech_centipede"), "Lookup should be case-insensitive");
        Assert.IsTrue(settings.IsMechTypeAllowed("MECH_CENTIPEDE"), "Lookup should be case-insensitive");
    }
}
#else
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MechanoidBlink.Tests;

[TestClass]
public class MechanoidBlinkSettingsTests
{
    private static void SkipBecauseRimWorldMissing() =>
        Assert.Inconclusive(TestSkipReasons.RimWorldRuntimeMissing);

    [TestMethod]
    public void Test_DefaultValues() => SkipBecauseRimWorldMissing();

    [TestMethod]
    public void Test_Uninitialized_AllowsAll() => SkipBecauseRimWorldMissing();

    [TestMethod]
    public void Test_SelectAll() => SkipBecauseRimWorldMissing();

    [TestMethod]
    public void Test_DeselectAll() => SkipBecauseRimWorldMissing();

    [TestMethod]
    public void Test_SetMechTypeAllowed() => SkipBecauseRimWorldMissing();

    [TestMethod]
    public void Test_EnsureInitialized() => SkipBecauseRimWorldMissing();

    [TestMethod]
    public void Test_SelectAll_NullCollection_DoesNotThrow() => SkipBecauseRimWorldMissing();

    [TestMethod]
    public void Test_SelectAll_FiltersOutNullOrEmpty() => SkipBecauseRimWorldMissing();

    [TestMethod]
    public void Test_SetMechTypeAllowed_NullOrEmpty_Ignored() => SkipBecauseRimWorldMissing();

    [TestMethod]
    public void Test_IsMechTypeAllowed_CaseInsensitive() => SkipBecauseRimWorldMissing();
}
#endif
