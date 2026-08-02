# Resource map

## Legacy reference resources

The original extracted resources live here:

`C:/Users/crist/Downloads/ZombieBattles 1.4/Legacy_Reference/Payload/zfbattles.app`

Main folders:

- `01_Data_JSON`: old readable JSON data.
- `02_Interface_NIB`: old iOS screen/interface files.
- `03_Audio`: original music and sound effects.
- `05_Effects_PFP`: old particle/effect preset files.
- `08_Images`: original images grouped by purpose.
- `09_Localization`: language text files.
- `10_Bundles`: bundled third-party resources.

## Unity remake resources

The active Unity project resources live here:

`C:/Users/crist/Downloads/ZombieBattles 1.4/Unity_Rework/Assets/_ZombieBattles`

Main folders:

- `Art`: selected art copied into the remake.
- `Audio`: selected audio copied or converted into the remake.
- `Data`: legacy JSON blueprints and future rebuilt data.
- `Resources`: assets loaded directly by temporary prototype scripts.
- `Scenes`: Unity scenes.
- `Scripts`: C# remake code.

## Current prototype resources

Start screen:

- `Resources/StartScreen/splashPage_iphone.jpg`
- `Resources/StartScreen/button_green_stretchable_iphone.png`

Tutorial placeholder:

- `Resources/Tutorial/farmBG_iphone.png`
- `Resources/Tutorial/tutorialHand_fr01_iphone.png`
- `Resources/Tutorial/arrowTutorial_iphone.png`

Quest Map prototype:

- `Resources/QuestMap/farm_SkyBack_iphone.png`
- `Resources/QuestMap/farm_MidgroundBase_iphone.png`
- `Resources/QuestMap/questCloud01_iphone.png`
- `Resources/QuestMap/questCloud02_iphone.png`
- `Resources/QuestMap/questFarm_iphone.png`
- `Resources/QuestMap/questGrass_iphone.png`
- `Resources/QuestMap/questTree01_iphone.png`
- `Resources/QuestMap/questMt01_iphone.png`
- `Resources/QuestMap/hud_top_frame_full_background_iphone.png`
- `Resources/QuestMap/hud_top_frame_full_background_energy_iphone.png`
- `Resources/QuestMap/hud_top_frame_full_background_brains_iphone.png`
- `Resources/QuestMap/hud_top_frame_full_background_xp_iphone.png`
- `Resources/UI/Panels/speech_bubble_white.png`
- `Resources/UI/Panels/bottom_tab_stone_base.png`

Quest Map assets still missing or pending exact placement:

- exact full background/fill grass for the quest map
- original speech bubble frame, if it exists outside `.nib`
- farm guide character as a separate sprite, if available
- bottom tab icons for `BATTLE`, `MESSAGES`, `SHOP`, `FRIENDS`, and `CARDS`
- top HUD icons for level, coins, brains, energy, shovel/weapon count, meat, and settings
- locked node/building state art and click zones

## When a manual is needed

Some resources are simple single images. I can usually place these directly.

Examples:

- backgrounds
- portraits
- icons
- simple buttons

Some resources are composite pieces and need layout rules from you or from screenshots.

Examples:

- cards
- HUD panels
- store items
- battle screen layout
- quest map nodes
- stretchable buttons
- animated frame sequences
- tutorial overlays

For these, provide a screenshot or describe:

1. which pieces are used
2. where each piece goes
3. which parts stretch
4. what text appears
5. what the player can click/tap
6. what happens after the action
