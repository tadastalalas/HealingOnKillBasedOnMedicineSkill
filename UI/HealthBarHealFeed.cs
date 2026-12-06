using HealingOnKillBasedOnMedicineSkill.Core;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.GauntletUI.Mission;
using TaleWorlds.MountAndBlade.ViewModelCollection.HUD.DamageFeed;

namespace HealingOnKillBasedOnMedicineSkill.UI;

// HOKBOMS-FEATURE: "+X" next to the player's health bar when the player heals on kill | gate: setting:ShowHealingNextToHealthBar
// Vanilla fills this "-X" feed only from the combat log (hits), never from health changes, so heals are added here.
internal static class HealthBarHealFeed
{
    internal static void Show(Mission mission, int healedAmount)
    {
        MissionAgentDamageFeedVM? feed = mission.GetMissionBehavior<MissionGauntletAgentStatus>()?.DataSource?.TakenDamageFeed;
        if (feed == null) return;

        feed.FeedList.Add(new MissionAgentDamageFeedItemVM(Texts.HealthBarHealAmount(healedAmount).ToString(), item => feed.FeedList.Remove(item)));
    }
}
