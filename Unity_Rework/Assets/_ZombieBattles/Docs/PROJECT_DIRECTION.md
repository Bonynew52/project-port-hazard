# ZombieBattles Unity rework

This Unity project is a clean rebuild.

## Rules

- Do not treat the old iOS bundle as source code.
- Use legacy files only as reference for behavior, naming, data, timing, screens, and assets.
- Write new gameplay logic from zero in C#.
- Import only the art/audio/data that is actively needed.
- Keep copied legacy JSON files in `Assets/_ZombieBattles/Data/LegacyJson`.

## First implementation targets

1. Core game state and scene flow.
2. Card and character data models.
3. Battle prototype using placeholder UI.
4. Quest node prototype.
5. Asset import pass for the first playable slice.

## Folder map

- `Art`: selected sprites and UI art for the rebuilt game.
- `Audio`: selected music and sound effects.
- `Data`: JSON references and future rebuilt ScriptableObject data.
- `Prefabs`: reusable Unity objects.
- `Scenes`: playable Unity scenes.
- `Scripts`: new C# code only.
- `Settings`: project-specific configuration assets.
