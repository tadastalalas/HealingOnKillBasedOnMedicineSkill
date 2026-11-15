namespace HealingOnKillBasedOnMedicineSkill.Core;

// Gameplay numbers (not player settings). Values = the mod's released behavior.
internal static class Balance
{
    // Healing is multiplied by this when the knocked-down enemy is a hero.
    internal const int HeroVictimHealingMultiplier = 2;

    // Healing is multiplied by this again when the enemy is killed, not just knocked out.
    internal const int KillHealingMultiplier = 2;

    // Captive heroes get this share of the normal hourly medicine experience.
    internal const float PrisonerExpMultiplier = 0.5f;

    // "Maximum experience per hour (%)" and the logged percentage are on a 0-100 scale.
    internal const float PercentScale = 100f;

    // Extra time the hero-vs-hero notification stays visible, and its sound.
    internal const int NotificationDurationMs = 2000;
    internal const string NotificationSoundEvent = "event:/ui/notification/levelup";
}
