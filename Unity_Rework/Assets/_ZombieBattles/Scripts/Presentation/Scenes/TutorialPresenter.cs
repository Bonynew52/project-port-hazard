using UnityEngine;
using UnityEngine.SceneManagement;

namespace ZombieBattles.Presentation.Scenes
{
    public sealed class TutorialPresenter : MonoBehaviour
    {
        [SerializeField] private string backgroundResourcePath = "Tutorial/farmBG_iphone";
        [SerializeField] private string handResourcePath = "Tutorial/tutorialHand_fr01_iphone";
        [SerializeField] private string arrowResourcePath = "Tutorial/arrowTutorial_iphone";
        [SerializeField] private string nextSceneName = "Main";

        private void Awake()
        {
            EnsureCamera();
            BuildBackground();
            BuildTutorialPointer();
            BuildText();
        }

        private void Update()
        {
            if (Input.anyKeyDown || Input.GetMouseButtonDown(0) || Input.touchCount > 0)
            {
                SceneManager.LoadScene(nextSceneName);
            }
        }

        private void EnsureCamera()
        {
            if (Camera.main != null)
            {
                Camera.main.clearFlags = CameraClearFlags.SolidColor;
                Camera.main.backgroundColor = Color.black;
                Camera.main.orthographic = true;
                Camera.main.orthographicSize = 3.2f;
                return;
            }

            var cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0, 0, -10);

            var camera = cameraObject.GetComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Color.black;
            camera.orthographic = true;
            camera.orthographicSize = 3.2f;
        }

        private void BuildBackground()
        {
            var sprite = LoadSprite(backgroundResourcePath);
            if (sprite == null)
            {
                return;
            }

            var background = new GameObject("Tutorial Background", typeof(SpriteRenderer));
            var renderer = background.GetComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = 0;

            FitToCameraHeight(background.transform, sprite);
        }

        private void BuildTutorialPointer()
        {
            BuildSprite("Tutorial Hand", handResourcePath, new Vector3(-2.55f, -1.35f, -1), 1.2f, 2);
            BuildSprite("Tutorial Arrow", arrowResourcePath, new Vector3(-1.55f, -0.65f, -1), 0.7f, 3);
        }

        private void BuildText()
        {
            BuildTextLine("Tutorial provisional", new Vector3(0, 2.35f, -2), 0.075f, 72, new Color(1f, 0.92f, 0.45f));
            BuildTextLine("Aqui reconstruiremos los pasos del juego original.", new Vector3(0, 1.95f, -2), 0.045f, 48, Color.white);
            BuildTextLine("Toca o presiona una tecla para continuar.", new Vector3(0, -2.65f, -2), 0.042f, 44, new Color(0.75f, 1f, 0.78f));
        }

        private void BuildSprite(string objectName, string resourcePath, Vector3 position, float targetHeight, int sortingOrder)
        {
            var sprite = LoadSprite(resourcePath);
            if (sprite == null)
            {
                return;
            }

            var spriteObject = new GameObject(objectName, typeof(SpriteRenderer));
            spriteObject.transform.position = position;

            var renderer = spriteObject.GetComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = sortingOrder;

            if (sprite.bounds.size.y > 0)
            {
                var scale = targetHeight / sprite.bounds.size.y;
                spriteObject.transform.localScale = new Vector3(scale, scale, 1);
            }
        }

        private void BuildTextLine(string content, Vector3 position, float characterSize, int fontSize, Color color)
        {
            var label = new GameObject(content, typeof(TextMesh));
            label.transform.position = position;

            var text = label.GetComponent<TextMesh>();
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.fontSize = fontSize;
            text.characterSize = characterSize;
            text.color = color;
            text.text = content;
        }

        private void FitToCameraHeight(Transform target, Sprite sprite)
        {
            var cameraHeight = Camera.main != null ? Camera.main.orthographicSize * 2f : 6.4f;
            if (sprite.bounds.size.y <= 0)
            {
                return;
            }

            var scale = cameraHeight / sprite.bounds.size.y;
            target.localScale = new Vector3(scale, scale, 1);
        }

        private Sprite LoadSprite(string resourcePath)
        {
            var texture = Resources.Load<Texture2D>(resourcePath);
            if (texture == null)
            {
                Debug.LogWarning($"Could not load tutorial texture at Resources/{resourcePath}.");
                return null;
            }

            var rect = new Rect(0, 0, texture.width, texture.height);
            return Sprite.Create(texture, rect, new Vector2(0.5f, 0.5f), 100f);
        }
    }
}
