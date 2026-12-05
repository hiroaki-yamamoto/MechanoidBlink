using System;
using System.Collections.Generic;
using MechanoidBlink.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MechanoidBlink.Tests;

/// <summary>
/// Pure unit tests for <see cref="MechanoidBlinkPermissionPolicy"/> that execute
/// without requiring RimWorld or AutoBlink runtime assemblies.
/// </summary>
[TestClass]
public class MechanoidBlinkPermissionPolicyTests
{
    private sealed class FakeSettingsProvider : ISettingsProvider
    {
        public bool EnableFriendly { get; set; } = true;
        public bool EnableHostile { get; set; } = false;
        public HashSet<string> AllowedDefs { get; } = new(StringComparer.OrdinalIgnoreCase);

        public bool IsMechTypeAllowed(string defName) => AllowedDefs.Contains(defName);
    }

    [TestMethod]
    public void Test_NullSettings_ThrowsArgumentNullException()
    {
        Assert.ThrowsExactly<ArgumentNullException>(() =>
            MechanoidBlinkPermissionPolicy.Evaluate(
                hasDef: true,
                isDestroyedOrDead: false,
                hasRaceProps: true,
                isMechanoid: true,
                isValidMechanoidDef: true,
                defName: "Mech_Centipede",
                isHostileToPlayer: false,
                settings: null!));
    }

    [TestMethod]
    public void Test_NullDef_ReturnsFalse()
    {
        var settings = new FakeSettingsProvider { EnableFriendly = true };
        Assert.IsFalse(MechanoidBlinkPermissionPolicy.Evaluate(
            hasDef: false,
            isDestroyedOrDead: false,
            hasRaceProps: true,
            isMechanoid: true,
            isValidMechanoidDef: true,
            defName: null,
            isHostileToPlayer: false,
            settings: settings));
    }

    [TestMethod]
    public void Test_DestroyedOrDead_ReturnsFalse()
    {
        var settings = new FakeSettingsProvider { EnableFriendly = true };
        settings.AllowedDefs.Add("Mech_Centipede");

        Assert.IsFalse(MechanoidBlinkPermissionPolicy.Evaluate(
            hasDef: true,
            isDestroyedOrDead: true,
            hasRaceProps: true,
            isMechanoid: true,
            isValidMechanoidDef: true,
            defName: "Mech_Centipede",
            isHostileToPlayer: false,
            settings: settings));
    }

    [TestMethod]
    public void Test_NonMechanoidOrNullRaceProps_NotRestricted()
    {
        var settings = new FakeSettingsProvider { EnableFriendly = false, EnableHostile = false };

        Assert.IsTrue(MechanoidBlinkPermissionPolicy.Evaluate(
            hasDef: true,
            isDestroyedOrDead: false,
            hasRaceProps: true,
            isMechanoid: false,
            isValidMechanoidDef: false,
            defName: "Human",
            isHostileToPlayer: false,
            settings: settings));

        Assert.IsTrue(MechanoidBlinkPermissionPolicy.Evaluate(
            hasDef: true,
            isDestroyedOrDead: false,
            hasRaceProps: false,
            isMechanoid: false,
            isValidMechanoidDef: false,
            defName: "UnknownEntity",
            isHostileToPlayer: false,
            settings: settings));
    }

    [TestMethod]
    public void Test_InvalidMechanoidDef_CorpseExcluded()
    {
        var settings = new FakeSettingsProvider { EnableFriendly = true };
        settings.AllowedDefs.Add("Corpse_Mech_Centipede");

        Assert.IsFalse(MechanoidBlinkPermissionPolicy.Evaluate(
            hasDef: true,
            isDestroyedOrDead: false,
            hasRaceProps: true,
            isMechanoid: true,
            isValidMechanoidDef: false,
            defName: "Corpse_Mech_Centipede",
            isHostileToPlayer: false,
            settings: settings));
    }

    [TestMethod]
    public void Test_FriendlyAndHostileSettingsRespected()
    {
        var settings = new FakeSettingsProvider { EnableFriendly = true, EnableHostile = false };
        settings.AllowedDefs.Add("Mech_Centipede");

        Assert.IsTrue(MechanoidBlinkPermissionPolicy.Evaluate(
            hasDef: true, isDestroyedOrDead: false, hasRaceProps: true, isMechanoid: true,
            isValidMechanoidDef: true, defName: "Mech_Centipede", isHostileToPlayer: false, settings: settings));

        Assert.IsFalse(MechanoidBlinkPermissionPolicy.Evaluate(
            hasDef: true, isDestroyedOrDead: false, hasRaceProps: true, isMechanoid: true,
            isValidMechanoidDef: true, defName: "Mech_Centipede", isHostileToPlayer: true, settings: settings));

        settings.EnableFriendly = false;
        settings.EnableHostile = true;

        Assert.IsFalse(MechanoidBlinkPermissionPolicy.Evaluate(
            hasDef: true, isDestroyedOrDead: false, hasRaceProps: true, isMechanoid: true,
            isValidMechanoidDef: true, defName: "Mech_Centipede", isHostileToPlayer: false, settings: settings));

        Assert.IsTrue(MechanoidBlinkPermissionPolicy.Evaluate(
            hasDef: true, isDestroyedOrDead: false, hasRaceProps: true, isMechanoid: true,
            isValidMechanoidDef: true, defName: "Mech_Centipede", isHostileToPlayer: true, settings: settings));
    }

    [TestMethod]
    public void Test_DisallowedType_ShortCircuitsHostilityCheck()
    {
        var settings = new FakeSettingsProvider { EnableFriendly = true, EnableHostile = true };
        bool hostilityEvaluated = false;

        bool result = MechanoidBlinkPermissionPolicy.Evaluate(
            hasDef: true,
            isDestroyedOrDead: false,
            hasRaceProps: true,
            isMechanoid: true,
            isValidMechanoidDef: true,
            defName: "Mech_NotAllowed",
            settings: settings,
            state: 0,
            isHostileToPlayer: _ =>
            {
                hostilityEvaluated = true;
                return false;
            });

        Assert.IsFalse(result);
        Assert.IsFalse(hostilityEvaluated, "Hostility check should not run when mechanoid type is disallowed");
    }
}
