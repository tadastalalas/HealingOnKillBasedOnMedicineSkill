using System;

namespace HealingOnKillBasedOnMedicineSkill.Data;

// Shape of ModConfiguration.xml and the only place where defaults and ranges live (MCMSettings uses them too).
public class ModConfiguration
{
    public const bool EnableHealingOnEnemyKillDefault = true;
    public const bool EnableMinimumHealingOfOneHealthDefault = true;
    public const int MaxMedSkillThresholdDefault = 300;
    public const int MaxMedSkillThresholdMin = 50;
    public const int MaxMedSkillThresholdMax = 600;
    public const int MaxHpToHealDefault = 10;
    public const int MaxHpToHealMin = 1;
    public const int MaxHpToHealMax = 20;
    public const bool ShowWhenHeroKillsAnotherHeroDefault = true;
    public const int MainHeroHealingMultiplierDefault = 1;
    public const int MainHeroHealingMultiplierMin = 1;
    public const int MainHeroHealingMultiplierMax = 20;
    public const int NpcHeroesHealingMultiplierDefault = 2;
    public const int NpcHeroesHealingMultiplierMin = 1;
    public const int NpcHeroesHealingMultiplierMax = 20;
    public const bool ShowHealingNextToHealthBarDefault = true;
    public const bool AllHeroesReceiveMedicineExpWhenWoundedDefault = true;
    public const bool UseLearningRateModifierDefault = true;
    public const int ExpPercentageDivisorDefault = 200;
    public const int ExpPercentageDivisorMin = 20;
    public const int ExpPercentageDivisorMax = 400;
    public const int MaxExpPercentPerHourDefault = 10;
    public const int MaxExpPercentPerHourMin = 1;
    public const int MaxExpPercentPerHourMax = 100;
    public const bool LoggingEnabledDefault = false;

    public MainModificationSettingsSection MainModificationSettings { get; set; } = new();

    public MedicineSkillProgressionAdjustmentsSection MedicineSkillProgressionAdjustments { get; set; } = new();

    // Always the last section.
    public TechnicalSettingsSection TechnicalSettings { get; set; } = new();

    internal void Clamp()
    {
        MainModificationSettingsSection main = MainModificationSettings;
        main.MaxMedSkillThreshold = ClampInt(main.MaxMedSkillThreshold, MaxMedSkillThresholdMin, MaxMedSkillThresholdMax);
        main.MaxHpToHeal = ClampInt(main.MaxHpToHeal, MaxHpToHealMin, MaxHpToHealMax);
        main.MainHeroHealingMultiplier = ClampInt(main.MainHeroHealingMultiplier, MainHeroHealingMultiplierMin, MainHeroHealingMultiplierMax);
        main.NpcHeroesHealingMultiplier = ClampInt(main.NpcHeroesHealingMultiplier, NpcHeroesHealingMultiplierMin, NpcHeroesHealingMultiplierMax);

        MedicineSkillProgressionAdjustmentsSection medicine = MedicineSkillProgressionAdjustments;
        medicine.ExpPercentageDivisor = ClampInt(medicine.ExpPercentageDivisor, ExpPercentageDivisorMin, ExpPercentageDivisorMax);
        medicine.MaxExpPercentPerHour = ClampInt(medicine.MaxExpPercentPerHour, MaxExpPercentPerHourMin, MaxExpPercentPerHourMax);
    }

    private static int ClampInt(int value, int min, int max) => Math.Min(Math.Max(value, min), max);

    public class MainModificationSettingsSection
    {
        public bool EnableHealingOnEnemyKill { get; set; } = EnableHealingOnEnemyKillDefault;
        public bool EnableMinimumHealingOfOneHealth { get; set; } = EnableMinimumHealingOfOneHealthDefault;
        public int MaxMedSkillThreshold { get; set; } = MaxMedSkillThresholdDefault;
        public int MaxHpToHeal { get; set; } = MaxHpToHealDefault;
        public bool ShowWhenHeroKillsAnotherHero { get; set; } = ShowWhenHeroKillsAnotherHeroDefault;
        public int MainHeroHealingMultiplier { get; set; } = MainHeroHealingMultiplierDefault;
        public int NpcHeroesHealingMultiplier { get; set; } = NpcHeroesHealingMultiplierDefault;
        public bool ShowHealingNextToHealthBar { get; set; } = ShowHealingNextToHealthBarDefault;
    }

    public class MedicineSkillProgressionAdjustmentsSection
    {
        public bool AllHeroesReceiveMedicineExpWhenWounded { get; set; } = AllHeroesReceiveMedicineExpWhenWoundedDefault;
        public bool UseLearningRateModifier { get; set; } = UseLearningRateModifierDefault;
        public int ExpPercentageDivisor { get; set; } = ExpPercentageDivisorDefault;
        public int MaxExpPercentPerHour { get; set; } = MaxExpPercentPerHourDefault;
    }

    public class TechnicalSettingsSection
    {
        // Always the last entry.
        public bool LoggingEnabled { get; set; } = LoggingEnabledDefault;
    }
}
