using MechanoidBlink.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MechanoidBlink.Tests;

/// <summary>
/// Pure unit tests for <see cref="MechanoidDefClassifier"/> that execute
/// without requiring RimWorld or AutoBlink runtime assemblies.
/// </summary>
[TestClass]
public class MechanoidDefClassifierTests
{
    [TestMethod]
    public void Test_LivingMechanoidPawn_ReturnsTrue()
    {
        Assert.IsTrue(MechanoidDefClassifier.IsLivingMechanoidDef(
            hasRace: true,
            isMechanoid: true,
            isPawnCategory: true,
            isCorpse: false));
    }

    [TestMethod]
    public void Test_CorpseMechanoid_ReturnsFalse()
    {
        Assert.IsFalse(MechanoidDefClassifier.IsLivingMechanoidDef(
            hasRace: true,
            isMechanoid: true,
            isPawnCategory: false,
            isCorpse: true));

        Assert.IsFalse(MechanoidDefClassifier.IsLivingMechanoidDef(
            hasRace: true,
            isMechanoid: true,
            isPawnCategory: true,
            isCorpse: true));
    }

    [TestMethod]
    public void Test_NonMechanoidPawn_ReturnsFalse()
    {
        Assert.IsFalse(MechanoidDefClassifier.IsLivingMechanoidDef(
            hasRace: true,
            isMechanoid: false,
            isPawnCategory: true,
            isCorpse: false));
    }

    [TestMethod]
    public void Test_BuildingOrItemOrNullRace_ReturnsFalse()
    {
        Assert.IsFalse(MechanoidDefClassifier.IsLivingMechanoidDef(
            hasRace: true,
            isMechanoid: true,
            isPawnCategory: false,
            isCorpse: false));

        Assert.IsFalse(MechanoidDefClassifier.IsLivingMechanoidDef(
            hasRace: false,
            isMechanoid: false,
            isPawnCategory: true,
            isCorpse: false));
    }
}
