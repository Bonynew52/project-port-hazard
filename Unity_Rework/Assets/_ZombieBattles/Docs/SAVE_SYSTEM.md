# Simple save system

This is a provisional local save system for early remake flow testing.

## Save file

The save is written as JSON through Unity's `Application.persistentDataPath`.

File name:

`project_port_hazard_save.json`

## Current saved fields

- `version`: save format version.
- `tutorialStarted`: whether the tutorial flow has been started.
- `tutorialCompleted`: whether the Quest Map tutorial has been completed.
- `questMapTutorialStep`: current tutorial step inside the Quest Map.
- `currentScene`: scene to continue from.
- `createdUtc`: first creation time.
- `updatedUtc`: last write time.

## Current behavior

- `START NEW GAME`
  - Creates a new local save pointing at `QuestMap`.
  - Starts the tutorial inside `QuestMap`.
  - If a save exists, shows a provisional warning before resetting progress.

- `LOAD EXISTING GAME`
  - Loads the saved `currentScene` if a save exists.
  - Old prototype saves pointing at `ProvisionalTutorial` or `Main` are migrated to `QuestMap`.
  - Shows a provisional message if there is no save yet.

- Invalid or unreadable save files are ignored instead of being treated as existing progress.

## Clean local test

For a completely clean local test, delete:

`C:/Users/crist/AppData/LocalLow/Bonynew52/Project Port Hazard/project_port_hazard_save.json`

## Scope

This is intentionally small. It does not yet support:

- multiple slots
- cloud saves
- save migration
- player inventory
- full progression
- profile selection
