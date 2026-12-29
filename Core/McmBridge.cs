using System;
using System.IO;
using System.Reflection;
using GearLossOnCapture.Data;
using GearLossOnCapture.Diagnostics;
using TaleWorlds.ModuleManager;

namespace GearLossOnCapture.Core;

// The way to the settings in Mod Configuration Menu (MCM), which is optional.
// No type of this DLL may be built on an MCM type (base class, field, property, signature): the game reads all types of it at launch and stops
// when MCM is not installed. MCMSettings is therefore in GearLossOnCapture.MCM.dll (folder Mcm), which is loaded only when MCM is active.
internal abstract class McmBridge
{
    private const string McmModuleId = "Bannerlord.MBOptionScreen";
    private const string SettingsDllName = ModInfo.ModuleId + ".MCM.dll";
    private const string ReaderTypeName = "GearLossOnCapture.Mcm.McmSettingsReader";

    // null = MCM is not there, ModConfiguration.xml is used.
    internal static McmBridge? Current { get; private set; }

    // False when MCM knows no settings of this mod.
    internal abstract bool HasSettings();

    internal abstract float Chance();

    internal abstract float SlotChance();

    internal abstract int MinItemValue();

    internal abstract bool ReequipOnRelease();

    internal abstract bool LoseBattle();

    internal abstract bool LoseCivilian();

    internal abstract bool LoseStealth();

    internal abstract bool AI();

    internal abstract bool Player();

    internal abstract bool PlayerClan();

    internal abstract bool PlayerCaravanMasters();

    internal abstract bool PlayerCaptorTakes();

    internal abstract bool BanditsAlways();

    internal abstract bool HonorableSpares();

    internal abstract bool MercifulSpares();

    internal abstract bool DishonorableAlways();

    internal abstract bool RelationSpares();

    internal abstract int SpareRelation();

    internal abstract bool ExecutionTakesAll();

    internal abstract bool LoggingEnabled();

    // Called in SubModule.OnSubModuleLoad: MCM looks for settings classes only once, right before the main menu.
    internal static void Load()
    {
        if (Current != null || !ModuleHelper.IsModuleActive(McmModuleId)) return;

        try
        {
            string folder = Path.GetDirectoryName(typeof(McmBridge).Assembly.Location) ?? string.Empty;
            Type reader = Assembly.LoadFrom(Path.Combine(folder, SettingsDllName)).GetType(ReaderTypeName, throwOnError: true)!;
            Current = (McmBridge)Activator.CreateInstance(reader, nonPublic: true)!;
        }
        catch (Exception ex)
        {
            GlocLog.Warn(SettingsDllName + " could not be loaded. Using " + ModInfo.ConfigurationFileName + " instead. Reason: " + ex.GetType().Name + ": " + ex.Message);
        }
    }
}
