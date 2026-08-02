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
            camera.backgroundColor = Color.black;
            camera.orthographic = true;
            camera.orthographicSize = 3.2f;
        }

        private void BuildMap()
        {
            BuildOutlinedText("QUEST MAP ASSET CHECK", new Vector3(0, 2.65f, -1), 0.052f, 56, Color.white, 20);
            BuildQuestIcon("FARM", "QuestMap/questFarm_iphone", new Vector3(-2.85f, 1.35f, -1), new Vector2(1.35f, 1.1f));
            BuildQuestIcon("CIRCUS", "QuestMap/questCircus_iphone", new Vector3(-1.45f, 1.35f, -1), new Vector2(1.35f, 1.1f));
            BuildQuestIcon("CORPORATE", "QuestMap/questCorporate_iphone", new Vector3(0, 1.35f, -1), new Vector2(1.35f, 1.1f));
            BuildQuestIcon("PIRATES", "QuestMap/questPirate_iphone", new Vector3(1.45f, 1.35f, -1), new Vector2(1.35f, 1.1f));
            BuildQuestIcon("NINJAS", "QuestMap/questNinja_iphone", new Vector3(2.85f, 1.35f, -1), new Vector2(1.35f, 1.1f));
            BuildQuestIcon("ROBO", "QuestMap/questRobo_iphone", new Vector3(-2.15f, -0.35f, -1), new Vector2(1.35f, 1.1f));
            BuildQuestIcon("ALIEN", "QuestMap/questAlien_iphone", new Vector3(-0.72f, -0.35f, -1), new Vector2(1.35f, 1.1f));
            BuildQuestIcon("PIXEL", "QuestMap/questPixel_iphone", new Vector3(0.72f, -0.35f, -1), new Vector2(1.1f, 1.1f));
            BuildQuestIcon("TREE", "QuestMap/questTree01_iphone", new Vector3(2.15f, -0.35f, -1), new Vector2(0.9f, 1.15f));
            BuildQuestIcon("TREE 2", "QuestMap/questTree02_iphone", new Vector3(-0.72f, -2.0f, -1), new Vector2(0.8f, 1.05f));
            BuildQuestIcon("TREE 3", "QuestMap/questTree03_iphone", new Vector3(0.72f, -2.0f, -1), new Vector2(0.8f, 1.05f));
        }

        private void BuildQuestIcon(string label, string resourcePath, Vector3 position, Vector2 targetSize)
        {
            BuildSprite(label, resourcePath, position, targetSize, 10);
            BuildOutlinedText(label, position + new Vector3(0, -0.74f, -0.1f), 0.03f, 34, Color.white, 20);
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
