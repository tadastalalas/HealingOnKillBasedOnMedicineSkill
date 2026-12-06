using TaleWorlds.Localization;

namespace HealingOnKillBasedOnMedicineSkill.Core;

internal static class Texts
{
    #region Settings
    public static readonly TextObject ModName = new(Ids.ModName);
    #endregion

    #region Healing notification
    internal static TextObject HeroKnockedDownHero(string hero, string affectedAgent, int healAmount) =>
        new TextObject(Ids.HeroKnockedDownHero)
            .SetTextVariable("HERO", hero)
            .SetTextVariable("AFFECTED_AGENT", affectedAgent)
            .SetTextVariable("HEAL_AMOUNT", healAmount);

    internal static TextObject HealthBarHealAmount(int healAmount) =>
        new TextObject(Ids.HealthBarHealAmount).SetTextVariable("HEAL_AMOUNT", healAmount);
    #endregion

    internal static class Ids
    {
        #region Settings
        public const string ModName = "{=HOKBOMS_WxWoy}Healing On Kill Based On Medicine Skill";

        public const string GroupMain = "{=HOKBOMS_mfxHR}Main modification settings";
        public const string EnableHealingOnEnemyKill = "{=HOKBOMS_qwsYu}Healing on enemy killed";
        public const string EnableHealingOnEnemyKillHint = "{=HOKBOMS_YikUB}Enable/Disable this modification.{newline}Knocking down a hero heals x2; killing (not just knocking out) heals a further x2. [Default: Enabled]";
        public const string EnableMinimumHealingOfOneHealth = "{=HOKBOMS_AYLgG}Minimum healing of 1 health";
        public const string EnableMinimumHealingOfOneHealthHint = "{=HOKBOMS_2fbFj}Minimum healing of 1 health even if hero has too low medicine skill. [Default: Enabled]";
        public const string MaxMedSkillThreshold = "{=HOKBOMS_UkXap}Medicine skill threshold";
        public const string MaxMedSkillThresholdHint = "{=HOKBOMS_d0Tuf}Maximum medicine skill when healing stops increasing.{newline}At this skill level hero will be healed by 'Maximum healing amount' setting below. [Default: 300]";
        public const string MaxHpToHeal = "{=HOKBOMS_ccEcT}Maximum healing amount";
        public const string MaxHpToHealHint = "{=HOKBOMS_WvB9h}Base healing amount at 'Medicine skill threshold', before multipliers. Hero/NPC multipliers, knocking down a hero (x2) and an outright kill (x2) are applied on top and can exceed this. [Default: 10]";
        public const string ShowWhenHeroKillsAnotherHero = "{=HOKBOMS_9d2gl}Show hero vs hero on-screen notification";
        public const string ShowWhenHeroKillsAnotherHeroHint = "{=HOKBOMS_DnQYP}Shows on-screen notification when any hero koncks down another hero. [Default: Enabled]";
        public const string MainHeroHealingMultiplier = "{=HOKBOMS_5MPXR}Main heroe's healing multiplier";
        public const string MainHeroHealingMultiplierHint = "{=HOKBOMS_q46Oj}Main heroe's healing will be multiplied by this number. It multiplies calculated floating number while it is not rounded yet so when medicine skill is low the increase in healing will be not substantial. Overrides [Maximum healing amount] slider above. [Default: 1]";
        public const string NpcHeroesHealingMultiplier = "{=HOKBOMS_2DtDS}NPC heroes's healing multiplier";
        public const string NpcHeroesHealingMultiplierHint = "{=HOKBOMS_hoh62}NPC heroes's healing will be multiplied by this number. It multiplies calculated floating number while it is not rounded yet so when medicine skill is low the increase in healing will be not substantial. Overrides [Maximum healing amount] slider above. [Default: 2]";
        public const string ShowHealingNextToHealthBar = "{=HOKBOMS_Hb7qLx2}Show healing next to health bar";
        public const string ShowHealingNextToHealthBarHint = "{=HOKBOMS_Hb9wTn4}Shows how much health your hero recovers (+X) next to the health bar, where the game shows damage taken. [Default: Enabled]";

        public const string GroupMedicineProgression = "{=HOKBOMS_RTLLF}Medicine skill progression adjustments";
        public const string AllHeroesReceiveMedicineExpWhenWounded = "{=HOKBOMS_Lc0vb}Earn medicine experience when healing";
        public const string AllHeroesReceiveMedicineExpWhenWoundedHint = "{=HOKBOMS_3gKf6}Every alive hero in the game gets medicine skill experience when hero is healing from wounds after battle. [Default: Enabled]";
        public const string UseLearningRateModifier = "{=HOKBOMS_jqX8e}Use learning rate modifier";
        public const string UseLearningRateModifierHint = "{=HOKBOMS_bZ2sg}Calculated experience goes through the hero's learning rate (focus/attributes) and also grants character-level XP, as in vanilla. If disabled, learning rate and character-level XP are skipped; global XP multipliers still apply. [Default: Enabled]";
        public const string ExpPercentageDivisor = "{=HOKBOMS_73qfZ}Experience percentage divisor";
        public const string ExpPercentageDivisorHint = "{=HOKBOMS_QJk86}(Medicine skill threshold / Current hero's medicine skill) / Experience percentage divisor = Percentage to earn experience for hero's medicine skill. [Default: 200]";
        public const string MaxExpPercentPerHour = "{=HOKBOMS_Mxph1}Maximum experience per hour (%)";
        public const string MaxExpPercentPerHourHint = "{=HOKBOMS_Mxph2}Caps medicine experience earned per hour to this percentage of one skill level. Stops very low-skill heroes gaining several levels per hour. [Default: 10]";

        public const string GroupTechnical = "{=HOKBOMS_Tq7cR2x}Technical settings";
        public const string LoggingEnabled = "{=HOKBOMS_Lg4mWb9}Logging for debugging";
        public const string LoggingEnabledHint = "{=HOKBOMS_h8ZpK3v}Writes healing and medicine experience details to the log file in the mod's logs folder (English only). [Default: Disabled]";
        #endregion

        #region Healing notification
        public const string HeroKnockedDownHero = "{=HOKBOMS_93u1X}{HERO} knocked down {AFFECTED_AGENT}. Recovered {HEAL_AMOUNT} HP.";
        public const string HealthBarHealAmount = "{=HOKBOMS_Pz3kRv8}+{HEAL_AMOUNT}";
        #endregion
    }
}
