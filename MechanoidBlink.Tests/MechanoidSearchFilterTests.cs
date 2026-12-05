using System;
using System.Collections.Generic;
using MechanoidBlink.UI;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MechanoidBlink.Tests;

/// <summary>
/// Pure unit tests for <see cref="MechanoidSearchFilter"/> that execute
/// without requiring RimWorld or AutoBlink runtime assemblies.
/// </summary>
[TestClass]
public class MechanoidSearchFilterTests
{
    private sealed record DummyDef(string DefName, string? Label);

    [TestMethod]
    public void Test_EmptyOrNullFilter_ReturnsOriginalListDirectly()
    {
        var list = new List<DummyDef>
        {
            new("Mech_Centipede", "Centipede"),
            new("Mech_Lancer", "Lancer")
        };

        Assert.AreSame(list, MechanoidSearchFilter.Filter(list, null, static d => d.Label, static d => d.DefName));
        Assert.AreSame(list, MechanoidSearchFilter.Filter(list, "", static d => d.Label, static d => d.DefName));
        Assert.AreSame(list, MechanoidSearchFilter.Filter(list, "   ", static d => d.Label, static d => d.DefName));
    }

    [TestMethod]
    public void Test_NullOrEmptyList_ReturnsEmptyArray()
    {
        var resultNull = MechanoidSearchFilter.Filter<DummyDef>(null, "mech", static d => d.Label, static d => d.DefName);
        Assert.AreEqual(0, resultNull.Count);

        var resultEmpty = MechanoidSearchFilter.Filter(Array.Empty<DummyDef>(), "mech", static d => d.Label, static d => d.DefName);
        Assert.AreEqual(0, resultEmpty.Count);
    }

    [TestMethod]
    public void Test_MatchesLabel_CaseInsensitive()
    {
        var centipede = new DummyDef("Mech_Centipede", "Heavy Centipede");
        var lancer = new DummyDef("Mech_Lancer", "Sniper Lancer");
        var scyther = new DummyDef("Mech_Scyther", "Blade Scyther");
        var list = new List<DummyDef> { centipede, lancer, scyther };

        var results = MechanoidSearchFilter.Filter(list, "heavy", static d => d.Label, static d => d.DefName);
        Assert.AreEqual(1, results.Count);
        Assert.AreEqual("Heavy Centipede", results[0].Label);

        var resultsUpper = MechanoidSearchFilter.Filter(list, "LANCER", static d => d.Label, static d => d.DefName);
        Assert.AreEqual(1, resultsUpper.Count);
        Assert.AreEqual("Sniper Lancer", resultsUpper[0].Label);
    }

    [TestMethod]
    public void Test_MatchesDefName()
    {
        var mechaA = new DummyDef("Special_Mechanoid_Alpha", "Alpha");
        var mechaB = new DummyDef("Special_Mechanoid_Beta", "Beta");
        var walker = new DummyDef("Combat_Walker", "Walker");
        var list = new List<DummyDef> { mechaA, mechaB, walker };

        var results = MechanoidSearchFilter.Filter(list, "special_mechanoid", static d => d.Label, static d => d.DefName);
        Assert.AreEqual(2, results.Count);
        Assert.IsTrue(results.Contains(mechaA));
        Assert.IsTrue(results.Contains(mechaB));
    }

    [TestMethod]
    public void Test_NoMatch_ReturnsEmptyList()
    {
        var list = new List<DummyDef> { new("Mech_Centipede", "Centipede") };
        var results = MechanoidSearchFilter.Filter(list, "NonExistentTerm12345", static d => d.Label, static d => d.DefName);
        Assert.AreEqual(0, results.Count);
    }

    [TestMethod]
    public void Test_NullSelector_ThrowsArgumentNullException()
    {
        var list = new List<DummyDef> { new("Mech_Centipede", "Centipede") };
        Assert.ThrowsExactly<ArgumentNullException>(() =>
            MechanoidSearchFilter.Filter(list, "mech", null!, static d => d.DefName));
        Assert.ThrowsExactly<ArgumentNullException>(() =>
            MechanoidSearchFilter.Filter(list, "mech", static d => d.Label, null!));
    }
}
