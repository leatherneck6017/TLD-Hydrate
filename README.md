# Hydrate!

[![Total Downloads](https://img.shields.io/github/downloads/leatherneck6017/TLD-Hydrate/total.svg?label=total%20downloads)](https://github.com/leatherneck6017/TLD-Hydrate/releases)
[![Latest Downloads](https://img.shields.io/github/downloads/leatherneck6017/TLD-Hydrate/latest/total.svg?label=latest%20downloads)](https://github.com/leatherneck6017/TLD-Hydrate/releases/latest)

<img width="960" height="540" alt="Hydrate!" src="imgs/Hydrate-thumbnail.png" />

Hydrate! adds a DRINK WATER hotkey, plus a yellow line at the top of the screen after you drink that shows how much potable water is still in your pack, like `POTABLE WATER LEFT: 1.25 L`. Units follow the game's liters/gallons formatting, the same way the DRANK amount does, and the line fades out on its own after a few seconds.

The line shows up after any water drink: potable or non-potable, from your inventory, the radial, a bottle, or a pot. The number is always how much potable water you have left. There's an optional setting if you'd also like to see non-potable remaining. It's drawn in front of other HUD mods such as Froz's HUD, and it uses the same game font as the DRANK banner.

The DRINK WATER hotkey is unbound by default. It isn't a vanilla keybind; ExtraHotkeysReborn added one, and this does the same thing: drink potable water from your pack, in the amount vanilla would give you from inventory. If the key you pick is already used by the game or by ExtraHotkeysReborn's Drink Water bind, Hydrate! writes a warning to the log and briefly shows `DRINK KEY ALREADY BOUND` on the HUD.

## Features

- Optional DRINK WATER hotkey (default unbound) to drink potable water from your pack.
- After you drink, a yellow line at the top center of the screen shows how much potable water is left, like `POTABLE WATER LEFT: 1.25 L`.
- Uses the game's own volume formatting and the same font as the DRANK banner.
- Appears after drinking potable or non-potable water, and fades out on its own after a few seconds.
- Optionally adds a second line, `NON-POTABLE WATER LEFT: 0.50 L`, if you turn that on.
- Warns in the log, and with a short HUD message, if the drink key is already bound in the game or in ExtraHotkeysReborn.
- Stays visible with Froz's HUD turned on.

## Requirements

- The Long Dark (tested on v2.61)
- MelonLoader 0.7.2
- [ModSettings](https://github.com/DigitalzombieTLD/ModSettings)

## Installation

1. Download the latest release and extract it.
2. Copy the `Hydrate` folder into your game's `Mods` folder (for example, `E:\SteamLibrary\steamapps\common\TheLongDark\Mods`), so it looks like this:

   ```
   TheLongDark
   └── Mods
       └── Hydrate
           ├── Hydrate.dll
           └── manifest.json
   ```

   MelonLoader only loads a mod in a subfolder when `manifest.json` is next to the DLL, so keep both files together.
3. Make sure ModSettings is installed too.
4. Launch the game and set your options under OPTIONS > MOD SETTINGS > HYDRATE!.

## Settings

Open OPTIONS > MOD SETTINGS > HYDRATE!. Settings are saved in `Mods/Hydrate/Hydrate.json`.

- SHOW REMAINING WATER (default on): shows the remaining-water line at the top center of the screen after you drink. Turn it off to hide the label without uninstalling the mod.
- SHOW NON-POTABLE WATER (default off): also shows how much non-potable water you have left, on a second line.
- DEBUG LOG (default off): writes drink and label diagnostics to the MelonLoader log. Turn this on if the line doesn't appear, and include `MelonLoader/Latest.log` when you report it.
- DRINK KEY (default unbound): drinks potable water from your pack, the same way using water from inventory does. Leave it unbound if you don't want a hotkey. If the key is already used by a vanilla action or by ExtraHotkeysReborn's Drink Water bind, you'll get a log warning (and a brief `DRINK KEY ALREADY BOUND` HUD message in-game). The check runs when the game loads and when you confirm settings.

## Credits

- Hinterland Studio for creating this amazing game
- Other TLD modders for inspiration and reference materials
- The TLD Modding Discord server for guidance, testing, and feedback
- Modding Framework and Libraries: MelonLoader, Harmony (HarmonyLib), Il2CppInterop, and ModSettings

## Building from Source

1. Clone or open the project in Visual Studio / .NET SDK targeting `net6.0`.
2. Update `TLDPath` in `src/Hydrate/Hydrate.csproj` to point to your The Long Dark installation directory (currently set to `E:\SteamLibrary\steamapps\common\TheLongDark`).
3. Build the project so references from `$(TLDPath)\MelonLoader\net6\*.dll`, `$(TLDPath)\MelonLoader\Il2CppAssemblies\*.dll` and `$(TLDPath)\Mods\ModSettings.dll` resolve.
4. On a successful build, `BuildActions.targets` copies `Hydrate.dll` and `manifest.json` into `Mods\Hydrate\` automatically.

## Issues

If you encounter any, please report them on the [GitHub Issues](https://github.com/leatherneck6017/TLD-Hydrate/issues) page or contact me directly on the [TLD Modding Discord](https://discord.gg/tldmodding) (@leatherneck6017).

## AI Disclaimer

AI tools were consulted during the development of this mod as part of my learning process for exploring The Long Dark's IL2CPP APIs and troubleshooting. All code was tested and verified in-game.

## License

This project is open source and available under the [MIT License](LICENSE.txt).
