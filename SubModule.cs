using HealingOnKillBasedOnMedicineSkill.Behaviors;
using HealingOnKillBasedOnMedicineSkill.Core;
using HealingOnKillBasedOnMedicineSkill.Missions;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace HealingOnKillBasedOnMedicineSkill;

public class SubModule : MBSubModuleBase
{
    protected override void OnSubModuleLoad()
    {
        base.OnSubModuleLoad();
        McmBridge.Load();
    }

    // Any game type (campaign, custom battle): healing on kill works in every battle.
    protected override void OnGameStart(Game game, IGameStarter gameStarterObject)
    {
        base.OnGameStart(game, gameStarterObject);
        ModSettings.Reload();
        if (Campaign.Current is not Campaign { GameMode: CampaignGameMode.Campaign }) return;
        CampaignGameStarter campaignGameStarter = (CampaignGameStarter)gameStarterObject;
        campaignGameStarter.AddBehavior(new GiveMedicineExpForWoundedHeroes());
    }

    public override void OnMissionBehaviorInitialize(Mission mission)
    {
        base.OnMissionBehaviorInitialize(mission);
        mission.AddMissionBehavior(new HealOnKillBasedOnMedicineSkill());
    }
}