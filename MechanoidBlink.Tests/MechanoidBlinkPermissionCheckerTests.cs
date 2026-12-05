#if HAS_RIMWORLD_RUNTIME
using System;
using System.Collections.Generic;
using System.Reflection;
using MechanoidBlink.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Verse;

namespace MechanoidBlink.Tests;

[TestClass]
public class MechanoidBlinkPermissionCheckerTests
{
    private sealed class FakeHostilityChecker : IFactionHostilityChecker
    {
        public bool Hostile { get; set; }
        public bool IsHostileToPlayer(Pawn pawn) => Hostile;
    }

    private sealed class FixedRegistry : IMechanoidRegistry
    {
        private readonly bool result;

        public FixedRegistry(bool result)
        {
            this.result = result;
        }

        public IReadOnlyList<ThingDef> AllMechanoids => Array.Empty<ThingDef>();
        public IReadOnlyList<string> AllMechanoidDefNames => Array.Empty<string>();
        public bool IsMechanoidDef(ThingDef? def) => result;
        public bool IsMechanoidDefName(string? defName) => result;
        public void ResetCache() { }
    }

    [TestInitialize]
    public void InitDefOfs()
    {
        RimWorldTestHelpers.EnsureFleshTypesInitialized();
    }

    [TestMethod]
    public void Test_NullPawn_ReturnsFalse()
    {
        FakeSettingsProvider settings = new();
        MechanoidBlinkPermissionChecker checker = new(settings);
        Assert.IsFalse(checker.IsBlinkAllowed(null!), "Null pawn should return false");
    }

    [TestMethod]
    public void Test_Friendly_Allowed()
    {
        FakeSettingsProvider settings = new() { EnableFriendly = true };
        settings.AllowedDefs.Add("Mech_Centipede");
        FakeHostilityChecker hostility = new() { Hostile = false };

        MechanoidBlinkPermissionChecker checker = new(settings, hostility);
        Pawn pawn = RimWorldTestHelpers.CreatePawn("Mech_Centipede", isMechanoid: true);

        Assert.IsTrue(checker.IsBlinkAllowed(pawn), "Friendly mech should be allowed when EnableFriendly is true and type is allowed");
    }

    [TestMethod]
    public void Test_Friendly_Disallowed_WhenSettingFalse()
    {
        FakeSettingsProvider settings = new() { EnableFriendly = false };
        settings.AllowedDefs.Add("Mech_Centipede");
        FakeHostilityChecker hostility = new() { Hostile = false };

        MechanoidBlinkPermissionChecker checker = new(settings, hostility);
        Pawn pawn = RimWorldTestHelpers.CreatePawn("Mech_Centipede", isMechanoid: true);

        Assert.IsFalse(checker.IsBlinkAllowed(pawn), "Friendly mech should be disallowed when EnableFriendly is false");
    }

    [TestMethod]
    public void Test_Hostile_Allowed_WhenSettingTrue()
    {
        FakeSettingsProvider settings = new() { EnableHostile = true };
        settings.AllowedDefs.Add("Mech_Centipede");
        FakeHostilityChecker hostility = new() { Hostile = true };

        MechanoidBlinkPermissionChecker checker = new(settings, hostility);
        Pawn pawn = RimWorldTestHelpers.CreatePawn("Mech_Centipede", isMechanoid: true);

        Assert.IsTrue(checker.IsBlinkAllowed(pawn), "Hostile mech should be allowed when EnableHostile is true and type is allowed");
    }

    [TestMethod]
    public void Test_Hostile_Disallowed_WhenSettingFalse()
    {
        FakeSettingsProvider settings = new() { EnableHostile = false };
        settings.AllowedDefs.Add("Mech_Centipede");
        FakeHostilityChecker hostility = new() { Hostile = true };

        MechanoidBlinkPermissionChecker checker = new(settings, hostility);
        Pawn pawn = RimWorldTestHelpers.CreatePawn("Mech_Centipede", isMechanoid: true);

        Assert.IsFalse(checker.IsBlinkAllowed(pawn), "Hostile mech should be disallowed when EnableHostile is false");
    }

    [TestMethod]
    public void Test_TypeDisallowed_BlocksFriendlyAndHostile()
    {
        FakeSettingsProvider settings = new()
        {
            EnableFriendly = true,
            EnableHostile = true
        };
        FakeHostilityChecker hostility = new();

        MechanoidBlinkPermissionChecker checker = new(settings, hostility);
        Pawn pawn = RimWorldTestHelpers.CreatePawn("Mech_Centipede", isMechanoid: true);

        hostility.Hostile = false;
        Assert.IsFalse(checker.IsBlinkAllowed(pawn), "Friendly mech should be blocked if its type is not allowed");

        hostility.Hostile = true;
        Assert.IsFalse(checker.IsBlinkAllowed(pawn), "Hostile mech should be blocked if its type is not allowed");
    }

    [TestMethod]
    public void Test_NonMechanoid_NotRestricted()
    {
        FakeSettingsProvider settings = new()
        {
            EnableFriendly = false,
            EnableHostile = false
        };
        FakeHostilityChecker hostility = new();

        MechanoidBlinkPermissionChecker checker = new(settings, hostility);
        Pawn humanPawn = RimWorldTestHelpers.CreatePawn("Human", isMechanoid: false);

        Assert.IsTrue(checker.IsBlinkAllowed(humanPawn), "Non-mechanoid pawn should not be restricted by MechanoidBlink");
    }

