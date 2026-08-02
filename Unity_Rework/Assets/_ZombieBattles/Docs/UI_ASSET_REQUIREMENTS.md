# UI asset requirements

The old `.nib` files are not usable as Unity UI. They can reveal names like button outlets and image resource names, but they do not give us a reliable visual layout.

This means complex UI must be recreated from screenshots, visible PNG assets, and manual layout notes.

## Start screen assets

Current reconstructed screen:

- background image: `splashPage_iphone.jpg`
- primary account button base: `Resources/UI/Buttons/button_account_green_base.png`
- cancel/destructive button base: `Resources/UI/Buttons/button_account_red_base.png`
- text drawn in Unity for:
  - `START NEW GAME`
  - `LOAD EXISTING GAME`
- button shadow: generated in Unity by tinting the button sprite black
- text shadow: generated in Unity with an offset `TextMesh`

Assets still worth recreating later:

- `ui_button_account_green_normal`
- `ui_button_account_red_normal`
- `ui_button_account_green_pressed`
- `ui_button_account_green_disabled`
- `ui_button_account_gloss_highlight`
- `ui_text_style_title_white_black_shadow`
- `ui_text_style_warning_yellow`
- `ui_start_menu_safe_area`

## Save/reset warning assets

Current version is provisional text plus small green buttons.

Needed later:

- `ui_modal_panel_warning`
- `ui_modal_panel_shadow`
- `ui_button_confirm_normal`
- `ui_button_confirm_pressed`
- `ui_button_cancel_normal`
- `ui_button_cancel_pressed`
- `ui_icon_warning`
- `ui_icon_save_slot`

## Tutorial assets

Current tutorial starts inside `QuestMap` for a new game. The old standalone `ProvisionalTutorial` scene remains only as a spare placeholder.

Needed later:

- tutorial dialogue box
- tutorial character portrait frame
- tutorial arrow
- tutorial hand pointer frames
- tutorial spotlight or dim overlay
- tutorial next/continue button
- tutorial step marker

## Quest Map assets

Current reconstructed screen:

- sky/farm background layers from `Backgrounds_Worlds`
- quest map clouds, grass, tree marker, mountain marker, and farm image from `Quest_Map`
- provisional speech bubble panel
- provisional stone bases for bottom navigation tabs
- text drawn in Unity for the map title, HUD values, bottom tab labels, and tutorial dialogue

Needed later:

- exact quest map background/fill grass
- separate guide character sprite and pitchfork pose, if present
- original speech bubble frame and arrow/continue marker
- bottom navigation tombstone bases if different from the provisional base
- bottom navigation icons for `BATTLE`, `MESSAGES`, `SHOP`, `FRIENDS`, and `CARDS`
- top HUD resource icons and plus buttons
- lock icon/node art for blocked quest locations
- click/tap zones for each map feature

## Card UI assets

Cards are composite UI and will need a dedicated pass.

Needed later:

- card base by color/type
- card rarity frame
- card portrait mask
- card name plate
- attack stat badge
- health stat badge
- cost/deck point badge
- level badge
- mutation slots
- ability frame
- selection glow
- disabled/locked overlay

## HUD assets

Needed later:

- top resource bar
- bottom navigation bar
- battle HUD bottom panel
- quest HUD bottom panel
- store HUD bottom panel
- player XP/level strip
- currency icons
- energy/stamina icons
- notification badges

## Manual notes required from screenshots

For each complex UI screenshot, define:

1. screen name
2. background asset
3. buttons and exact labels
4. approximate positions
5. what appears clickable
6. what happens after click/tap
7. visible animation or sound cues

If the screenshot has a watermark, do not recreate the watermark.
