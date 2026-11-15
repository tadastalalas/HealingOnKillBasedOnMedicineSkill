using MCM.Abstractions.Base.Global;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace HealingOnKillBasedOnMedicineSkill
{
    public class HealOnKillBasedOnMedicineSkill : MissionBehavior
    {
        public override MissionBehaviorType BehaviorType => MissionBehaviorType.Other;

        private static MCMSettings? fallback;
        private static MCMSettings Settings => AttributeGlobalSettings<MCMSettings>.Instance ?? (fallback ??= new MCMSettings());
        
        public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
        {
            base.OnAgentRemoved(affectedAgent, affectorAgent, agentState, blow);

            if (!Settings.EnableHealingOnEnemyKill)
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

            int maxHPToHeal = Settings.MaxHPToHeal;
            int currentMedSkill = GetMedicineSkillLevel(healer);
            float calculatedNumber = currentMedSkill / ((float)Settings.MaxMedSkillThreshold / maxHPToHeal);
            if (calculatedNumber > maxHPToHeal)
                calculatedNumber = maxHPToHeal;

            calculatedNumber *= healer.IsMainAgent ? Settings.MainHeroeHealingMultiplier : Settings.NPCHeroesHealingMultiplier;

            int amountToHeal = TaleWorlds.Library.MathF.Round(calculatedNumber);
            if (Settings.EnableMinimumHealingOfOneHealth && amountToHeal < 1)
                amountToHeal = 1;
            if (affectedAgent.IsHero)
                amountToHeal *= 2;
            if (agentState == AgentState.Killed)
                amountToHeal *= 2;

            healer.Health = TaleWorlds.Library.MathF.Min(healer.Health + amountToHeal, healer.HealthLimit);

            if (Settings.ShowDetailedInformation)
                DisplayDetailedInformationMessage(healer, amountToHeal, currentMedSkill, calculatedNumber, affectedAgent);

            if (Settings.ShowWhenHeroKillsAnotherHero && affectedAgent.IsHero)
            {
                TextObject message = new TextObject("{=HOKBOMS_93u1X}{HERO} knocked down {AFFECTED_AGENT}. Recovered {HEAL_AMOUNT} HP.")
                    .SetTextVariable("HERO", healer.Name)
                    .SetTextVariable("AFFECTED_AGENT", affectedAgent.Name)
                    .SetTextVariable("HEAL_AMOUNT", amountToHeal);
                MBInformationManager.AddQuickInformation(message, 2000, null, null, "event:/ui/notification/levelup");
            }
        }

        private void DisplayDetailedInformationMessage(Agent agent, int amountToHeal, float currentMedSkill, float calculatedNumber, Agent affectedAgent)
        {
            var message = new TextObject("{=HOKBOMS_1ccm4}{HERO} knocked down {AFFECTED_AGENT}. + {HEAL_AMOUNT} HP.\nMedicine skill: {MED_SKILL}. Float: {CALC_HEAL}")
                .SetTextVariable("HERO", agent.Name)
                .SetTextVariable("AFFECTED_AGENT", affectedAgent.Name)
                .SetTextVariable("HEAL_AMOUNT", amountToHeal)
                .SetTextVariable("MED_SKILL", currentMedSkill)
                .SetTextVariable("CALC_HEAL", calculatedNumber.ToString("F2"));
            InformationManager.DisplayMessage(new InformationMessage(message.ToString(), Colors.Red));
        }

        private static int GetMedicineSkillLevel(Agent agent)
        {
            if (agent != null && agent.Character != null && agent.Character.IsHero)
                return agent.Character.GetSkillValue(DefaultSkills.Medicine);
            return 0;
        }
    }
}