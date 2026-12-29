using System;
using System.IO;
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
    private static ModConfiguration _xml = new();
    private static XmlSerializer? _serializer;
    private static McmBridge? _mcm;

    #region Main modification settings
    internal static bool EnableHealingOnEnemyKill => _mcm != null ? _mcm.EnableHealingOnEnemyKill() : _xml.MainModificationSettings.EnableHealingOnEnemyKill;

    internal static bool EnableMinimumHealingOfOneHealth => _mcm != null ? _mcm.EnableMinimumHealingOfOneHealth() : _xml.MainModificationSettings.EnableMinimumHealingOfOneHealth;

    internal static int MaxMedSkillThreshold => _mcm != null ? _mcm.MaxMedSkillThreshold() : _xml.MainModificationSettings.MaxMedSkillThreshold;

    internal static int MaxHpToHeal => _mcm != null ? _mcm.MaxHpToHeal() : _xml.MainModificationSettings.MaxHpToHeal;

    internal static bool ShowWhenHeroKillsAnotherHero => _mcm != null ? _mcm.ShowWhenHeroKillsAnotherHero() : _xml.MainModificationSettings.ShowWhenHeroKillsAnotherHero;

    internal static int MainHeroHealingMultiplier => _mcm != null ? _mcm.MainHeroHealingMultiplier() : _xml.MainModificationSettings.MainHeroHealingMultiplier;

    internal static int NpcHeroesHealingMultiplier => _mcm != null ? _mcm.NpcHeroesHealingMultiplier() : _xml.MainModificationSettings.NpcHeroesHealingMultiplier;

    internal static bool ShowHealingNextToHealthBar => _mcm != null ? _mcm.ShowHealingNextToHealthBar() : _xml.MainModificationSettings.ShowHealingNextToHealthBar;
    #endregion

    #region Medicine skill progression adjustments
    internal static bool AllHeroesReceiveMedicineExpWhenWounded => _mcm != null ? _mcm.AllHeroesReceiveMedicineExpWhenWounded() : _xml.MedicineSkillProgressionAdjustments.AllHeroesReceiveMedicineExpWhenWounded;

    internal static bool UseLearningRateModifier => _mcm != null ? _mcm.UseLearningRateModifier() : _xml.MedicineSkillProgressionAdjustments.UseLearningRateModifier;

    internal static int ExpPercentageDivisor => _mcm != null ? _mcm.ExpPercentageDivisor() : _xml.MedicineSkillProgressionAdjustments.ExpPercentageDivisor;

    internal static int MaxExpPercentPerHour => _mcm != null ? _mcm.MaxExpPercentPerHour() : _xml.MedicineSkillProgressionAdjustments.MaxExpPercentPerHour;
    #endregion

    #region Technical settings
    internal static bool LoggingEnabled => _mcm != null ? _mcm.LoggingEnabled() : _xml.TechnicalSettings.LoggingEnabled;
    #endregion

    private static XmlSerializer Serializer => _serializer ??= new XmlSerializer(typeof(ModConfiguration));

    // Called on every game start (campaign and custom battle).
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

            HokbomsLog.Warn("MCM is loaded but returned no settings for this mod. Using " + ModInfo.ConfigurationFileName + " instead.");
        }

        _xml = LoadFromFile();
    }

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
