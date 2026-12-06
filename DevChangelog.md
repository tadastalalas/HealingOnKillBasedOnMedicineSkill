# HealingOnKillBasedOnMedicineSkill — Developer changelog

## HOKBOMS v1.5.7.2

- New `UI\HealthBarHealFeed.cs`: adds a "+X" item to the vanilla taken-damage feed next to the player health bar.
  - Vanilla fills that feed only from `CombatLogManager.OnGenerateCombatLog` -> `MissionAgentStatusVM.OnMainAgentHit` -> `TakenDamageFeed.OnMainAgentHit`; setting `Agent.Health` never reaches it.
  - Path: `Mission.GetMissionBehavior<MissionGauntletAgentStatus>()?.DataSource?.TakenDamageFeed.FeedList.Add(new MissionAgentDamageFeedItemVM(text, item => FeedList.Remove(item)))`. Null (no HUD / replaced HUD) -> skipped. Same in 1.4.8 and 1.5.7, no `#if`.
  - Uses the vanilla damage-feed brush (same color as "-X").
- `Missions\HealOnKillBasedOnMedicineSkill.cs`: shows the actually gained HP (after `HealthLimit` clamp), only for `IsMainAgent` and gain > 0. Debug log line now also logs the applied amount.
- New setting `ShowHealingNextToHealthBar` (default true): `ModConfiguration` const + section property, `MCMSettings` (GroupMain, Order 7), `ModSettings` + NoInlining MCM accessor, `_Module\ModConfiguration.xml`.
- New texts `HOKBOMS_Hb7qLx2`, `HOKBOMS_Hb9wTn4`, `HOKBOMS_Pz3kRv8` ("+{HEAL_AMOUNT}") in `Core\Texts.cs` and all 13 language files (after `HOKBOMS_hoh62`).
- Save compatibility: none (no saved data). Existing MCM json2 profiles get the new key with its default.
- Test: player with Medicine > 0, damaged, knocks down an enemy -> "+X" next to the health bar; at full health -> nothing; setting off -> nothing; companion heals -> nothing.

## HOKBOMS v1.5.7.1

- `UseLearningRateModifier` default false -> true, so medicine XP follows vanilla (learning rate, learning limit, character-level XP).
  - `Data\ModConfiguration.cs` `UseLearningRateModifierDefault`, `_Module\ModConfiguration.xml`, hint `HOKBOMS_bZ2sg` "[Default: Enabled]" in `Core\Texts.cs` and all 13 language files, `NexusDescription.txt`.
  - Existing MCM json2 settings keep their saved value; only new MCM installs and the XML fallback get the new default.
  - Balance note: `ExpPercentageDivisor` 200 was tuned with the modifier off; with it on, low-focus heroes gain less and AI heroes also gain character-level XP every hour.
- Save compatibility: none (no saved data).
- Test: new MCM profile and XML-only; in a campaign, a wounded companion with 0 and 5 Medicine focus gets different hourly XP (`LoggingEnabled`) and some character-level XP.

## HOKBOMS v1.5.7.0

- Migrated the mod to the multi-version standard (one code base, one DLL per game version, Bannerlord.ModuleLoader).
  - csproj: `Bannerlord.BuildResourcesLite.Sdk` 1.2.3.41, netstandard2.0, `AssemblyName $(ModuleId).v$(GameVersion)`, `BuildForWindowsStore`, `v<ver>` define.
  - Removed `TargetFrameworks net472;net6`, Platforms, LangVersion, Nullable, `CopyLocalLockFileAssemblies`, `GameFolder`/`GameBinariesFolder`, all game HintPath references (incl. `MCMv5.dll`, StoryMode, CustomBattle, BirthAndDeath), packages Nullable, IsExternalInit, Bannerlord.BuildResources.
  - Removed Lib.Harmony 2.4.2, Harmony.Extensions and BUTR.Harmony.Analyzer: the mod has no Harmony patches.
  - Added Bannerlord.ModuleLoader.Injector 1.0.1.50 and Bannerlord.MCM 5.12.3 (compile only; same version SubModule.xml required before).
  - ModuleName `$(MSBuildProjectName)` -> "Healing On Kill Based On Medicine Skill". Version 1.3.0 -> 1.5.7.0 (VERSION rule).
  - `_Module\SubModule.xml`: single "Bannerlord Module Loader" submodule; MCM moved from DependedModules (v5.12.3) to optional LoadBeforeThis metadata (`v$mcmversion$`); StoryMode dependency removed (unused); Native/SandBoxCore/Sandbox metadata entries removed.
- Moved files to the standard layout; namespaces file-scoped.
  - `HealOnKillBasedOnMedicineSkill.cs` -> `Missions\HealOnKillBasedOnMedicineSkill.cs` (namespace `HealingOnKillBasedOnMedicineSkill.Missions`).
  - `GiveMedicineExpForWoundedHeroes.cs` -> `Behaviors\GiveMedicineExpForWoundedHeroes.cs`. Class name kept: `CampaignBehaviorBase.StringId = GetType().Name` (checked in 1.5.7 source).
  - `MCMSettings.cs` -> `Data\MCMSettings.cs`.
  - `SubModule`: `ModSettings.Reload()` in `OnGameStart` for every game type (custom battle uses the mission behavior too); campaign behavior still added only in campaign mode.
