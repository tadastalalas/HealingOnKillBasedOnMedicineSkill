using HealingOnKillBasedOnMedicineSkill.Core;
using HealingOnKillBasedOnMedicineSkill.Data;
using MCM.Abstractions.Attributes;
using MCM.Abstractions.Attributes.v2;
using MCM.Abstractions.Base.Global;

namespace HealingOnKillBasedOnMedicineSkill.Mcm;

// Compiled into HealingOnKillBasedOnMedicineSkill.MCM.dll (Mcm.targets), which is loaded only when MCM is active. MCM types belong only in this folder.
// Property names are released MCM save keys (incl. "MaxHPToHeal", "MainHeroe…", "NPCHeroes…", "…Recieve…"): never rename them.
internal class MCMSettings : AttributeGlobalSettings<MCMSettings>
{
    // Released Id: changing it resets every player's saved settings.
    private const string SettingsId = "HealingOnKillBasedOnMedicineSkillSettings";
    private const string SaveFormat = "json2";
    private const string WholeNumberFormat = "0";

    public override string Id => SettingsId;

    public override string DisplayName => Texts.ModName.ToString();

    public override string FolderName => ModInfo.ModuleId;

    public override string FormatType => SaveFormat;

    [SettingPropertyBool(Texts.Ids.EnableHealingOnEnemyKill, Order = 0, RequireRestart = false, HintText = Texts.Ids.EnableHealingOnEnemyKillHint)]
    [SettingPropertyGroup(Texts.Ids.GroupMain, GroupOrder = 0)]
    public bool EnableHealingOnEnemyKill { get; set; } = ModConfiguration.EnableHealingOnEnemyKillDefault;

    [SettingPropertyBool(Texts.Ids.EnableMinimumHealingOfOneHealth, Order = 1, RequireRestart = false, HintText = Texts.Ids.EnableMinimumHealingOfOneHealthHint)]
    [SettingPropertyGroup(Texts.Ids.GroupMain, GroupOrder = 0)]
    public bool EnableMinimumHealingOfOneHealth { get; set; } = ModConfiguration.EnableMinimumHealingOfOneHealthDefault;

    [SettingPropertyInteger(Texts.Ids.MaxMedSkillThreshold, ModConfiguration.MaxMedSkillThresholdMin, ModConfiguration.MaxMedSkillThresholdMax, WholeNumberFormat, Order = 2, RequireRestart = false, HintText = Texts.Ids.MaxMedSkillThresholdHint)]
    [SettingPropertyGroup(Texts.Ids.GroupMain, GroupOrder = 0)]
    public int MaxMedSkillThreshold { get; set; } = ModConfiguration.MaxMedSkillThresholdDefault;

    [SettingPropertyInteger(Texts.Ids.MaxHpToHeal, ModConfiguration.MaxHpToHealMin, ModConfiguration.MaxHpToHealMax, WholeNumberFormat, Order = 3, RequireRestart = false, HintText = Texts.Ids.MaxHpToHealHint)]
    [SettingPropertyGroup(Texts.Ids.GroupMain, GroupOrder = 0)]
    public int MaxHPToHeal { get; set; } = ModConfiguration.MaxHpToHealDefault;

    [SettingPropertyBool(Texts.Ids.ShowWhenHeroKillsAnotherHero, Order = 4, RequireRestart = false, HintText = Texts.Ids.ShowWhenHeroKillsAnotherHeroHint)]
    [SettingPropertyGroup(Texts.Ids.GroupMain, GroupOrder = 0)]
    public bool ShowWhenHeroKillsAnotherHero { get; set; } = ModConfiguration.ShowWhenHeroKillsAnotherHeroDefault;

