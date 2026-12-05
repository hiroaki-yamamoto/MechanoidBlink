#if HAS_RIMWORLD_RUNTIME
using System;
using System.Collections.Generic;
using MechanoidBlink.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Verse;

namespace MechanoidBlink.Tests;

[TestClass]
public class MechanoidBlinkHediffManagerTests
{
    private sealed class MockHediffManager : IMechanoidBlinkHediffManager
    {
        public bool HasHediffResult { get; set; }
        public bool ApplyHediffCalled { get; private set; }
        public bool RemoveHediffCalled { get; private set; }
        public Pawn? LastUpdatedPawn { get; private set; }
        public bool UpdateAllCalled { get; private set; }

        public HediffDef? GetHediffDef() => null;
        public void ResetCache() { }
        public bool HasHediff(Pawn? pawn) => HasHediffResult;

        public bool ApplyHediff(Pawn? pawn)
        {
            ApplyHediffCalled = true;
            return true;
        }

        public bool RemoveHediff(Pawn? pawn)
        {
            RemoveHediffCalled = true;
            return true;
        }

        public void UpdateMechanoid(Pawn? pawn)
        {
            LastUpdatedPawn = pawn;
        }

        public void UpdateAllMechanoids()
        {
            UpdateAllCalled = true;
        }
    }

    private sealed class SpyRimWorldHediffManager : RimWorldMechanoidBlinkHediffManager
    {
        public bool ApplyInvoked { get; private set; }
        public bool RemoveInvoked { get; private set; }

        public SpyRimWorldHediffManager(
            Func<IMechanoidBlinkPermissionChecker?> permissionCheckerProvider,
            Func<IMechanoidRegistry> mechanoidRegistryProvider)
            : base(permissionCheckerProvider, mechanoidRegistryProvider)
        {
        }

        public override bool ApplyHediff(Pawn? pawn)
        {
            ApplyInvoked = true;
            return true;
        }

        public override bool RemoveHediff(Pawn? pawn)
        {
            RemoveInvoked = true;
            return true;
        }
    }

    private sealed class StubPermissionChecker : IMechanoidBlinkPermissionChecker
    {
        private readonly bool allowed;

        public StubPermissionChecker(bool allowed)
        {
            this.allowed = allowed;
        }

        public bool IsBlinkAllowed(Pawn pawn) => allowed;
    }

    private sealed class StubRegistry : IMechanoidRegistry
    {
        private readonly bool isMech;

        public StubRegistry(bool isMech)
        {
            this.isMech = isMech;
        }

        public IReadOnlyList<ThingDef> AllMechanoids => Array.Empty<ThingDef>();
        public IReadOnlyList<string> AllMechanoidDefNames => Array.Empty<string>();
        public bool IsMechanoidDef(ThingDef? def) => isMech;
        public bool IsMechanoidDefName(string? defName) => isMech;
        public void ResetCache() { }
    }

    [TestInitialize]
    public void Setup()
    {
        RimWorldTestHelpers.EnsureFleshTypesInitialized();
    }

    [TestMethod]
    public void Test_StaticFacade_DelegatesToInstance()
    {
        IMechanoidBlinkHediffManager original = MechanoidBlinkHediffManager.Instance;
        try
        {
            MockHediffManager mock = new();
            MechanoidBlinkHediffManager.Instance = mock;

            Assert.AreSame(mock, MechanoidBlinkHediffManager.Instance);

            Pawn pawn = new();
            MechanoidBlinkHediffManager.UpdateMechanoid(pawn);
            Assert.AreSame(pawn, mock.LastUpdatedPawn);

            MechanoidBlinkHediffManager.ApplyHediff(pawn);
            Assert.IsTrue(mock.ApplyHediffCalled);

            MechanoidBlinkHediffManager.RemoveHediff(pawn);
            Assert.IsTrue(mock.RemoveHediffCalled);

            MechanoidBlinkHediffManager.UpdateAllMechanoids();
            Assert.IsTrue(mock.UpdateAllCalled);
        }
        finally
        {
            MechanoidBlinkHediffManager.Instance = original;
        }
    }

