using System;
using System.Collections.Generic;
using MechanoidBlink.UI;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MechanoidBlink.Tests;

/// <summary>
/// Pure unit tests for <see cref="MechanoidListFilterCache{T}"/> that execute
/// without requiring RimWorld or AutoBlink runtime assemblies.
/// </summary>
[TestClass]
public class MechanoidListFilterCacheTests
{
    private sealed record DummyMech(string DefName, string? Label);

    [TestMethod]
    public void Test_Constructor_NullSelectors_ThrowArgumentNullException()
    {
        Assert.ThrowsExactly<ArgumentNullException>(() =>
            _ = new MechanoidListFilterCache<DummyMech>(null!, static d => d.DefName));

        Assert.ThrowsExactly<ArgumentNullException>(() =>
            _ = new MechanoidListFilterCache<DummyMech>(static d => d.Label, null!));
    }

    [TestMethod]
    public void Test_SameSourceAndFilter_ReturnsCachedInstance()
    {
        MechanoidListFilterCache<DummyMech> cache = new(static d => d.Label, static d => d.DefName);
        List<DummyMech> source = new()
        {
            new("Mech_Centipede", "Centipede"),
            new("Mech_Lancer", "Lancer")
        };

        IReadOnlyList<DummyMech> first = cache.GetFiltered(source, "cent");
        IReadOnlyList<DummyMech> second = cache.GetFiltered(source, "cent");

        Assert.AreSame(first, second, "Repeated queries with unchanged source and filter should reuse the cached instance");
        Assert.AreEqual(1, first.Count);
        Assert.AreEqual("Mech_Centipede", first[0].DefName);
    }

    [TestMethod]
    public void Test_ReplacedSourceWithSameCount_InvalidatesCache()
    {
        MechanoidListFilterCache<DummyMech> cache = new(static d => d.Label, static d => d.DefName);
        List<DummyMech> sourceA = new()
        {
            new("Mech_Centipede", "Centipede"),
            new("Mech_Lancer", "Lancer")
        };
        List<DummyMech> sourceB = new()
        {
            new("Mech_Scyther", "Scyther"),
            new("Mech_Pikeman", "Pikeman")
        };

        IReadOnlyList<DummyMech> resultA = cache.GetFiltered(sourceA, "scyther");
        Assert.AreEqual(0, resultA.Count);

        // Even though sourceB has the same Count (2), reference change must invalidate the cache.
        IReadOnlyList<DummyMech> resultB = cache.GetFiltered(sourceB, "scyther");
        Assert.AreEqual(1, resultB.Count);
        Assert.AreEqual("Mech_Scyther", resultB[0].DefName);
    }

    [TestMethod]
    public void Test_FilterChangeAndReset_RecomputeResults()
    {
        MechanoidListFilterCache<DummyMech> cache = new(static d => d.Label, static d => d.DefName);
        List<DummyMech> source = new()
        {
            new("Mech_Centipede", "Centipede"),
            new("Mech_Lancer", "Lancer")
        };

        IReadOnlyList<DummyMech> first = cache.GetFiltered(source, "cent");
        IReadOnlyList<DummyMech> changed = cache.GetFiltered(source, "lancer");
        Assert.AreEqual(1, changed.Count);
        Assert.AreEqual("Mech_Lancer", changed[0].DefName);

        cache.Reset();
        IReadOnlyList<DummyMech> afterReset = cache.GetFiltered(source, "cent");
        Assert.AreNotSame(first, afterReset, "Reset should clear cached results and produce a new filtered list");
        Assert.AreEqual(1, afterReset.Count);
        Assert.AreEqual("Mech_Centipede", afterReset[0].DefName);
    }
}
