#if HAS_RIMWORLD_RUNTIME
using System.Collections.Generic;
using MechanoidBlink.Core;
using MechanoidBlink.Patches;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using RimWorld;
using Verse;

namespace MechanoidBlink.Tests;

[TestClass]
public class PatchUnitTests
{
    private sealed class SpyHediffManager : IMechanoidBlinkHediffManager
    {
        public List<Pawn> UpdatedPawns { get; } = new();

        public HediffDef? GetHediffDef() => null;
        public void ResetCache() { }
        public bool HasHediff(Pawn? pawn) => false;
        public bool ApplyHediff(Pawn? pawn) => true;
        public bool RemoveHediff(Pawn? pawn) => true;

        public void UpdateMechanoid(Pawn? pawn)
        {
            if (pawn != null)
            {
                UpdatedPawns.Add(pawn);
            }
        }

        public void UpdateAllMechanoids() { }
    }

    private IMechanoidBlinkHediffManager originalManager = null!;
    private SpyHediffManager spyManager = null!;

    [TestInitialize]
    public void Setup()
    {
        RimWorldTestHelpers.EnsureFleshTypesInitialized();
        originalManager = MechanoidBlinkHediffManager.Instance;
        spyManager = new SpyHediffManager();
        MechanoidBlinkHediffManager.Instance = spyManager;
    }

    [TestCleanup]
    public void Cleanup()
    {
        MechanoidBlinkHediffManager.Instance = originalManager;
    }

    [TestMethod]
    public void Test_Patch_Pawn_SpawnSetup_InvokesUpdateForMechanoidsOnly()
    {
        Pawn mech = CreateTestPawn(isMechanoid: true);
        Pawn human = CreateTestPawn(isMechanoid: false);

        Patch_Pawn_SpawnSetup.Postfix(mech);
        Assert.AreEqual(1, spyManager.UpdatedPawns.Count);
        Assert.AreSame(mech, spyManager.UpdatedPawns[0]);

        Patch_Pawn_SpawnSetup.Postfix(human);
        Assert.AreEqual(1, spyManager.UpdatedPawns.Count, "Non-mechanoids should not trigger UpdateMechanoid in SpawnSetup patch");
    }

    [TestMethod]
    public void Test_Patch_CompCanBeDormant_WakeUp_InvokesUpdateForMechanoidsOnly()
    {
        Pawn mech = CreateTestPawn(isMechanoid: true);
        Pawn human = CreateTestPawn(isMechanoid: false);

        CompCanBeDormant mechComp = new() { parent = mech };
        Patch_CompCanBeDormant_WakeUp.Postfix(mechComp);
        Assert.AreEqual(1, spyManager.UpdatedPawns.Count);
        Assert.AreSame(mech, spyManager.UpdatedPawns[0]);

        CompCanBeDormant humanComp = new() { parent = human };
        Patch_CompCanBeDormant_WakeUp.Postfix(humanComp);
        Assert.AreEqual(1, spyManager.UpdatedPawns.Count, "Non-mechanoids should not trigger UpdateMechanoid on WakeUp");
    }

    [TestMethod]
    public void Test_Patch_Pawn_SetFaction_InvokesUpdateForMechanoidsOnly()
    {
        Pawn mech = CreateTestPawn(isMechanoid: true);
        Pawn human = CreateTestPawn(isMechanoid: false);

        Patch_Pawn_SetFaction.Postfix(mech);
        Assert.AreEqual(1, spyManager.UpdatedPawns.Count);
        Assert.AreSame(mech, spyManager.UpdatedPawns[0]);

        Patch_Pawn_SetFaction.Postfix(human);
        Assert.AreEqual(1, spyManager.UpdatedPawns.Count, "Non-mechanoids should not trigger UpdateMechanoid on SetFaction");
    }

    [TestMethod]
    public void Test_Patch_MentalState_TryStartMentalState_RequiresResultTrueAndMechanoid()
    {
        Pawn mech = CreateTestPawn(isMechanoid: true);

        Patch_MentalState.Postfix_TryStartMentalState(__result: false, ___pawn: mech);
        Assert.AreEqual(0, spyManager.UpdatedPawns.Count, "Failed mental state transition should not trigger update");

        Patch_MentalState.Postfix_TryStartMentalState(__result: true, ___pawn: mech);
        Assert.AreEqual(1, spyManager.UpdatedPawns.Count);
        Assert.AreSame(mech, spyManager.UpdatedPawns[0]);

        Pawn human = CreateTestPawn(isMechanoid: false);
        Patch_MentalState.Postfix_TryStartMentalState(__result: true, ___pawn: human);
        Assert.AreEqual(1, spyManager.UpdatedPawns.Count);
    }

    [TestMethod]
    public void Test_Patch_MentalState_ClearMentalStateDirect_UpdatesMechanoid()
    {
        Pawn mech = CreateTestPawn(isMechanoid: true);
        Pawn human = CreateTestPawn(isMechanoid: false);

        Patch_MentalState.Postfix_ClearMentalStateDirect(___pawn: mech);
        Assert.AreEqual(1, spyManager.UpdatedPawns.Count);

        Patch_MentalState.Postfix_ClearMentalStateDirect(___pawn: human);
        Assert.AreEqual(1, spyManager.UpdatedPawns.Count);
    }

    [TestMethod]
    public void Test_Patch_MentalState_Reset_UpdatesMechanoid()
    {
        Pawn mech = CreateTestPawn(isMechanoid: true);
        Pawn human = CreateTestPawn(isMechanoid: false);

        Patch_MentalState.Postfix_Reset(___pawn: mech);
        Assert.AreEqual(1, spyManager.UpdatedPawns.Count);

        Patch_MentalState.Postfix_Reset(___pawn: human);
        Assert.AreEqual(1, spyManager.UpdatedPawns.Count);
    }

    private static Pawn CreateTestPawn(bool isMechanoid)
    {
        return RimWorldTestHelpers.CreatePawn(
            defName: isMechanoid ? "Test_Mech_Pawn" : "Test_Human_Pawn",
            isMechanoid: isMechanoid);
    }
}
#else
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MechanoidBlink.Tests;

[TestClass]
public class PatchUnitTests
{
    private static void SkipBecauseRimWorldMissing() =>
        Assert.Inconclusive(TestSkipReasons.RimWorldRuntimeMissing);

    [TestMethod]
    public void Test_Patch_Pawn_SpawnSetup_InvokesUpdateForMechanoidsOnly() => SkipBecauseRimWorldMissing();

    [TestMethod]
    public void Test_Patch_CompCanBeDormant_WakeUp_InvokesUpdateForMechanoidsOnly() => SkipBecauseRimWorldMissing();

    [TestMethod]
    public void Test_Patch_Pawn_SetFaction_InvokesUpdateForMechanoidsOnly() => SkipBecauseRimWorldMissing();

    [TestMethod]
    public void Test_Patch_MentalState_TryStartMentalState_RequiresResultTrueAndMechanoid() => SkipBecauseRimWorldMissing();

    [TestMethod]
    public void Test_Patch_MentalState_ClearMentalStateDirect_UpdatesMechanoid() => SkipBecauseRimWorldMissing();

    [TestMethod]
    public void Test_Patch_MentalState_Reset_UpdatesMechanoid() => SkipBecauseRimWorldMissing();
}
#endif