- Literals moved to `Core\Balance.cs`: `HeroVictimHealingMultiplier` 2, `KillHealingMultiplier` 2, `PrisonerExpMultiplier` 0.5f, `PercentScale` 100f, `NotificationDurationMs` 2000, `NotificationSoundEvent` "event:/ui/notification/levelup".
- Settings: MCM optional.
  - New `Core\ModSettings.cs` (only settings access; MCM read live in NoInlining methods, XML cached).
  - New `Data\ModConfiguration.cs` (defaults/ranges as consts; sections `MainModificationSettings`, `MedicineSkillProgressionAdjustments`, `TechnicalSettings` = MCM groups) + `_Module\ModConfiguration.xml`.
  - XML / `ModSettings` names fix typos and casing: `MaxHpToHeal`, `MainHeroHealingMultiplier`, `NpcHeroesHealingMultiplier`, `AllHeroesReceiveMedicineExpWhenWounded`.
  - `MCMSettings`: Id "HealingOnKillBasedOnMedicineSkillSettings", FolderName, FormatType json2 and property names kept (`MaxHPToHeal`, `MainHeroeHealingMultiplier`, `NPCHeroesHealingMultiplier`, `AllHeroesRecieveMedicineExpWhenWounded` are MCM save keys).
  - Removed the "MCM Instance null -> new MCMSettings()" fallback in both behaviors.
  - Removed MCM group "Debug settings" (`ShowDetailedInformation`, `ShowMedicineExperienceInformation`). New `LoggingEnabled` in group "Technical settings" (GroupOrder 2) replaces both.
- Logging: new `Diagnostics\HokbomsLog.cs` (`Modules\HealingOnKillBasedOnMedicineSkill\logs\HealingOnKillBasedOnMedicineSkill_<date>.log`).
  - Debug lines (only with `LoggingEnabled`): healing per knockdown (hero, victim, HP, medicine skill, float) and hourly medicine XP per hero (XP, % of a level, XP per level, skill). Same values the old on-screen messages showed.
  - Warnings: `ModConfiguration.xml` missing / broken / unwritable, MCM loaded without settings.
- Texts: all strings in `Core\Texts.cs`; notification via factory `Texts.HeroKnockedDownHero`.
  - New ids (all 13 files): `HOKBOMS_Tq7cR2x` / `HOKBOMS_Lg4mWb9` / `HOKBOMS_h8ZpK3v` (Technical settings, Logging for debugging + hint).
  - Removed from all 13 files: debug texts `HOKBOMS_1ccm4`, `HOKBOMS_Sa1Xq`, `HOKBOMS_q6hG1`, `HOKBOMS_rZdVS`, `HOKBOMS_O9bNV`, `HOKBOMS_h6J6P`, `HOKBOMS_1aRZ3`; empty reserve rows `HOKBOMS_TvJuP`, `5ReZh`, `4XArl`, `xTwCq`, `OaIs1`, `xhfdH`, `rZPFr`, `eM5Cd`, `BnvfI`.
  - `\n` -> `{newline}` in `HOKBOMS_YikUB` and `HOKBOMS_d0Tuf` (all 13 files and code).
- 1.5.7 check (BannerlordSource1.5.7), no `#if` needed:
  - `MissionBehavior.OnAgentRemoved(Agent, Agent, AgentState, KillingBlow)`, `Agent.RiderAgent/Team/Health/HealthLimit/IsMainAgent/Name` (string), `Team.IsEnemyOf`, `BasicCharacterObject.GetSkillValue`.
  - `MBInformationManager.AddQuickInformation(TextObject, int, BasicCharacterObject, Equipment, string)`.
  - `CampaignEvents.HourlyTickEvent`, `AgeModel.HeroComesOfAge`, `Hero.AllAliveHeroes`, `Hero.IsHealthFull/WoundedHealthLimit/PartyBelongedToAsPrisoner/HeroState`, `PartyBase.HealingRateForMemberHeroes/MapEvent`, `Clan.IsBanditFaction`.
  - `CharacterDevelopmentModel.GetXpAmountForSkillLevelChange(Hero, SkillObject, int)`, `Hero.AddSkillXp(SkillObject, float)`, `HeroDeveloper.AddSkillXp(SkillObject, float, bool, bool)`.
- Save compatibility: none. Behavior StringId "GiveMedicineExpForWoundedHeroes" unchanged; SyncData empty.
- Test: with and without MCM; campaign and custom battle; knockdown/kill healing, hero-vs-hero notification, hourly medicine XP; `LoggingEnabled` log lines; delete / break `ModConfiguration.xml`; `Build-AllVersions.ps1` for 1.5.7, 1.4.8, 1.4.7.
