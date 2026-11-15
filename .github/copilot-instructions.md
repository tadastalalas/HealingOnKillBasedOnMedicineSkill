HealingOnKillBasedOnMedicineSkill: workspace instructions. They override the global file.

- <Prefix>: HOKBOMS (Hokboms in type names). <Root> namespace and ModuleId: HealingOnKillBasedOnMedicineSkill.
- Logger: `Diagnostics\HokbomsLog.cs` (Debug / Warn / Error).
- No Harmony patches: no Patches\ folder, no PatchAll, no Lib.Harmony package, no Harmony entries in SubModule.xml.
- `Core\ModInfo.cs` holds the ModuleId, file and folder names and the module root path. Gameplay numbers: `Core\Balance.cs`.
- `ModSettings.Reload()` runs in `SubModule.OnGameStart` for every game type (campaign and custom battle).
  `SubModule.OnMissionBehaviorInitialize` adds the healing mission behavior to every mission; the hourly medicine XP behavior is campaign only.
- The mod saves nothing (SyncData is empty).
- Kept exception: the MCM Id stays "HealingOnKillBasedOnMedicineSkillSettings" with FormatType "json2". It is released; changing it resets players' settings.
- Kept exception: MCM property names stay as released (`MaxHPToHeal`, `MainHeroeHealingMultiplier`, `NPCHeroesHealingMultiplier`,
  `AllHeroesRecieveMedicineExpWhenWounded`); they are MCM save keys. ModConfiguration / ModSettings use the corrected names.
- Kept exception: existing text ids have 5 random characters after HOKBOMS_ (incl. `HOKBOMS_Mxph1` / `HOKBOMS_Mxph2`). Never rename them.
  New ids use 7 characters. English text typos in released strings ("koncks", "heroe's", "heroes's") are kept until fixed in all 13 files.
- Kept exception: class names `HealOnKillBasedOnMedicineSkill` and `GiveMedicineExpForWoundedHeroes` (the latter is the behavior save id).
