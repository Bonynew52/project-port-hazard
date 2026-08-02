# ZombieBattles remake architecture

The remake is organized around four layers.

## Assets

Raw resources used by the game.

Examples:

- sprites
- UI images
- music
- sound effects
- fonts
- visual effect frames
- prefabs that mainly exist to display something

Folder:

`Assets/_ZombieBattles/Art`
`Assets/_ZombieBattles/Audio`
`Assets/_ZombieBattles/Prefabs`

## Data

Editable game information. The legacy JSON files act as blueprints for this layer.

Examples:

- card definitions
- zombie definitions
- ability definitions
- quest node definitions
- store prices
- reward tables
- starting player data

Folders:

`Assets/_ZombieBattles/Data/LegacyJson`
`Assets/_ZombieBattles/Data/Blueprints`
`Assets/_ZombieBattles/Data/ScriptableObjects`
`Assets/_ZombieBattles/Data/RuntimeModels`

## Logic

The rules of the game. This code should know what happens, but not how it looks.

Examples:

- calculate damage
- resolve abilities
- choose battle targets
- validate card placement
- update health
- grant rewards
- unlock quests
- save/load progress
- enforce store purchases

Folder:

`Assets/_ZombieBattles/Scripts/Logic`

Rule of thumb:

If the code can be tested without sprites, buttons, audio, or scene objects, it belongs in Logic.

## Presentation

The playable expression of the game. This layer turns Logic and Data into something the player can see, hear, and touch.

Examples:

- battle screen controller
- card dragging
- button handlers
- health bars
- damage popups
- animations
- particle effects
- sound triggers
- scene transitions
- menus
- loading screens

Folder:

`Assets/_ZombieBattles/Scripts/Presentation`

Rule of thumb:

If the code talks to `GameObject`, `Transform`, `Canvas`, `Animator`, `AudioSource`, `ParticleSystem`, or input, it probably belongs in Presentation.

## Dependency direction

Presentation can use Logic and Data.

Logic can use Data.

Data should not depend on Presentation.

Logic should not depend on Presentation.

This keeps the battle rules reusable even if the UI, animations, or target platform change later.
