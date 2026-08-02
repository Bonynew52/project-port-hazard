using ZombieBattles.Logic.Save;
using UnityEngine;

namespace ZombieBattles.Presentation.Scenes
{
    public sealed class QuestMapPresenter : MonoBehaviour
    {
        private readonly string[] tutorialLines =
        {
            "THE FARM'S INFESTED WITH FARMERS!\nWE GOTTA DO SOMETHING!",
            "THIS IS THE QUEST MAP.\nNEXT WE WILL RESTORE BATTLE, SHOP, FRIENDS, AND CARDS."
        };

        private SimpleSaveData saveData;
        private GameObject tutorialGroup;
        private TextMesh speechText;
        private int tutorialStep;

        private void Awake()
        {
            saveData = SimpleSaveService.Load();
            if (saveData == null)
            {
                saveData = new SimpleSaveData
                {
                    currentScene = "QuestMap",
                    tutorialStarted = false,
                    tutorialCompleted = true
                };
            }

            EnsureCamera();
            BuildMap();
            BuildHud();
            BuildBottomTabs();
            BuildTutorialIfNeeded();
        }

        private void Update()
        {
            if (tutorialGroup == null)
            {
                return;
            }

            if (Input.GetKeyDown(KeyCode.Return)
                || Input.GetKeyDown(KeyCode.KeypadEnter)
                || Input.GetKeyDown(KeyCode.Space)
                || Input.GetMouseButtonDown(0)
                || Input.touchCount > 0)
            {
                AdvanceTutorial();
            }
        }

        private void EnsureCamera()
        {
            var camera = Camera.main;
            if (camera == null)
            {
                var cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
                cameraObject.tag = "MainCamera";
                cameraObject.transform.position = new Vector3(0, 0, -10);
                camera = cameraObject.GetComponent<Camera>();
            }

            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.11f, 0.63f, 0.78f);
            camera.orthographic = true;
            camera.orthographicSize = 3.2f;
        }

        private void BuildMap()
        {
            BuildSprite("Sky", "QuestMap/farm_SkyBack_iphone", new Vector3(0, 0.75f, 2), new Vector2(8.4f, 5.1f), 0);
            BuildSprite("Ground Fill", "QuestMap/farm_MidgroundBase_iphone", new Vector3(0, -1.05f, 1.8f), new Vector2(8.4f, 3.2f), 1);
            BuildSprite("Cloud Left", "QuestMap/questCloud01_iphone", new Vector3(-1.9f, 1.86f, 1.6f), new Vector2(2.6f, 0.75f), 2);
            BuildSprite("Cloud Right", "QuestMap/questCloud02_iphone", new Vector3(2.35f, 1.55f, 1.6f), new Vector2(2.15f, 0.65f), 2);
            BuildSprite("Farm", "QuestMap/questFarm_iphone", new Vector3(0.2f, -0.35f, 1.3f), new Vector2(3.2f, 2.55f), 3);
            BuildSprite("Mountain Marker", "QuestMap/questMt01_iphone", new Vector3(3.15f, -0.38f, 1.1f), new Vector2(1.45f, 1.15f), 4);
            BuildSprite("Tree Marker", "QuestMap/questTree01_iphone", new Vector3(-2.7f, -0.55f, 1.1f), new Vector2(1.0f, 1.35f), 4);
            BuildSprite("Grass Foreground", "QuestMap/questGrass_iphone", new Vector3(0, -2.63f, 1), new Vector2(8.7f, 0.6f), 8);

            BuildOutlinedText("1. OLD MCDONNELL'S FARM", new Vector3(0, 2.05f, -1), 0.067f, 72, Color.white, 20);
        }

        private void BuildHud()
        {
            BuildHudSlot("LV 1", "QuestMap/hud_top_frame_full_background_xp_iphone", -3.55f, new Color(0.8f, 1f, 0.72f));
            BuildHudSlot("0", "QuestMap/hud_top_frame_full_background_iphone", -2.25f, Color.white);
            BuildHudSlot("150", "QuestMap/hud_top_frame_full_background_brains_iphone", -0.95f, new Color(1f, 0.75f, 1f));
            BuildHudSlot("22/22", "QuestMap/hud_top_frame_full_background_energy_iphone", 0.65f, new Color(0.65f, 0.9f, 1f));
            BuildHudSlot("3/3", "QuestMap/hud_top_frame_full_background_iphone", 2.05f, new Color(1f, 0.6f, 0.48f));
            BuildHudSlot("0", "QuestMap/hud_top_frame_full_background_iphone", 3.45f, new Color(1f, 0.83f, 0.6f));
        }