    [SettingPropertyInteger(Texts.Ids.MainHeroHealingMultiplier, ModConfiguration.MainHeroHealingMultiplierMin, ModConfiguration.MainHeroHealingMultiplierMax, WholeNumberFormat, Order = 5, RequireRestart = false, HintText = Texts.Ids.MainHeroHealingMultiplierHint)]
    [SettingPropertyGroup(Texts.Ids.GroupMain, GroupOrder = 0)]
    public int MainHeroeHealingMultiplier { get; set; } = ModConfiguration.MainHeroHealingMultiplierDefault;

    [SettingPropertyInteger(Texts.Ids.NpcHeroesHealingMultiplier, ModConfiguration.NpcHeroesHealingMultiplierMin, ModConfiguration.NpcHeroesHealingMultiplierMax, WholeNumberFormat, Order = 6, RequireRestart = false, HintText = Texts.Ids.NpcHeroesHealingMultiplierHint)]
    [SettingPropertyGroup(Texts.Ids.GroupMain, GroupOrder = 0)]
    public int NPCHeroesHealingMultiplier { get; set; } = ModConfiguration.NpcHeroesHealingMultiplierDefault;

    [SettingPropertyBool(Texts.Ids.ShowHealingNextToHealthBar, Order = 7, RequireRestart = false, HintText = Texts.Ids.ShowHealingNextToHealthBarHint)]
    [SettingPropertyGroup(Texts.Ids.GroupMain, GroupOrder = 0)]
    public bool ShowHealingNextToHealthBar { get; set; } = ModConfiguration.ShowHealingNextToHealthBarDefault;

    [SettingPropertyBool(Texts.Ids.AllHeroesReceiveMedicineExpWhenWounded, Order = 0, RequireRestart = false, HintText = Texts.Ids.AllHeroesReceiveMedicineExpWhenWoundedHint)]
    [SettingPropertyGroup(Texts.Ids.GroupMedicineProgression, GroupOrder = 1)]
    public bool AllHeroesRecieveMedicineExpWhenWounded { get; set; } = ModConfiguration.AllHeroesReceiveMedicineExpWhenWoundedDefault;

    [SettingPropertyBool(Texts.Ids.UseLearningRateModifier, Order = 1, RequireRestart = false, HintText = Texts.Ids.UseLearningRateModifierHint)]
    [SettingPropertyGroup(Texts.Ids.GroupMedicineProgression, GroupOrder = 1)]
    public bool UseLearningRateModifier { get; set; } = ModConfiguration.UseLearningRateModifierDefault;

    [SettingPropertyInteger(Texts.Ids.ExpPercentageDivisor, ModConfiguration.ExpPercentageDivisorMin, ModConfiguration.ExpPercentageDivisorMax, WholeNumberFormat, Order = 2, RequireRestart = false, HintText = Texts.Ids.ExpPercentageDivisorHint)]
    [SettingPropertyGroup(Texts.Ids.GroupMedicineProgression, GroupOrder = 1)]
    public int ExpPercentageDivisor { get; set; } = ModConfiguration.ExpPercentageDivisorDefault;

    [SettingPropertyInteger(Texts.Ids.MaxExpPercentPerHour, ModConfiguration.MaxExpPercentPerHourMin, ModConfiguration.MaxExpPercentPerHourMax, WholeNumberFormat, Order = 3, RequireRestart = false, HintText = Texts.Ids.MaxExpPercentPerHourHint)]
    [SettingPropertyGroup(Texts.Ids.GroupMedicineProgression, GroupOrder = 1)]
    public int MaxExpPercentPerHour { get; set; } = ModConfiguration.MaxExpPercentPerHourDefault;

    // "Technical settings" is always the last group and "Logging for debugging" its last entry.
    [SettingPropertyBool(Texts.Ids.LoggingEnabled, Order = 0, RequireRestart = false, HintText = Texts.Ids.LoggingEnabledHint)]
    [SettingPropertyGroup(Texts.Ids.GroupTechnical, GroupOrder = 2)]
    public bool LoggingEnabled { get; set; } = ModConfiguration.LoggingEnabledDefault;
}