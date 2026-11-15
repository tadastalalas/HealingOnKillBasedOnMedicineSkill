using MCM.Abstractions.Base.Global;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace HealingOnKillBasedOnMedicineSkill
{
    public class GiveMedicineExpForWoundedHeroes : CampaignBehaviorBase
    {
        private static MCMSettings? fallback;
        private static MCMSettings Settings => AttributeGlobalSettings<MCMSettings>.Instance ?? (fallback ??= new MCMSettings());

        public override void RegisterEvents() => CampaignEvents.HourlyTickEvent.AddNonSerializedListener(this, OnHourlyTick);

        public override void SyncData(IDataStore dataStore) { }

        private void OnHourlyTick()
        {
            if (!Settings.AllHeroesRecieveMedicineExpWhenWounded)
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
                        GrantMedicineExpToHero(hero, 0.5f);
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

            int medSkillThreshold = Settings.MaxMedSkillThreshold;
            int retrievedCurrentMedSkill = hero.GetSkillValue(DefaultSkills.Medicine);

            if (retrievedCurrentMedSkill < 0)
                retrievedCurrentMedSkill = 0;

            int xpForOneMedLevel = Campaign.Current.Models.CharacterDevelopmentModel.GetXpAmountForSkillLevelChange(hero, DefaultSkills.Medicine, 1);

            if (retrievedCurrentMedSkill > medSkillThreshold)
                retrievedCurrentMedSkill = medSkillThreshold;

            if (retrievedCurrentMedSkill == 0)
                retrievedCurrentMedSkill = 1;

            float calculatedFloat = TaleWorlds.Library.MathF.Min(
                ((float)medSkillThreshold / retrievedCurrentMedSkill) / Settings.ExpPercentageDivisor,
                Settings.MaxExpPercentPerHour / 100f);
            float expToAdd = (xpForOneMedLevel * calculatedFloat) * expMultiplier;
            float percent = (expToAdd / xpForOneMedLevel) * 100;
            if (Settings.UseLearningRateModifier)
                hero.AddSkillXp(DefaultSkills.Medicine, expToAdd);
            else
                hero.HeroDeveloper.AddSkillXp(DefaultSkills.Medicine, expToAdd, false, true);
            if (Settings.ShowMedicineExperienceInformation)
                DisplayHeroGotMedicineExpMessage(hero, expToAdd, percent, retrievedCurrentMedSkill, xpForOneMedLevel);
        }

        private void DisplayHeroGotMedicineExpMessage(Hero hero, float expAmount, float percent, int currentMedSkill, int expNeededForFullMedLevel)
        {
            var message = new TextObject("{=HOKBOMS_Sa1Xq}{HERO} got Medicine skill experience: {MED_EXP} ({EXP_PERC} %)\nExperience needed in total: {MED_EXP_NEED}\nMedicine skill: {MED_SKILL}")
                .SetTextVariable("HERO", hero.Name)
                .SetTextVariable("MED_EXP", expAmount.ToString("F2"))
                .SetTextVariable("MED_SKILL", currentMedSkill)
                .SetTextVariable("MED_EXP_NEED", expNeededForFullMedLevel)
                .SetTextVariable("EXP_PERC", percent.ToString("F2"));
            InformationManager.DisplayMessage(new InformationMessage(message.ToString(), Colors.Gray));
        }
    }
}