    [TestMethod]
    public void Test_CorpseDefMechanoid_Disallowed()
    {
        FakeSettingsProvider settings = new() { EnableFriendly = true };
        settings.AllowedDefs.Add("Corpse_Mech_Centipede");

        MechanoidBlinkPermissionChecker checker = new(settings);
        Pawn pawn = RimWorldTestHelpers.CreatePawn("Corpse_Mech_Centipede", isMechanoid: true, isCorpse: true);

        Assert.IsFalse(checker.IsBlinkAllowed(pawn), "Corpse mechanoid should not be allowed to blink");
    }

    [TestMethod]
    public void Test_Constructor_NullSettings_ThrowsArgumentNullException()
    {
        Assert.ThrowsExactly<ArgumentNullException>(() =>
        {
            _ = new MechanoidBlinkPermissionChecker(null!);
        });
    }

    [TestMethod]
    public void Test_DestroyedPawn_ReturnsFalse()
    {
        FakeSettingsProvider settings = new() { EnableFriendly = true };
        settings.AllowedDefs.Add("Mech_Centipede");
        MechanoidBlinkPermissionChecker checker = new(settings);
        Pawn pawn = RimWorldTestHelpers.CreatePawn("Mech_Centipede", isMechanoid: true);

        typeof(Thing).GetField("mapIndexOrState", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public)
            ?.SetValue(pawn, (sbyte)-2);

        Assert.IsTrue(pawn.Destroyed);
        Assert.IsFalse(checker.IsBlinkAllowed(pawn), "Destroyed pawn should not be allowed to blink");
    }

    [TestMethod]
    public void Test_PawnWithNullDef_ReturnsFalse()
    {
        FakeSettingsProvider settings = new() { EnableFriendly = true };
        MechanoidBlinkPermissionChecker checker = new(settings);
        Pawn pawn = new() { def = null };

        Assert.IsFalse(checker.IsBlinkAllowed(pawn), "Pawn with null def should return false");
    }

    [TestMethod]
    public void Test_PawnWithNullRaceProps_NotRestricted()
    {
        FakeSettingsProvider settings = new() { EnableFriendly = false };
        MechanoidBlinkPermissionChecker checker = new(settings);
        Pawn pawn = new()
        {
            def = new ThingDef
            {
                defName = "UnknownEntity",
                race = null,
                category = ThingCategory.Pawn
            }
        };

        Assert.IsTrue(checker.IsBlinkAllowed(pawn), "Pawn with null RaceProps should not be restricted");
    }

    [TestMethod]
    public void Test_InjectedRegistry_OverridesStaticRegistry()
    {
        FakeSettingsProvider settings = new() { EnableFriendly = true };
        settings.AllowedDefs.Add("Mech_Centipede");
        FakeHostilityChecker hostility = new() { Hostile = false };
        Pawn pawn = RimWorldTestHelpers.CreatePawn("Mech_Centipede", isMechanoid: true);

        MechanoidBlinkPermissionChecker rejectingChecker = new(settings, hostility, new FixedRegistry(result: false));
        Assert.IsFalse(rejectingChecker.IsBlinkAllowed(pawn), "Injected registry rejecting def should block blinking");
    }
}
#else
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MechanoidBlink.Tests;

[TestClass]
public class MechanoidBlinkPermissionCheckerTests
{
    private static void SkipBecauseRimWorldMissing() =>
        Assert.Inconclusive(TestSkipReasons.RimWorldRuntimeMissing);

    [TestMethod]
    public void Test_NullPawn_ReturnsFalse() => SkipBecauseRimWorldMissing();

    [TestMethod]
    public void Test_Friendly_Allowed() => SkipBecauseRimWorldMissing();

    [TestMethod]
    public void Test_Friendly_Disallowed_WhenSettingFalse() => SkipBecauseRimWorldMissing();

    [TestMethod]
    public void Test_Hostile_Allowed_WhenSettingTrue() => SkipBecauseRimWorldMissing();

    [TestMethod]
    public void Test_Hostile_Disallowed_WhenSettingFalse() => SkipBecauseRimWorldMissing();

    [TestMethod]
    public void Test_TypeDisallowed_BlocksFriendlyAndHostile() => SkipBecauseRimWorldMissing();

    [TestMethod]
    public void Test_NonMechanoid_NotRestricted() => SkipBecauseRimWorldMissing();

    [TestMethod]
    public void Test_CorpseDefMechanoid_Disallowed() => SkipBecauseRimWorldMissing();

    [TestMethod]
    public void Test_Constructor_NullSettings_ThrowsArgumentNullException() => SkipBecauseRimWorldMissing();

    [TestMethod]
    public void Test_DestroyedPawn_ReturnsFalse() => SkipBecauseRimWorldMissing();

    [TestMethod]
    public void Test_PawnWithNullDef_ReturnsFalse() => SkipBecauseRimWorldMissing();

    [TestMethod]
    public void Test_PawnWithNullRaceProps_NotRestricted() => SkipBecauseRimWorldMissing();

    [TestMethod]
    public void Test_InjectedRegistry_OverridesStaticRegistry() => SkipBecauseRimWorldMissing();
}
#endif