        private void BuildHudSlot(string text, string resourcePath, float x, Color color)
        {
            BuildSprite("HUD " + text, resourcePath, new Vector3(x, 2.83f, -0.5f), new Vector2(1.15f, 0.34f), 30);
            BuildOutlinedText(text, new Vector3(x + 0.22f, 2.84f, -1), 0.035f, 42, color, 40);
        }

        private void BuildBottomTabs()
        {
            var labels = new[] { "BATTLE", "MESSAGES", "SHOP", "FRIENDS", "CARDS" };
            var xs = new[] { -3.25f, -1.62f, 0f, 1.62f, 3.25f };

            for (var i = 0; i < labels.Length; i++)
            {
                BuildSprite(labels[i] + " Tab", "UI/Panels/bottom_tab_stone_base", new Vector3(xs[i], -2.43f, -0.2f), new Vector2(1.08f, 0.88f), 35);
                BuildOutlinedText(labels[i], new Vector3(xs[i], -2.68f, -1), 0.038f, 44, Color.white, 45);
            }
        }

        private void BuildTutorialIfNeeded()
        {
            if (saveData.tutorialCompleted)
            {
                return;
            }

            tutorialStep = Mathf.Clamp(saveData.questMapTutorialStep, 0, tutorialLines.Length - 1);
            tutorialGroup = new GameObject("Quest Map Tutorial");
            BuildSprite("Speech Bubble", "UI/Panels/speech_bubble_white", new Vector3(0.75f, 0.45f, -1), new Vector2(4.7f, 1.08f), 70).transform.SetParent(tutorialGroup.transform, true);
            speechText = BuildOutlinedText(tutorialLines[tutorialStep], new Vector3(0.82f, 0.55f, -2), 0.038f, 42, Color.black, 80, tutorialGroup.transform);
        }

        private void AdvanceTutorial()
        {
            tutorialStep++;
            if (tutorialStep < tutorialLines.Length)
            {
                SetTutorialText(tutorialLines[tutorialStep]);
                saveData.questMapTutorialStep = tutorialStep;
                SimpleSaveService.Save(saveData);
                return;
            }

            saveData.tutorialCompleted = true;
            saveData.questMapTutorialStep = tutorialLines.Length;
            saveData.currentScene = "QuestMap";
            SimpleSaveService.Save(saveData);
            Destroy(tutorialGroup);
        }

        private void SetTutorialText(string content)
        {
            foreach (var text in tutorialGroup.GetComponentsInChildren<TextMesh>())
            {
                text.text = content;
            }
        }

        private GameObject BuildSprite(string name, string resourcePath, Vector3 position, Vector2 targetSize, int sortingOrder)
        {
            var texture = Resources.Load<Texture2D>(resourcePath);
            if (texture == null)
            {
                Debug.LogWarning("Could not load quest map texture at Resources/" + resourcePath + ".");
                return new GameObject(name + " Missing");
            }

            var sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f), 100f);
            var item = new GameObject(name, typeof(SpriteRenderer));
            item.transform.position = position;

            var renderer = item.GetComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = sortingOrder;

            var size = sprite.bounds.size;
            if (size.x > 0f && size.y > 0f)
            {
                item.transform.localScale = new Vector3(targetSize.x / size.x, targetSize.y / size.y, 1f);
            }

            return item;
        }

        private TextMesh BuildOutlinedText(string content, Vector3 position, float characterSize, int fontSize, Color color, int sortingOrder, Transform parent = null)
        {
            BuildText(content, position + new Vector3(0.035f, -0.035f, 0.02f), characterSize, fontSize, Color.black, sortingOrder - 1, parent);
            return BuildText(content, position, characterSize, fontSize, color, sortingOrder, parent);
        }

        private TextMesh BuildText(string content, Vector3 position, float characterSize, int fontSize, Color color, int sortingOrder, Transform parent = null)
        {
            var label = new GameObject(content, typeof(TextMesh));
            label.transform.position = position;
            if (parent != null)
            {
                label.transform.SetParent(parent, true);
            }

            var text = label.GetComponent<TextMesh>();
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.fontSize = fontSize;
            text.characterSize = characterSize;
            text.color = color;
            text.text = content;

            var renderer = label.GetComponent<MeshRenderer>();
            renderer.sortingOrder = sortingOrder;
            return text;
        }
    }
}