    [TestMethod]
    public void Test_Instance_NullAssignment_ThrowsArgumentNullException()
    {
        Assert.ThrowsExactly<ArgumentNullException>(() =>
        {
            MechanoidBlinkHediffManager.Instance = null!;
        });
    }

    [TestMethod]
    public void Test_UpdateMechanoid_HandlesNullPawnSafely()
    {
        RimWorldMechanoidBlinkHediffManager manager = new();
        manager.UpdateMechanoid(null);
    }

    [TestMethod]
    public void Test_UpdateMechanoid_HandlesNullPawnDefSafely()
    {
        RimWorldMechanoidBlinkHediffManager manager = new();
        Pawn pawn = new() { def = null };
        manager.UpdateMechanoid(pawn);
    }

    [TestMethod]
    public void Test_UpdateMechanoid_HandlesNullPawnHealthSafely()
    {
        RimWorldMechanoidBlinkHediffManager manager = new();
        Pawn pawn = RimWorldTestHelpers.CreatePawn("Mech_Test", isMechanoid: true);
        pawn.health = null;
        manager.UpdateMechanoid(pawn);
    }

    [TestMethod]
    public void Test_ApplyHediff_HandlesNullHediffSetSafely()
    {
        RimWorldMechanoidBlinkHediffManager manager = new();
        Pawn pawn = RimWorldTestHelpers.CreatePawn("Mech_Test", isMechanoid: true);
        pawn.health = RimWorldTestHelpers.CreateAliveHealthTrackerWithoutHediffSet();

        Assert.IsFalse(pawn.Dead, "Precondition: pawn must be alive so hediffSet guard is exercised");
        Assert.IsFalse(manager.ApplyHediff(pawn), "ApplyHediff should return false safely when hediffSet is null");
    }

    [TestMethod]
    public void Test_UpdateMechanoid_UsesInjectedDependencies()
    {
        Pawn mech = RimWorldTestHelpers.CreatePawn("Mech_DI_Test", isMechanoid: true);
        mech.health = RimWorldTestHelpers.CreateAliveHealthTrackerWithoutHediffSet();
        Assert.IsFalse(mech.Dead, "Precondition: mech must be alive");

        SpyRimWorldHediffManager allowingManager = new(
            permissionCheckerProvider: () => new StubPermissionChecker(allowed: true),
            mechanoidRegistryProvider: () => new StubRegistry(isMech: true));

        allowingManager.UpdateMechanoid(mech);
        Assert.IsTrue(allowingManager.ApplyInvoked);
        Assert.IsFalse(allowingManager.RemoveInvoked);

        SpyRimWorldHediffManager denyingManager = new(
            permissionCheckerProvider: () => new StubPermissionChecker(allowed: false),
            mechanoidRegistryProvider: () => new StubRegistry(isMech: true));

        denyingManager.UpdateMechanoid(mech);
        Assert.IsFalse(denyingManager.ApplyInvoked);
        Assert.IsTrue(denyingManager.RemoveInvoked);
    }
}
#else
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MechanoidBlink.Tests;

[TestClass]
public class MechanoidBlinkHediffManagerTests
{
    private static void SkipBecauseRimWorldMissing() =>
        Assert.Inconclusive(TestSkipReasons.RimWorldRuntimeMissing);

    [TestMethod]
    public void Test_StaticFacade_DelegatesToInstance() => SkipBecauseRimWorldMissing();

    [TestMethod]
    public void Test_Instance_NullAssignment_ThrowsArgumentNullException() => SkipBecauseRimWorldMissing();

    [TestMethod]
    public void Test_UpdateMechanoid_HandlesNullPawnSafely() => SkipBecauseRimWorldMissing();

    [TestMethod]
    public void Test_UpdateMechanoid_HandlesNullPawnDefSafely() => SkipBecauseRimWorldMissing();

    [TestMethod]
    public void Test_UpdateMechanoid_HandlesNullPawnHealthSafely() => SkipBecauseRimWorldMissing();

    [TestMethod]
    public void Test_ApplyHediff_HandlesNullHediffSetSafely() => SkipBecauseRimWorldMissing();

    [TestMethod]
    public void Test_UpdateMechanoid_UsesInjectedDependencies() => SkipBecauseRimWorldMissing();
}
#endif
