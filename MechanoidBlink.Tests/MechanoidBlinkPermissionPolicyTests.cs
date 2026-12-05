using System;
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
    private static MechanoidPermissionContext CreateContext(
        bool hasDef = true,
        bool isDestroyedOrDead = false,
        bool hasRaceProps = true,
        bool isMechanoid = true,
        bool isValidMechanoidDef = true,
        string? defName = "Mech_Centipede")
    {
        return new MechanoidPermissionContext(
            HasDef: hasDef,
            IsDestroyedOrDead: isDestroyedOrDead,
            HasRaceProps: hasRaceProps,
            IsMechanoid: isMechanoid,
            IsValidMechanoidDef: isValidMechanoidDef,
            DefName: defName);
    }

    [TestMethod]
    public void Test_NullSettings_ThrowsArgumentNullException()
    {
        MechanoidPermissionContext context = CreateContext();
        Assert.ThrowsExactly<ArgumentNullException>(() =>
            MechanoidBlinkPermissionPolicy.Evaluate(in context, isHostileToPlayer: false, settings: null!));
    }

    [TestMethod]
    public void Test_NullHostilityDelegate_ThrowsArgumentNullException()
    {
        FakeSettingsProvider settings = new();
        MechanoidPermissionContext context = CreateContext();
        Assert.ThrowsExactly<ArgumentNullException>(() =>
            MechanoidBlinkPermissionPolicy.Evaluate(in context, settings, state: 0, isHostileToPlayer: null!));
    }

    [TestMethod]
    public void Test_NullDef_ReturnsFalse()
    {
        FakeSettingsProvider settings = new() { EnableFriendly = true };
        MechanoidPermissionContext context = CreateContext(hasDef: false, defName: null);
        Assert.IsFalse(MechanoidBlinkPermissionPolicy.Evaluate(in context, isHostileToPlayer: false, settings: settings));
    }

    [TestMethod]
    public void Test_DestroyedOrDead_ReturnsFalse()
    {
        FakeSettingsProvider settings = new() { EnableFriendly = true };
        settings.AllowedDefs.Add("Mech_Centipede");
        MechanoidPermissionContext context = CreateContext(isDestroyedOrDead: true);

        Assert.IsFalse(MechanoidBlinkPermissionPolicy.Evaluate(in context, isHostileToPlayer: false, settings: settings));
    }

    [TestMethod]
    public void Test_NonMechanoidOrNullRaceProps_NotRestricted()
    {
        FakeSettingsProvider settings = new() { EnableFriendly = false, EnableHostile = false };

        MechanoidPermissionContext humanContext = CreateContext(
            isMechanoid: false,
            isValidMechanoidDef: false,
            defName: "Human");
        Assert.IsTrue(MechanoidBlinkPermissionPolicy.Evaluate(in humanContext, isHostileToPlayer: false, settings: settings));

        MechanoidPermissionContext unknownContext = CreateContext(
            hasRaceProps: false,
            isMechanoid: false,
            isValidMechanoidDef: false,
            defName: "UnknownEntity");
        Assert.IsTrue(MechanoidBlinkPermissionPolicy.Evaluate(in unknownContext, isHostileToPlayer: false, settings: settings));
    }

    [TestMethod]
    public void Test_InvalidMechanoidDef_CorpseExcluded()
    {
        FakeSettingsProvider settings = new() { EnableFriendly = true };
        settings.AllowedDefs.Add("Corpse_Mech_Centipede");
        MechanoidPermissionContext context = CreateContext(
            isValidMechanoidDef: false,
            defName: "Corpse_Mech_Centipede");

        Assert.IsFalse(MechanoidBlinkPermissionPolicy.Evaluate(in context, isHostileToPlayer: false, settings: settings));
    }

    [TestMethod]
    public void Test_FriendlyAndHostileSettingsRespected()
    {
        FakeSettingsProvider settings = new() { EnableFriendly = true, EnableHostile = false };
        settings.AllowedDefs.Add("Mech_Centipede");
        MechanoidPermissionContext context = CreateContext();

        Assert.IsTrue(MechanoidBlinkPermissionPolicy.Evaluate(in context, isHostileToPlayer: false, settings: settings));
        Assert.IsFalse(MechanoidBlinkPermissionPolicy.Evaluate(in context, isHostileToPlayer: true, settings: settings));

        settings.EnableFriendly = false;
        settings.EnableHostile = true;

        Assert.IsFalse(MechanoidBlinkPermissionPolicy.Evaluate(in context, isHostileToPlayer: false, settings: settings));
        Assert.IsTrue(MechanoidBlinkPermissionPolicy.Evaluate(in context, isHostileToPlayer: true, settings: settings));
    }

    [TestMethod]
    public void Test_DisallowedType_ShortCircuitsHostilityCheck()
    {
        FakeSettingsProvider settings = new() { EnableFriendly = true, EnableHostile = true };
        bool hostilityEvaluated = false;
        MechanoidPermissionContext context = CreateContext(defName: "Mech_NotAllowed");

        bool result = MechanoidBlinkPermissionPolicy.Evaluate(
            in context,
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
