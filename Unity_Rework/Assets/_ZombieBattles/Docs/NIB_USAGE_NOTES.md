# NIB usage notes

Unity cannot run old iOS `.nib` files directly, and the visual layout is too opaque to treat them as a reliable screen preview.

They are still useful as reconstruction references. For example, `SplashScreenViewController_iPhone.nib` exposes these useful strings:

- `START_NEW_GAME_BUTTON`
- `LOAD_EXISTING_GAME_BUTTON`
- `button_greenAccount_iphone.png`
- `backgroundImageView`
- `startNewGameButton`
- `loadGameButton`
- `onStartNewGameButtonTouchUpInside:`
- `onLoadGameButtonTouchUpInside:`

This means the Unity start screen should use:

- `splashPage_iphone.jpg` as the background image.
- `button_greenAccount_iphone.png` for the two account/start buttons.
- two actions: start new game and load existing game.

Treat `.nib` files as naming evidence, not as importable Unity UI.

For visual reconstruction, screenshots and visible PNG assets are more reliable than `.nib` files.
