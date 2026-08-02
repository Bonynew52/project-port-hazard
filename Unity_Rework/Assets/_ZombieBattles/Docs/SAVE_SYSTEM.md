# Simple save system

This is a provisional local save system for early remake flow testing.

## Save file

The save is written as JSON through Unity's `Application.persistentDataPath`.

File name:

`project_port_hazard_save.json`

## Current saved fields

- `version`: save format version.
- `tutorialStarted`: whether the tutorial flow has been started.
- `currentScene`: scene to continue from.
- `createdUtc`: first creation time.
- `updatedUtc`: last write time.

## Current behavior

- `START NEW GAME`
  - Creates a new local save if none exists.
  - If a save exists, shows a provisional warning before resetting progress.

- `LOAD EXISTING GAME`
  - Loads the saved `currentScene` if a save exists.
  - Shows a provisional message if there is no save yet.

## Scope

This is intentionally small. It does not yet support:

- multiple slots
- cloud saves
- save migration
- player inventory
- full progression
- profile selection
