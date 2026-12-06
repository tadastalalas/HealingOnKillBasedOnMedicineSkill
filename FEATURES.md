# HealingOnKillBasedOnMedicineSkill — Features

| Feature | Gate | File |
|---|---|---|
| Heroes heal when they knock down or kill an enemy, scaled by Medicine skill (x2 vs heroes, x2 more on kill, horse kills credit the rider, enemies only) | setting:EnableHealingOnEnemyKill | `Missions\HealOnKillBasedOnMedicineSkill.cs`, `Core\Balance.cs` |
| Minimum healing of 1 HP | setting:EnableMinimumHealingOfOneHealth | `Missions\HealOnKillBasedOnMedicineSkill.cs` |
| Separate main hero / NPC hero healing multipliers | setting:MainHeroHealingMultiplier, NpcHeroesHealingMultiplier | `Missions\HealOnKillBasedOnMedicineSkill.cs` |
| Hero-vs-hero on-screen notification | setting:ShowWhenHeroKillsAnotherHero | `Missions\HealOnKillBasedOnMedicineSkill.cs`, `Core\Texts.cs` |
| "+X" next to the player's health bar (vanilla damage feed) when the player heals on kill | setting:ShowHealingNextToHealthBar | `UI\HealthBarHealFeed.cs`, `Missions\HealOnKillBasedOnMedicineSkill.cs` |
| Wounded heroes gain Medicine XP every hour while the game heals them (prisoners half, below the wounded limit only) | setting:AllHeroesReceiveMedicineExpWhenWounded | `Behaviors\GiveMedicineExpForWoundedHeroes.cs`, `Core\Balance.cs` |
| Medicine XP through the hero's learning rate | setting:UseLearningRateModifier | `Behaviors\GiveMedicineExpForWoundedHeroes.cs` |
| Hourly Medicine XP cap and divisor | setting:MaxExpPercentPerHour, ExpPercentageDivisor | `Behaviors\GiveMedicineExpForWoundedHeroes.cs` |
| Settings: MCM when loaded, otherwise ModConfiguration.xml | always | `Core\ModSettings.cs`, `Data\MCMSettings.cs`, `Data\ModConfiguration.cs`, `_Module\ModConfiguration.xml` |
| Log file (problems always, healing / XP debug lines only when enabled) | setting:LoggingEnabled | `Diagnostics\HokbomsLog.cs`, `Core\ModInfo.cs` |
| Localization (English + 12 languages) | — | `Core\Texts.cs`, `_Module\ModuleData\Languages\` |
