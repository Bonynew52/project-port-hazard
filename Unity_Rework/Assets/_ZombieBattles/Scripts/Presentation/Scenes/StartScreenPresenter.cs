using UnityEngine;
using UnityEngine.SceneManagement;

namespace ZombieBattles.Presentation.Scenes
{
    public sealed class StartScreenPresenter : MonoBehaviour
    {
        [SerializeField] private string splashResourcePath = "StartScreen/splashPage_iphone";
        [SerializeField] private string buttonResourcePath = "StartScreen/button_green_stretchable_iphone";
        [SerializeField] private string nextSceneName = "ProvisionalTutorial";
        [SerializeField] private float placeholderLoadSeconds = 0.35f;

        private readonly Vector2 startButtonCenter = new Vector2(0, -0.85f);
        private readonly Vector2 loadButtonCenter = new Vector2(0, -1.8f);
        private readonly Vector2 buttonSize = new Vector2(4.25f, 0.62f);
        private float loadStartedAt;
        private bool menuVisible;

        private void Awake()
        {
            loadStartedAt = Time.time;
            BuildScreen();
        }

        private void Update()
        {
            if (!menuVisible && Time.time - loadStartedAt >= placeholderLoadSeconds)
            {
                ShowMenu();
            }

            if (!menuVisible)
            {
                return;
            }

            if (Input.GetMouseButtonDown(0))
            {
                HandlePointer(Camera.main.ScreenToWorldPoint(Input.mousePosition));
                return;
            }

            if (Input.touchCount > 0)
            {
                HandlePointer(Camera.main.ScreenToWorldPoint(Input.GetTouch(0).position));
                return;
            }

            if (Input.anyKeyDown)
            {
                SceneManager.LoadScene(nextSceneName);
            }
        }

        private void BuildScreen()
        {
            EnsureCamera();
            BuildSplash();
            BuildLoadingLabel();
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

        private void BuildSplash()
        {
            var sprite = LoadSplashSprite();
            if (sprite == null)
            {
                return;
            }

            var splash = new GameObject("Legacy Splash", typeof(SpriteRenderer));
            var renderer = splash.GetComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = 0;

            var cameraHeight = Camera.main != null ? Camera.main.orthographicSize * 2f : 6.4f;
            var spriteHeight = sprite.bounds.size.y;
            if (spriteHeight > 0)
            {
                var scale = cameraHeight / spriteHeight;
                splash.transform.localScale = new Vector3(scale, scale, 1);
            }
        }

        private void BuildLoadingLabel()
        {
            var label = new GameObject("Loading Label", typeof(TextMesh));
            label.transform.position = new Vector3(0, -2.75f, -1);

            var text = label.GetComponent<TextMesh>();
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.fontSize = 48;
            text.characterSize = 0.045f;
            text.color = new Color(1f, 0.92f, 0.45f);
            text.text = "Cargando assets...";
        }

        private void ShowMenu()
        {
            menuVisible = true;
            var loadingLabel = GameObject.Find("Loading Label");
            if (loadingLabel != null)
            {
                Destroy(loadingLabel);
            }

            BuildButton("Start New Game Button", "START NEW GAME", startButtonCenter);
            BuildButton("Load Existing Game Button", "LOAD EXISTING GAME", loadButtonCenter);
        }

        private void BuildButton(string objectName, string label, Vector2 center)
        {
            var sprite = LoadSprite(buttonResourcePath);
            if (sprite != null)
            {
                var button = new GameObject(objectName, typeof(SpriteRenderer));
                button.transform.position = new Vector3(center.x, center.y, -1);

                var renderer = button.GetComponent<SpriteRenderer>();
                renderer.sprite = sprite;
                renderer.sortingOrder = 2;

                if (sprite.bounds.size.x > 0 && sprite.bounds.size.y > 0)
                {
                    button.transform.localScale = new Vector3(
                        buttonSize.x / sprite.bounds.size.x,
                        buttonSize.y / sprite.bounds.size.y,
                        1);
                }
            }

            var textObject = new GameObject(label, typeof(TextMesh));
            textObject.transform.position = new Vector3(center.x, center.y + 0.02f, -2);

            var text = textObject.GetComponent<TextMesh>();
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.fontSize = 64;
            text.characterSize = 0.052f;
            text.color = Color.white;
            text.text = label;
        }

        private void HandlePointer(Vector3 worldPosition)
        {
            var point = new Vector2(worldPosition.x, worldPosition.y);
            if (IsInsideButton(point, startButtonCenter) || IsInsideButton(point, loadButtonCenter))
            {
                SceneManager.LoadScene(nextSceneName);
            }
        }

        private bool IsInsideButton(Vector2 point, Vector2 center)
        {
            var halfSize = buttonSize * 0.5f;
            return point.x >= center.x - halfSize.x
                && point.x <= center.x + halfSize.x
                && point.y >= center.y - halfSize.y
                && point.y <= center.y + halfSize.y;
        }

        private Sprite LoadSplashSprite()
        {
            return LoadSprite(splashResourcePath);
        }

        private Sprite LoadSprite(string resourcePath)
        {
            var texture = Resources.Load<Texture2D>(resourcePath);
            if (texture == null)
            {
                Debug.LogWarning($"Could not load start screen texture at Resources/{resourcePath}.");
                return null;
            }

            var rect = new Rect(0, 0, texture.width, texture.height);
            return Sprite.Create(texture, rect, new Vector2(0.5f, 0.5f), 100f);
        }
    }
}
