# ZombieBattles asset organization

This folder has been reorganized for inspection and modernization.

## Main folders

- `00_App_Core`: original app binary, plist files, font, package info, and code signature files.
- `01_Data_JSON`: readable test/data JSON files.
- `02_Interface_NIB`: old iOS interface layout files.
- `03_Audio`: sound effects and music.
- `04_Video`: video assets.
- `05_Effects_PFP`: particle/effect preset files.
- `06_Docs`: readme, release notes, license, and other text documents.
- `07_Scripts`: reserved for scripts. No obvious scripts were found yet.
- `08_Images`: image assets split by purpose.
- `09_Localization`: language folders such as `en.lproj`, `fr.lproj`, etc.
- `10_Bundles`: bundled third-party or framework resources.

## Image folders

- `Backgrounds_Worlds`: world backgrounds and scene layers.
- `Cards_Abilities`: card, deck, mutation, and ability visuals.
- `Characters_Avatars`: player/avatar portraits.
- `Characters_Bosses`: boss character art.
- `Characters_Minions`: minion character art.
- `Characters_Zombies`: zombie character art.
- `Icons_Logos`: icons, logos, splash/default artwork.
- `Quest_Map`: quest, node, treasure, and map visuals.
- `Store_Items`: store, item, currency, purchase, energy, and stamina visuals.
- `Tutorial`: tutorial hand/arrow/help visuals.
- `UI_HUD_Buttons`: HUD, buttons, tabs, popups, dialogs, frames, and interface pieces.
- `Visual_Effects`: particles, sparks, rays, glows, flashes, hits, and other effects.
- `Misc`: images that did not clearly match the categories above.

## Important note

This structure is meant for reading, editing, and modernizing the old assets. The original iOS app package may not run from this reorganized layout because old app bundles usually expect assets at exact paths.
