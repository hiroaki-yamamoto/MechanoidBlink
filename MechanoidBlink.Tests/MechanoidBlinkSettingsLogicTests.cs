using System.Collections.Generic;
using MechanoidBlink.Settings;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MechanoidBlink.Tests;

/// <summary>
/// Pure unit tests for <see cref="MechanoidBlinkSettingsState"/>
/// that execute without requiring RimWorld or AutoBlink runtime assemblies.
/// </summary>
[TestClass]
public class MechanoidBlinkSettingsLogicTests
{
    [TestMethod]
    public void Test_DefaultValues()
    {
        MechanoidBlinkSettingsState settings = new();
        Assert.IsTrue(settings.EnableFriendly, "Default EnableFriendly should be true");
        Assert.IsFalse(settings.EnableHostile, "Default EnableHostile should be false");
        Assert.IsFalse(settings.Initialized, "Default Initialized should be false");
        Assert.AreEqual(0, settings.AllowedMechDefs.Count, "Default AllowedMechDefs should be empty");
    }

    [TestMethod]
    public void Test_Uninitialized_AllowsAll()
    {
        MechanoidBlinkSettingsState settings = new();
        Assert.IsTrue(settings.IsMechTypeAllowed("Mech_Centipede"), "Uninitialized should allow Mech_Centipede");
        Assert.IsTrue(settings.IsMechTypeAllowed("Mech_Lancer"), "Uninitialized should allow Mech_Lancer");
        Assert.IsFalse(settings.IsMechTypeAllowed(""), "Empty defName should not be allowed");
        Assert.IsFalse(settings.IsMechTypeAllowed(null), "Null defName should not be allowed");
    }

    [TestMethod]
    public void Test_SelectAll()
    {
        MechanoidBlinkSettingsState settings = new();
        List<string> allDefs = new() { "Mech_Centipede", "Mech_Lancer", "Mech_Scyther" };
        settings.SelectAll(allDefs);

        Assert.IsTrue(settings.Initialized, "SelectAll should mark Initialized as true");
        Assert.IsTrue(settings.IsMechTypeAllowed("Mech_Centipede"));
        Assert.IsTrue(settings.IsMechTypeAllowed("Mech_Lancer"));
        Assert.IsTrue(settings.IsMechTypeAllowed("Mech_Scyther"));
        Assert.IsFalse(settings.IsMechTypeAllowed("Mech_Pikeman"));
    }

    [TestMethod]
    public void Test_DeselectAll()
    {
        MechanoidBlinkSettingsState settings = new();
        settings.SelectAll(new[] { "Mech_Centipede", "Mech_Lancer" });
        settings.DeselectAll();

        Assert.IsTrue(settings.Initialized, "DeselectAll should mark Initialized as true");
        Assert.IsFalse(settings.IsMechTypeAllowed("Mech_Centipede"));
        Assert.IsFalse(settings.IsMechTypeAllowed("Mech_Lancer"));
    }

    [TestMethod]
    public void Test_SetMechTypeAllowed()
    {
        MechanoidBlinkSettingsState settings = new();
        settings.SelectAll(new[] { "Mech_Centipede" });

        settings.SetMechTypeAllowed("Mech_Lancer", true);
        Assert.IsTrue(settings.IsMechTypeAllowed("Mech_Lancer"));

        settings.SetMechTypeAllowed("Mech_Centipede", false);
        Assert.IsFalse(settings.IsMechTypeAllowed("Mech_Centipede"));
    }

    [TestMethod]
    public void Test_EnsureInitialized()
    {
        MechanoidBlinkSettingsState settings = new();
        string[] availableDefs = new[] { "Mech_Centipede", "Mech_Lancer" };

        settings.EnsureInitialized(availableDefs);
        Assert.IsTrue(settings.Initialized);
        Assert.IsTrue(settings.IsMechTypeAllowed("Mech_Centipede"));

        settings.SetMechTypeAllowed("Mech_Centipede", false);
        settings.EnsureInitialized(availableDefs);
        Assert.IsFalse(settings.IsMechTypeAllowed("Mech_Centipede"), "Second EnsureInitialized should not reset user setting");
    }

    [TestMethod]
    public void Test_SelectAll_NullCollection_DoesNotThrow()
    {
        MechanoidBlinkSettingsState settings = new();
        settings.SelectAll(null);
        Assert.IsTrue(settings.Initialized);
        Assert.AreEqual(0, settings.AllowedMechDefs.Count);
    }

    [TestMethod]
    public void Test_SelectAll_FiltersOutNullOrEmpty()
    {
        MechanoidBlinkSettingsState settings = new();
        settings.SelectAll(new[] { "Mech_Centipede", "", null!, "Mech_Lancer" });
        Assert.IsTrue(settings.IsMechTypeAllowed("Mech_Centipede"));
        Assert.IsTrue(settings.IsMechTypeAllowed("Mech_Lancer"));
        Assert.AreEqual(2, settings.AllowedMechDefs.Count);
    }

    [TestMethod]
    public void Test_SetMechTypeAllowed_NullOrEmpty_Ignored()
    {
        MechanoidBlinkSettingsState settings = new();
        settings.SetMechTypeAllowed("", true);
        settings.SetMechTypeAllowed(null, true);
        Assert.AreEqual(0, settings.AllowedMechDefs.Count);
        Assert.IsFalse(settings.Initialized);
    }

    [TestMethod]
    public void Test_IsMechTypeAllowed_CaseInsensitive()
    {
        MechanoidBlinkSettingsState settings = new();
        settings.SelectAll(new[] { "Mech_Centipede" });
        Assert.IsTrue(settings.IsMechTypeAllowed("mech_centipede"));
        Assert.IsTrue(settings.IsMechTypeAllowed("MECH_CENTIPEDE"));
    }

    [TestMethod]
    public void Test_LoadState_ReplacesStaleEntriesAndFiltersInvalidValues()
    {
        MechanoidBlinkSettingsState settings = new();
        settings.SelectAll(new[] { "Mech_Stale" });

        settings.LoadState(
            enableFriendly: false,
            enableHostile: true,
            initialized: true,
            allowedDefs: new[] { "Mech_Lancer", "", null! });

        Assert.IsFalse(settings.EnableFriendly);
        Assert.IsTrue(settings.EnableHostile);
        Assert.IsTrue(settings.Initialized);
        Assert.AreEqual(1, settings.AllowedMechDefs.Count);
        Assert.IsTrue(settings.IsMechTypeAllowed("Mech_Lancer"));
        Assert.IsFalse(settings.IsMechTypeAllowed("Mech_Stale"));

        // Loading null allowedDefs clears previous values cleanly.
        settings.LoadState(enableFriendly: true, enableHostile: false, initialized: true, allowedDefs: null);
        Assert.AreEqual(0, settings.AllowedMechDefs.Count);
        Assert.IsFalse(settings.IsMechTypeAllowed("Mech_Lancer"));
    }

    [TestMethod]
    public void Test_CreateAllowedMechDefsSnapshot_ReturnsDetachedCopy()
    {
        MechanoidBlinkSettingsState settings = new();
        settings.SelectAll(new[] { "Mech_Centipede" });

        List<string> snapshot = settings.CreateAllowedMechDefsSnapshot();
        snapshot.Add("Mech_Mutated");

        Assert.AreEqual(1, settings.AllowedMechDefs.Count);
        Assert.IsFalse(settings.IsMechTypeAllowed("Mech_Mutated"));
    }
}
