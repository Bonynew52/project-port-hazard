# ZombieBattles Unity rework

This Unity project is a clean 2D port/rework of the old iOS 9 era app bundle.

## Rules

- Do not treat the old iOS bundle as source code.
- Use legacy files only as reference for behavior, naming, data, timing, screens, and assets.
- Write new gameplay logic from zero in C#.
- Import only the art/audio/data that is actively needed.
- Keep copied legacy JSON files in `Assets/_ZombieBattles/Data/LegacyJson`.
- Keep gameplay and presentation 2D-first: sprites, orthographic camera, 2D colliders, mobile UI layout.
- Do not build VR or a 3D reinterpretation unless that becomes a separate experiment later.

## First implementation targets

1. Core game state and scene flow.
2. Card and character data models.
3. Battle prototype using selected legacy 2D sprites and placeholder logic.
4. Quest node prototype.
5. Asset import pass for the first playable slice.
6. Separate prototype code from production-ready Logic and Presentation code.

## Folder map

- `Art`: selected sprites and UI art for the rebuilt 2D game.
- `Audio`: selected music and sound effects.
- `Data`: legacy JSON blueprints, runtime models, and future rebuilt ScriptableObject data.
- `Prefabs`: reusable Unity objects.
- `Scenes`: playable Unity scenes.
- `Scripts/Logic`: new game rules and systems.
- `Scripts/Presentation`: Unity scene, UI, animation, input, audio, and VFX code.
- `Settings`: project-specific configuration assets.

See `ARCHITECTURE.md` for the layer boundaries.
