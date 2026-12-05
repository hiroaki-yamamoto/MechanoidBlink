using System.Collections.Generic;
using MechanoidBlink.Settings;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MechanoidBlink.Tests;

/// <summary>
/// Pure unit tests for <see cref="MechanoidBlinkSettingsState"/> and <see cref="MechanoidBlinkSettingsLogic"/>
/// that execute without requiring RimWorld or AutoBlink runtime assemblies.
/// </summary>
[TestClass]
public class MechanoidBlinkSettingsLogicTests
{
    [TestMethod]
    public void Test_DefaultValues()
    {
        var settings = new MechanoidBlinkSettingsState();
        Assert.IsTrue(settings.enableFriendly, "Default enableFriendly should be true");
        Assert.IsFalse(settings.enableHostile, "Default enableHostile should be false");
        Assert.IsFalse(settings.initialized, "Default initialized should be false");
        Assert.AreEqual(0, settings.allowedMechDefs.Count, "Default allowedMechDefs should be empty");
    }

    [TestMethod]
    public void Test_Uninitialized_AllowsAll()
    {
        var settings = new MechanoidBlinkSettingsState();
        Assert.IsTrue(settings.IsMechTypeAllowed("Mech_Centipede"), "Uninitialized should allow Mech_Centipede");
        Assert.IsTrue(settings.IsMechTypeAllowed("Mech_Lancer"), "Uninitialized should allow Mech_Lancer");
        Assert.IsFalse(settings.IsMechTypeAllowed(""), "Empty defName should not be allowed");
        Assert.IsFalse(settings.IsMechTypeAllowed(null!), "Null defName should not be allowed");
    }

    [TestMethod]
    public void Test_SelectAll()
    {
        var settings = new MechanoidBlinkSettingsState();
        var allDefs = new List<string> { "Mech_Centipede", "Mech_Lancer", "Mech_Scyther" };
        settings.SelectAll(allDefs);

        Assert.IsTrue(settings.initialized, "SelectAll should mark initialized as true");
        Assert.IsTrue(settings.IsMechTypeAllowed("Mech_Centipede"));
        Assert.IsTrue(settings.IsMechTypeAllowed("Mech_Lancer"));
        Assert.IsTrue(settings.IsMechTypeAllowed("Mech_Scyther"));
        Assert.IsFalse(settings.IsMechTypeAllowed("Mech_Pikeman"));
    }

    [TestMethod]
    public void Test_DeselectAll()
    {
        var settings = new MechanoidBlinkSettingsState();
        settings.SelectAll(new[] { "Mech_Centipede", "Mech_Lancer" });
        settings.DeselectAll();

        Assert.IsTrue(settings.initialized, "DeselectAll should mark initialized as true");
        Assert.IsFalse(settings.IsMechTypeAllowed("Mech_Centipede"));
        Assert.IsFalse(settings.IsMechTypeAllowed("Mech_Lancer"));
    }

    [TestMethod]
    public void Test_SetMechTypeAllowed()
    {
        var settings = new MechanoidBlinkSettingsState();
        settings.SelectAll(new[] { "Mech_Centipede" });

        settings.SetMechTypeAllowed("Mech_Lancer", true);
        Assert.IsTrue(settings.IsMechTypeAllowed("Mech_Lancer"));

        settings.SetMechTypeAllowed("Mech_Centipede", false);
        Assert.IsFalse(settings.IsMechTypeAllowed("Mech_Centipede"));
    }

    [TestMethod]
    public void Test_EnsureInitialized()
    {
        var settings = new MechanoidBlinkSettingsState();
        var availableDefs = new[] { "Mech_Centipede", "Mech_Lancer" };

        settings.EnsureInitialized(availableDefs);
        Assert.IsTrue(settings.initialized);
        Assert.IsTrue(settings.IsMechTypeAllowed("Mech_Centipede"));

        settings.SetMechTypeAllowed("Mech_Centipede", false);
        settings.EnsureInitialized(availableDefs);
        Assert.IsFalse(settings.IsMechTypeAllowed("Mech_Centipede"), "Second EnsureInitialized should not reset user setting");
    }

    [TestMethod]
    public void Test_SelectAll_NullCollection_DoesNotThrow()
    {
        var settings = new MechanoidBlinkSettingsState();
        settings.SelectAll(null);
        Assert.IsTrue(settings.initialized);
        Assert.AreEqual(0, settings.allowedMechDefs.Count);
    }

    [TestMethod]
    public void Test_SelectAll_FiltersOutNullOrEmpty()
    {
        var settings = new MechanoidBlinkSettingsState();
        settings.SelectAll(new[] { "Mech_Centipede", "", null!, "Mech_Lancer" });
        Assert.IsTrue(settings.IsMechTypeAllowed("Mech_Centipede"));
        Assert.IsTrue(settings.IsMechTypeAllowed("Mech_Lancer"));
        Assert.AreEqual(2, settings.allowedMechDefs.Count);
    }

    [TestMethod]
    public void Test_SetMechTypeAllowed_NullOrEmpty_Ignored()
    {
        var settings = new MechanoidBlinkSettingsState();
        settings.SetMechTypeAllowed("", true);
        settings.SetMechTypeAllowed(null!, true);
        Assert.AreEqual(0, settings.allowedMechDefs.Count);
        Assert.IsFalse(settings.initialized);
    }

    [TestMethod]
    public void Test_IsMechTypeAllowed_CaseInsensitive()
    {
        var settings = new MechanoidBlinkSettingsState();
        settings.SelectAll(new[] { "Mech_Centipede" });
        Assert.IsTrue(settings.IsMechTypeAllowed("mech_centipede"));
        Assert.IsTrue(settings.IsMechTypeAllowed("MECH_CENTIPEDE"));
    }
}
