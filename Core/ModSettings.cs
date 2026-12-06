using System;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using HealingOnKillBasedOnMedicineSkill.Data;
using HealingOnKillBasedOnMedicineSkill.Diagnostics;

namespace HealingOnKillBasedOnMedicineSkill.Core;

// The only place mod code reads settings from. MCM loaded -> MCM. MCM not loaded -> ModConfiguration.xml.
internal static class ModSettings
{
    private const string McmAssemblyName = "MCMv5";

    private static ModConfiguration _xml = new();
    private static XmlSerializer? _serializer;
    private static bool _useMcm;

    #region Main modification settings
    internal static bool EnableHealingOnEnemyKill => _useMcm ? McmEnableHealingOnEnemyKill() : _xml.MainModificationSettings.EnableHealingOnEnemyKill;

    internal static bool EnableMinimumHealingOfOneHealth => _useMcm ? McmEnableMinimumHealingOfOneHealth() : _xml.MainModificationSettings.EnableMinimumHealingOfOneHealth;

    internal static int MaxMedSkillThreshold => _useMcm ? McmMaxMedSkillThreshold() : _xml.MainModificationSettings.MaxMedSkillThreshold;

    internal static int MaxHpToHeal => _useMcm ? McmMaxHpToHeal() : _xml.MainModificationSettings.MaxHpToHeal;

    internal static bool ShowWhenHeroKillsAnotherHero => _useMcm ? McmShowWhenHeroKillsAnotherHero() : _xml.MainModificationSettings.ShowWhenHeroKillsAnotherHero;

    internal static int MainHeroHealingMultiplier => _useMcm ? McmMainHeroHealingMultiplier() : _xml.MainModificationSettings.MainHeroHealingMultiplier;

    internal static int NpcHeroesHealingMultiplier => _useMcm ? McmNpcHeroesHealingMultiplier() : _xml.MainModificationSettings.NpcHeroesHealingMultiplier;

    internal static bool ShowHealingNextToHealthBar => _useMcm ? McmShowHealingNextToHealthBar() : _xml.MainModificationSettings.ShowHealingNextToHealthBar;
    #endregion

    #region Medicine skill progression adjustments
    internal static bool AllHeroesReceiveMedicineExpWhenWounded => _useMcm ? McmAllHeroesReceiveMedicineExpWhenWounded() : _xml.MedicineSkillProgressionAdjustments.AllHeroesReceiveMedicineExpWhenWounded;

    internal static bool UseLearningRateModifier => _useMcm ? McmUseLearningRateModifier() : _xml.MedicineSkillProgressionAdjustments.UseLearningRateModifier;

    internal static int ExpPercentageDivisor => _useMcm ? McmExpPercentageDivisor() : _xml.MedicineSkillProgressionAdjustments.ExpPercentageDivisor;

    internal static int MaxExpPercentPerHour => _useMcm ? McmMaxExpPercentPerHour() : _xml.MedicineSkillProgressionAdjustments.MaxExpPercentPerHour;
    #endregion

    #region Technical settings
    internal static bool LoggingEnabled => _useMcm ? McmLoggingEnabled() : _xml.TechnicalSettings.LoggingEnabled;
    #endregion

    private static XmlSerializer Serializer => _serializer ??= new XmlSerializer(typeof(ModConfiguration));

    // Called on every game start (campaign and custom battle).
    internal static void Reload()
    {
        _useMcm = false;
        _xml = new ModConfiguration();

        if (IsMcmLoaded())
        {
            if (McmHasSettings())
            {
                _useMcm = true;
                return;
            }

            HokbomsLog.Warn("MCM is loaded but returned no settings for this mod. Using " + ModInfo.ConfigurationFileName + " instead.");
        }

        _xml = LoadFromFile();
    }

    private static bool IsMcmLoaded()
    {
        Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
        for (int i = 0; i < assemblies.Length; i++)
        {
            if (assemblies[i].GetName().Name == McmAssemblyName) return true;
        }

        return false;
    }

