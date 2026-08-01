# ZombieBattles rework plan

Goal: rebuild the game logic from zero while using the old app bundle as reference material.

## Folder roles

- `Legacy_Reference`: old extracted iOS app files. Treat as reference, experimental, and archaeological material.
- `Unity_Rework`: new Unity project workspace.
- `Docs`: reconstruction notes, design notes, and modernization decisions.
- `Exports`: temporary exports, converted assets, and generated previews.

## Recommended approach

1. Inspect old JSON files and derive data models.
2. Identify usable art/audio assets and convert only what is needed.
3. Recreate battle logic in modern C# from scratch.
4. Recreate UI screens based on old `.nib` names and screenshots/assets.
5. Keep old binary and old interface files as reference only.

## Engine direction

Unity is a good fit for this project because the original game appears to be a 2D mobile card/battle game with many UI screens, sprites, effects, audio cues, quests, and store data.

The old app bundle should not be treated as source code. It is a reference pack.
