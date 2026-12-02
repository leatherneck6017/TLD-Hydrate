# Changelog

## 1.0.0 - 2026-12-02

- First release of Hydrate!: a DRINK WATER hotkey, plus a yellow line at the top center of the screen after you drink that shows how much potable water is still in your pack, like `POTABLE WATER LEFT: 1.25 L`. The label fades out on its own after a few seconds.
- It shows after any water drink, potable or non-potable, whether you drank from inventory, the radial, a bottle, or a pot.
- Volume uses the game's own liters/gallons formatting, matching the amount on the DRANK banner.
- `Enable` defaults to true. `ShowNonPotable` and `Debug` default to false. When `ShowNonPotable` is on, you'll also see `NON-POTABLE WATER LEFT` on a second line.
- Optional `DrinkKey` hotkey (default `None`, unbound) drinks potable water from your pack the same way vanilla inventory drinking does. This is not a vanilla keybind.
- If `DrinkKey` is already bound in the game's keyboard map or to ExtraHotkeysReborn's Drink Water action, a log warning names the conflict and a short `DRINK KEY ALREADY BOUND` HUD message appears in-game. The check runs on load and when you confirm Mod Settings.
- Settings live in OPTIONS > MOD SETTINGS > HYDRATE! and are saved to `Mods/Hydrate/Hydrate.json` (requires ModSettings).
- The remaining-water line is drawn in IMGUI in front of Froz's HUD, so it still shows when that HUD is on.
- That IMGUI line uses the same game font as the DRANK banner.
