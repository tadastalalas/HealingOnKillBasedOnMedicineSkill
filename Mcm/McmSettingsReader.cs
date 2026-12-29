using HealingOnKillBasedOnMedicineSkill.Core;
using HealingOnKillBasedOnMedicineSkill.Data;

namespace HealingOnKillBasedOnMedicineSkill.Mcm;

// Created by McmBridge.Load. Reads the live values, players change them in the middle of a game.
internal sealed class McmSettingsReader : McmBridge
{
    internal override bool HasSettings() => MCMSettings.Instance != null;

    internal override bool EnableHealingOnEnemyKill() => MCMSettings.Instance?.EnableHealingOnEnemyKill ?? ModConfiguration.EnableHealingOnEnemyKillDefault;

    internal override bool EnableMinimumHealingOfOneHealth() => MCMSettings.Instance?.EnableMinimumHealingOfOneHealth ?? ModConfiguration.EnableMinimumHealingOfOneHealthDefault;

    internal override int MaxMedSkillThreshold() => MCMSettings.Instance?.MaxMedSkillThreshold ?? ModConfiguration.MaxMedSkillThresholdDefault;

    internal override int MaxHpToHeal() => MCMSettings.Instance?.MaxHPToHeal ?? ModConfiguration.MaxHpToHealDefault;

    internal override bool ShowWhenHeroKillsAnotherHero() => MCMSettings.Instance?.ShowWhenHeroKillsAnotherHero ?? ModConfiguration.ShowWhenHeroKillsAnotherHeroDefault;

    internal override int MainHeroHealingMultiplier() => MCMSettings.Instance?.MainHeroeHealingMultiplier ?? ModConfiguration.MainHeroHealingMultiplierDefault;

    internal override int NpcHeroesHealingMultiplier() => MCMSettings.Instance?.NPCHeroesHealingMultiplier ?? ModConfiguration.NpcHeroesHealingMultiplierDefault;

    internal override bool ShowHealingNextToHealthBar() => MCMSettings.Instance?.ShowHealingNextToHealthBar ?? ModConfiguration.ShowHealingNextToHealthBarDefault;

    internal override bool AllHeroesReceiveMedicineExpWhenWounded() => MCMSettings.Instance?.AllHeroesRecieveMedicineExpWhenWounded ?? ModConfiguration.AllHeroesReceiveMedicineExpWhenWoundedDefault;

    internal override bool UseLearningRateModifier() => MCMSettings.Instance?.UseLearningRateModifier ?? ModConfiguration.UseLearningRateModifierDefault;

    internal override int ExpPercentageDivisor() => MCMSettings.Instance?.ExpPercentageDivisor ?? ModConfiguration.ExpPercentageDivisorDefault;

    internal override int MaxExpPercentPerHour() => MCMSettings.Instance?.MaxExpPercentPerHour ?? ModConfiguration.MaxExpPercentPerHourDefault;

    internal override bool LoggingEnabled() => MCMSettings.Instance?.LoggingEnabled ?? ModConfiguration.LoggingEnabledDefault;
}
