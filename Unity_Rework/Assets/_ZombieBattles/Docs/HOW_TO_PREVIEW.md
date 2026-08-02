# How to preview the current flow

1. In Unity, open `Assets/_ZombieBattles/Scenes/Boot.unity`.
2. Press Play.
3. `Boot` loads `ProvisionalStartScreen`.
4. The provisional start screen briefly displays a placeholder loading message.
5. It then shows `START NEW GAME` and `LOAD EXISTING GAME`.
6. Click `START NEW GAME` to create a simple local save and load `QuestMap`.
7. If a save already exists, `START NEW GAME` shows a provisional reset warning.
8. Click `LOAD EXISTING GAME` to continue from the saved scene. For now that target is also `QuestMap`.
9. If no save exists, `LOAD EXISTING GAME` shows a provisional no-save message.
10. Keyboard advance is limited to Enter or Space. Escape/Backspace cancel reset prompts.
11. In `QuestMap`, a new game starts the tutorial in that same map. Click, tap, Enter, or Space to advance the tutorial text.

If Unity is currently showing an empty `Untitled` scene, that is just Unity's default empty scene. It is not the remake start screen.
