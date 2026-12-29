using System;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using GearLossOnCapture.Data;
using GearLossOnCapture.Diagnostics;

namespace GearLossOnCapture.Core;

// The only place mod code reads settings from. MCM loaded -> MCM. MCM not loaded -> ModConfiguration.xml.
internal static class ModSettings
{
    private static ModConfiguration _xml = new();
    private static XmlSerializer? _serializer;
    private static McmBridge? _mcm;

    internal static float Chance => _mcm != null ? _mcm.Chance() : _xml.General.Chance;

    internal static float SlotChance => _mcm != null ? _mcm.SlotChance() : _xml.General.SlotChance;

    internal static int MinItemValue => _mcm != null ? _mcm.MinItemValue() : _xml.General.MinItemValue;

    internal static bool ReequipOnRelease => _mcm != null ? _mcm.ReequipOnRelease() : _xml.General.ReequipOnRelease;

    internal static bool LoseBattle => _mcm != null ? _mcm.LoseBattle() : _xml.EquipmentSets.LoseBattle;

    internal static bool LoseCivilian => _mcm != null ? _mcm.LoseCivilian() : _xml.EquipmentSets.LoseCivilian;

    internal static bool LoseStealth => _mcm != null ? _mcm.LoseStealth() : _xml.EquipmentSets.LoseStealth;

    internal static bool AI => _mcm != null ? _mcm.AI() : _xml.WhoLosesGear.AI;

    internal static bool Player => _mcm != null ? _mcm.Player() : _xml.WhoLosesGear.Player;

    internal static bool PlayerClan => _mcm != null ? _mcm.PlayerClan() : _xml.WhoLosesGear.PlayerClan;

    internal static bool PlayerCaravanMasters => _mcm != null ? _mcm.PlayerCaravanMasters() : _xml.WhoLosesGear.PlayerCaravanMasters;

    internal static bool PlayerCaptorTakes => _mcm != null ? _mcm.PlayerCaptorTakes() : _xml.CaptorRules.PlayerCaptorTakes;

    internal static bool BanditsAlways => _mcm != null ? _mcm.BanditsAlways() : _xml.CaptorRules.BanditsAlways;

    internal static bool HonorableSpares => _mcm != null ? _mcm.HonorableSpares() : _xml.CaptorRules.HonorableSpares;

    internal static bool MercifulSpares => _mcm != null ? _mcm.MercifulSpares() : _xml.CaptorRules.MercifulSpares;

    internal static bool DishonorableAlways => _mcm != null ? _mcm.DishonorableAlways() : _xml.CaptorRules.DishonorableAlways;

    internal static bool RelationSpares => _mcm != null ? _mcm.RelationSpares() : _xml.CaptorRules.RelationSpares;

    internal static int SpareRelation => _mcm != null ? _mcm.SpareRelation() : _xml.CaptorRules.SpareRelation;

    internal static bool ExecutionTakesAll => _mcm != null ? _mcm.ExecutionTakesAll() : _xml.CaptorRules.ExecutionTakesAll;

    internal static bool LoggingEnabled => _mcm != null ? _mcm.LoggingEnabled() : _xml.TechnicalSettings.LoggingEnabled;

    private static XmlSerializer Serializer => _serializer ??= new XmlSerializer(typeof(ModConfiguration));

    // Called on every campaign start.
    internal static void Reload()
    {
        _mcm = null;
        _xml = new ModConfiguration();

        if (McmBridge.Current is { } mcm)
        {
            if (mcm.HasSettings())
            {
                _mcm = mcm;
                return;
            }

            GlocLog.Warn("MCM is loaded but returned no settings for this mod. Using " + ModInfo.ConfigurationFileName + " instead.");
        }

        _xml = LoadFromFile();
    }

    private static ModConfiguration LoadFromFile()
    {
        string path = Path.Combine(ModInfo.ModuleRoot, ModInfo.ConfigurationFileName);
        ModConfiguration configuration = new();

        if (!File.Exists(path))
        {
            GlocLog.Warn(ModInfo.ConfigurationFileName + " was missing. Created it with the default settings.");
            TryWrite(path, configuration);
            return configuration;
        }

        try
        {
            configuration = Read(path);
            if (!HasEverySetting(path, configuration))
            {
                GlocLog.Warn(ModInfo.ConfigurationFileName + " had missing settings. Added them with their default values.");
                TryWrite(path, configuration);
            }
        }
        catch (Exception ex) when (ex is InvalidOperationException or XmlException)
        {
            GlocLog.Warn(ModInfo.ConfigurationFileName + " was broken and was replaced with the default settings. Reason: " + (ex.InnerException?.Message ?? ex.Message));
            configuration = new ModConfiguration();
            TryWrite(path, configuration);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            GlocLog.Warn(ModInfo.ConfigurationFileName + " could not be opened. Using the default settings. Reason: " + ex.Message);
            configuration = new ModConfiguration();
        }

        // Out-of-range values are corrected in memory only; the file keeps what the player typed.
        configuration.Clamp();
        return configuration;
    }

    private static ModConfiguration Read(string path)
    {
        using FileStream stream = File.OpenRead(path);
        return Serializer.Deserialize(stream) as ModConfiguration ?? new ModConfiguration();
    }

    private static void TryWrite(string path, ModConfiguration configuration)
    {
        try
        {
            XmlWriterSettings writerSettings = new() { Indent = true, Encoding = Encoding.UTF8 };
            using XmlWriter writer = XmlWriter.Create(path, writerSettings);
            Serializer.Serialize(writer, configuration, NoNamespaces());
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            GlocLog.Warn(ModInfo.ConfigurationFileName + " could not be written. The settings are kept in memory for this session. Reason: " + ex.Message);
        }
    }

    private static bool HasEverySetting(string path, ModConfiguration configuration)
    {
        XDocument complete = new();
        using (XmlWriter writer = complete.CreateWriter())
        {
            Serializer.Serialize(writer, configuration, NoNamespaces());
        }

        XElement? fileRoot = XDocument.Load(path).Root;
        return fileRoot != null && complete.Root != null && ContainsEveryElement(fileRoot, complete.Root);
    }

    private static bool ContainsEveryElement(XElement actual, XElement expected)
    {
        foreach (XElement expectedChild in expected.Elements())
        {
            XElement? actualChild = actual.Element(expectedChild.Name);
            if (actualChild == null || !ContainsEveryElement(actualChild, expectedChild)) return false;
        }

        return true;
    }

    private static XmlSerializerNamespaces NoNamespaces()
    {
        XmlSerializerNamespaces namespaces = new();
        namespaces.Add(string.Empty, string.Empty);
        return namespaces;
    }
}
