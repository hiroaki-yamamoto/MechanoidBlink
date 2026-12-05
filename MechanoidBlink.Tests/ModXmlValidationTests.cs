using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MechanoidBlink.Tests;

/// <summary>
/// Pure XML integrity and specification tests for mod metadata, defs, and localization files.
/// Executes in all environments without requiring RimWorld or AutoBlink runtime assemblies.
/// </summary>
[TestClass]
public class ModXmlValidationTests
{
    private static string FindModRoot()
    {
        DirectoryInfo? current = new(AppContext.BaseDirectory);
        while (current != null)
        {
            if (File.Exists(Path.Combine(current.FullName, "LoadFolders.xml")) &&
                Directory.Exists(Path.Combine(current.FullName, "About")))
            {
                return current.FullName;
            }

            current = current.Parent;
        }

        Assert.Fail($"Could not locate mod root directory from '{AppContext.BaseDirectory}'.");
        return string.Empty;
    }

    [TestMethod]
    public void Test_AllModXmlFiles_AreWellFormed()
    {
        string root = FindModRoot();
        var xmlFiles = new System.Collections.Generic.List<string>
        {
            Path.Combine(root, "LoadFolders.xml")
        };

        foreach (string folder in new[] { "About", "Common" })
        {
            string dir = Path.Combine(root, folder);
            if (Directory.Exists(dir))
            {
                xmlFiles.AddRange(Directory.EnumerateFiles(dir, "*.xml", SearchOption.AllDirectories));
            }
        }

        Assert.IsTrue(xmlFiles.Count >= 5, "Expected LoadFolders.xml, About.xml, Defs, and Language XML files.");

        foreach (string file in xmlFiles)
        {
            XDocument doc = XDocument.Load(file);
            Assert.IsNotNull(doc.Root, $"XML file '{file}' must have a root element.");
        }
    }

    [TestMethod]
    public void Test_HediffDefXml_ConformsToSpecification()
    {
        string path = Path.Combine(FindModRoot(), "Common", "Defs", "Hediffs.xml");
        XDocument doc = XDocument.Load(path);

        XElement? hediffDef = doc.Root?.Element("HediffDef");
        Assert.IsNotNull(hediffDef, "Common/Defs/Hediffs.xml must define a HediffDef.");
        Assert.AreEqual("MechanoidBlink_Hediff", hediffDef.Element("defName")?.Value);
        Assert.AreEqual("Mechanoid Blink", hediffDef.Element("label")?.Value);
        Assert.AreEqual("This mechanoid can teleport automatically.", hediffDef.Element("description")?.Value);
        Assert.AreEqual("HediffWithComps", hediffDef.Element("hediffClass")?.Value);
        Assert.AreEqual("(0.52, 1.0, 0.95)", hediffDef.Element("defaultLabelColor")?.Value);
        Assert.AreEqual("false", hediffDef.Element("isBad")?.Value);
        Assert.AreEqual("1.0", hediffDef.Element("initialSeverity")?.Value);
        Assert.AreEqual("1.0", hediffDef.Element("maxSeverity")?.Value);

        XElement? comp = hediffDef.Element("comps")?.Elements("li").FirstOrDefault();
        Assert.IsNotNull(comp, "HediffDef must include an AutoBlink comp entry.");
        Assert.AreEqual("AutoBlink.HediffCompProperties_AutoBlinkSource", comp.Attribute("Class")?.Value);
        Assert.AreEqual("MechanoidBlink_Profile", comp.Element("profile")?.Value);
    }

    [TestMethod]
    public void Test_AutoBlinkProfileXml_AllowsHostileMechanoids()
    {
        string path = Path.Combine(FindModRoot(), "Common", "Defs", "AutoBlinkProfiles.xml");
        XDocument doc = XDocument.Load(path);

        XElement? profileDef = doc.Root?.Elements().FirstOrDefault(e => e.Name.LocalName == "AutoBlink.AutoBlinkProfileDef");
        Assert.IsNotNull(profileDef, "Common/Defs/AutoBlinkProfiles.xml must define AutoBlink.AutoBlinkProfileDef.");
        Assert.AreEqual("MechanoidBlink_Profile", profileDef.Element("defName")?.Value);
        Assert.AreEqual("false", profileDef.Element("playerFactionOnly")?.Value);
    }
}
