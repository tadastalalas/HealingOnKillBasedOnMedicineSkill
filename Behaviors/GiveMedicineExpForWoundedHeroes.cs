using HealingOnKillBasedOnMedicineSkill.Core;
using HealingOnKillBasedOnMedicineSkill.Diagnostics;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace HealingOnKillBasedOnMedicineSkill.Behaviors;

// HOKBOMS-FEATURE: Wounded heroes gain Medicine experience every hour while the game heals them | gate: setting:AllHeroesReceiveMedicineExpWhenWounded
// The class name is the behavior's save id (CampaignBehaviorBase.StringId = GetType().Name): never rename it.
public class GiveMedicineExpForWoundedHeroes : CampaignBehaviorBase
{
    public override void RegisterEvents() => CampaignEvents.HourlyTickEvent.AddNonSerializedListener(this, OnHourlyTick);

    // Saves nothing.
    public override void SyncData(IDataStore dataStore) { }

    private void OnHourlyTick()
    {
        if (!ModSettings.AllHeroesReceiveMedicineExpWhenWounded)
            return;

        int comesOfAge = Campaign.Current.Models.AgeModel.HeroComesOfAge;
        MBReadOnlyList<Hero> heroes = Hero.AllAliveHeroes;
        for (int i = 0; i < heroes.Count; i++)
        {
            Hero hero = heroes[i];
            if (hero.Age < comesOfAge || hero.IsHealthFull())
                continue;

            PartyBase? prisonerOf = hero.PartyBelongedToAsPrisoner;
            MobileParty? party = hero.PartyBelongedTo;

            if (prisonerOf != null)
            {
                // Vanilla heals captives only up to WoundedHealthLimit.
                if (hero.HitPoints < hero.WoundedHealthLimit && prisonerOf.MapEvent == null)
                    GrantMedicineExpToHero(hero, Balance.PrisonerExpMultiplier);
            }
            else if (party != null)
            {
                if (party.Party.MapEvent == null && party.Party.HealingRateForMemberHeroes > 0f)
                    GrantMedicineExpToHero(hero);
            }
            else if (hero.Clan != null && !hero.Clan.IsBanditFaction
                                       && hero.HeroState != Hero.CharacterStates.NotSpawned
                                       && hero.HeroState != Hero.CharacterStates.Disabled)
            {
                GrantMedicineExpToHero(hero);
            }
        }
    }

    private void GrantMedicineExpToHero(Hero hero, float expMultiplier = 1.0f)
    {
        if (hero == null || Campaign.Current?.Models?.CharacterDevelopmentModel == null)
            return;

        int medSkillThreshold = ModSettings.MaxMedSkillThreshold;
        int retrievedCurrentMedSkill = hero.GetSkillValue(DefaultSkills.Medicine);

        if (retrievedCurrentMedSkill < 0)
            retrievedCurrentMedSkill = 0;

        int xpForOneMedLevel = Campaign.Current.Models.CharacterDevelopmentModel.GetXpAmountForSkillLevelChange(hero, DefaultSkills.Medicine, 1);

        if (retrievedCurrentMedSkill > medSkillThreshold)
            retrievedCurrentMedSkill = medSkillThreshold;

        if (retrievedCurrentMedSkill == 0)
            retrievedCurrentMedSkill = 1;

        float calculatedFloat = TaleWorlds.Library.MathF.Min(
            ((float)medSkillThreshold / retrievedCurrentMedSkill) / ModSettings.ExpPercentageDivisor,
            ModSettings.MaxExpPercentPerHour / Balance.PercentScale);
        float expToAdd = (xpForOneMedLevel * calculatedFloat) * expMultiplier;
        if (ModSettings.UseLearningRateModifier)
            hero.AddSkillXp(DefaultSkills.Medicine, expToAdd);
        else
            hero.HeroDeveloper.AddSkillXp(DefaultSkills.Medicine, expToAdd, false, true);

        if (ModSettings.LoggingEnabled)
        {
            float percent = (expToAdd / xpForOneMedLevel) * Balance.PercentScale;
            HokbomsLog.Debug($"{hero.Name} got Medicine skill experience: {expToAdd:F2} ({percent:F2} %). Experience needed in total: {xpForOneMedLevel}. Medicine skill: {retrievedCurrentMedSkill}");
        }
    }
}