    // Every method that touches MCMSettings must be NoInlining and may only be called when MCM is loaded.
    // Otherwise the game tries to load MCM's classes and crashes when MCM is not installed.
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool McmHasSettings() => MCMSettings.Instance != null;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool McmEnableHealingOnEnemyKill() => MCMSettings.Instance?.EnableHealingOnEnemyKill ?? ModConfiguration.EnableHealingOnEnemyKillDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool McmEnableMinimumHealingOfOneHealth() => MCMSettings.Instance?.EnableMinimumHealingOfOneHealth ?? ModConfiguration.EnableMinimumHealingOfOneHealthDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int McmMaxMedSkillThreshold() => MCMSettings.Instance?.MaxMedSkillThreshold ?? ModConfiguration.MaxMedSkillThresholdDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int McmMaxHpToHeal() => MCMSettings.Instance?.MaxHPToHeal ?? ModConfiguration.MaxHpToHealDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool McmShowWhenHeroKillsAnotherHero() => MCMSettings.Instance?.ShowWhenHeroKillsAnotherHero ?? ModConfiguration.ShowWhenHeroKillsAnotherHeroDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int McmMainHeroHealingMultiplier() => MCMSettings.Instance?.MainHeroeHealingMultiplier ?? ModConfiguration.MainHeroHealingMultiplierDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int McmNpcHeroesHealingMultiplier() => MCMSettings.Instance?.NPCHeroesHealingMultiplier ?? ModConfiguration.NpcHeroesHealingMultiplierDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool McmShowHealingNextToHealthBar() => MCMSettings.Instance?.ShowHealingNextToHealthBar ?? ModConfiguration.ShowHealingNextToHealthBarDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool McmAllHeroesReceiveMedicineExpWhenWounded() => MCMSettings.Instance?.AllHeroesRecieveMedicineExpWhenWounded ?? ModConfiguration.AllHeroesReceiveMedicineExpWhenWoundedDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool McmUseLearningRateModifier() => MCMSettings.Instance?.UseLearningRateModifier ?? ModConfiguration.UseLearningRateModifierDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int McmExpPercentageDivisor() => MCMSettings.Instance?.ExpPercentageDivisor ?? ModConfiguration.ExpPercentageDivisorDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int McmMaxExpPercentPerHour() => MCMSettings.Instance?.MaxExpPercentPerHour ?? ModConfiguration.MaxExpPercentPerHourDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool McmLoggingEnabled() => MCMSettings.Instance?.LoggingEnabled ?? ModConfiguration.LoggingEnabledDefault;

    private static ModConfiguration LoadFromFile()
    {
        string path = Path.Combine(ModInfo.ModuleRoot, ModInfo.ConfigurationFileName);
        ModConfiguration configuration = new();

        if (!File.Exists(path))
        {
            HokbomsLog.Warn(ModInfo.ConfigurationFileName + " was missing. Created it with the default settings.");
            TryWrite(path, configuration);
            return configuration;
        }

        try
        {
            configuration = Read(path);
            if (!HasEverySetting(path, configuration))
            {
                HokbomsLog.Warn(ModInfo.ConfigurationFileName + " had missing settings. Added them with their default values.");
                TryWrite(path, configuration);
            }
        }
        catch (Exception ex) when (ex is InvalidOperationException or XmlException)
        {
            HokbomsLog.Warn(ModInfo.ConfigurationFileName + " was broken and was replaced with the default settings. Reason: " + (ex.InnerException?.Message ?? ex.Message));
            configuration = new ModConfiguration();
            TryWrite(path, configuration);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            HokbomsLog.Warn(ModInfo.ConfigurationFileName + " could not be opened. Using the default settings. Reason: " + ex.Message);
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
            HokbomsLog.Warn(ModInfo.ConfigurationFileName + " could not be written. The settings are kept in memory for this session. Reason: " + ex.Message);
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
