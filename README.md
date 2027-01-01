# Healing On Kill Based On Medicine Skill

A mod for Mount & Blade II: Bannerlord. Heroes heal when they knock down an enemy. The higher their Medicine skill, the more health they get back. Wounded heroes also gain Medicine experience while they recover.

The mod saves nothing, so it can be added or removed anytime.

- **Download:** [Nexus Mods](https://www.nexusmods.com/mountandblade2bannerlord/mods/7574)
- **Game version:** 1.5.8
- **Required:** nothing
- **Optional:** [Mod Configuration Menu](https://www.nexusmods.com/mountandblade2bannerlord/mods/612), for changing the settings in game

## Features

All features are described on the [Nexus page](https://www.nexusmods.com/mountandblade2bannerlord/mods/7574).

## Building

Create a file `supported-game-versions.txt` one folder above this one, with the single line `v1.5.8`. Then:

```
dotnet build HealingOnKillBasedOnMedicineSkill.csproj -c Release
```

## License

MIT, see [LICENSE.txt](_Module/LICENSE.txt).
