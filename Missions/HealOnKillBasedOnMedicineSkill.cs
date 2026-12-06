using HealingOnKillBasedOnMedicineSkill.Core;
using HealingOnKillBasedOnMedicineSkill.Diagnostics;
using HealingOnKillBasedOnMedicineSkill.UI;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace HealingOnKillBasedOnMedicineSkill.Missions;

// HOKBOMS-FEATURE: Heroes heal when they knock down or kill an enemy, scaled by their Medicine skill | gate: setting:EnableHealingOnEnemyKill
public class HealOnKillBasedOnMedicineSkill : MissionBehavior
{
    public override MissionBehaviorType BehaviorType => MissionBehaviorType.Other;

    public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
    {
        base.OnAgentRemoved(affectedAgent, affectorAgent, agentState, blow);

        if (!ModSettings.EnableHealingOnEnemyKill)
            return;
        if (agentState != AgentState.Killed && agentState != AgentState.Unconscious)
            return;
        if (affectedAgent == null || affectorAgent == null || affectedAgent == affectorAgent)
            return;

        // Mount got the kill -> credit its rider.
        Agent? healer = affectorAgent.IsHero ? affectorAgent : affectorAgent.RiderAgent;
        if (healer == null || !healer.IsHero || healer.State != AgentState.Active || healer == affectedAgent)
            return;

        Team? healerTeam = healer.Team;
        Team? victimTeam = affectedAgent.Team ?? affectedAgent.RiderAgent?.Team;
        if (healerTeam == null || victimTeam == null || !healerTeam.IsEnemyOf(victimTeam))
            return;

        int maxHpToHeal = ModSettings.MaxHpToHeal;
        int currentMedSkill = GetMedicineSkillLevel(healer);
        float calculatedNumber = currentMedSkill / ((float)ModSettings.MaxMedSkillThreshold / maxHpToHeal);
        if (calculatedNumber > maxHpToHeal)
            calculatedNumber = maxHpToHeal;

        calculatedNumber *= healer.IsMainAgent ? ModSettings.MainHeroHealingMultiplier : ModSettings.NpcHeroesHealingMultiplier;

        int amountToHeal = TaleWorlds.Library.MathF.Round(calculatedNumber);
        if (ModSettings.EnableMinimumHealingOfOneHealth && amountToHeal < 1)
            amountToHeal = 1;
        if (affectedAgent.IsHero)
            amountToHeal *= Balance.HeroVictimHealingMultiplier;
        if (agentState == AgentState.Killed)
            amountToHeal *= Balance.KillHealingMultiplier;

        float healthBefore = healer.Health;
        healer.Health = TaleWorlds.Library.MathF.Min(healer.Health + amountToHeal, healer.HealthLimit);
        int healthGained = TaleWorlds.Library.MathF.Round(healer.Health - healthBefore);

        if (ModSettings.LoggingEnabled)
            HokbomsLog.Debug($"{healer.Name} knocked down {affectedAgent.Name}. +{amountToHeal} HP (+{healthGained} applied). Medicine skill: {currentMedSkill}. Float: {calculatedNumber:F2}");

        if (healer.IsMainAgent && healthGained > 0 && ModSettings.ShowHealingNextToHealthBar)
            HealthBarHealFeed.Show(Mission, healthGained);

        if (ModSettings.ShowWhenHeroKillsAnotherHero && affectedAgent.IsHero)
            MBInformationManager.AddQuickInformation(Texts.HeroKnockedDownHero(healer.Name, affectedAgent.Name, amountToHeal), Balance.NotificationDurationMs, null, null, Balance.NotificationSoundEvent);
    }

    private static int GetMedicineSkillLevel(Agent agent) =>
        agent?.Character != null && agent.Character.IsHero ? agent.Character.GetSkillValue(DefaultSkills.Medicine) : 0;
}