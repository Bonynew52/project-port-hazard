using UnityEngine;
using UnityEngine.SceneManagement;
using ZombieBattles.Logic.Save;

namespace ZombieBattles.Presentation.Scenes
{
    public sealed class StartScreenPresenter : MonoBehaviour
    {
        private enum MenuState
        {
            Loading,
            MainMenu,
            ResetWarning,
            NoSaveWarning
        }

        [SerializeField] private string splashResourcePath = "StartScreen/splashPage_iphone";
        [SerializeField] private string primaryButtonResourcePath = "UI/Buttons/button_account_green_base";
        [SerializeField] private string cancelButtonResourcePath = "UI/Buttons/button_account_red_base";
        [SerializeField] private string nextSceneName = "ProvisionalTutorial";
        [SerializeField] private float placeholderLoadSeconds = 0.35f;

        private readonly Vector2 startButtonCenter = new Vector2(0, -0.72f);
        private readonly Vector2 loadButtonCenter = new Vector2(0, -1.58f);
        private readonly Vector2 confirmButtonCenter = new Vector2(-1.15f, -1.65f);
        private readonly Vector2 cancelButtonCenter = new Vector2(1.15f, -1.65f);
        private readonly Vector2 buttonSize = new Vector2(4.95f, 0.78f);
        private readonly Vector2 smallButtonSize = new Vector2(1.85f, 0.52f);
        private readonly System.Collections.Generic.List<GameObject> dynamicObjects = new System.Collections.Generic.List<GameObject>();
        private float loadStartedAt;
        private MenuState state = MenuState.Loading;

        private void Awake()
        {
            loadStartedAt = Time.time;
            BuildScreen();
        }

        private void Update()
        {
            if (state == MenuState.Loading && Time.time - loadStartedAt >= placeholderLoadSeconds)
            {
                ShowMenu();
            }

            if (state == MenuState.Loading)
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

            if (IsConfirmKeyPressed() || IsCancelKeyPressed())
            {
                if (state == MenuState.ResetWarning)
                {
                    if (IsConfirmKeyPressed())
                    {
                        StartNewGame();
                    }
                    else
                    {
                        ShowMenu();
                    }

                    return;
                }

                if (state == MenuState.NoSaveWarning)
                {
                    ShowMenu();
                    return;
                }

                if (state == MenuState.MainMenu && IsConfirmKeyPressed())
                {
                    TryLoadExistingGame();
                }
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
            text.text = "LOADING ASSETS...";
        }

        private void ShowMenu()
        {
            state = MenuState.MainMenu;
            ClearDynamicObjects();
            var loadingLabel = GameObject.Find("Loading Label");
            if (loadingLabel != null)
            {
                Destroy(loadingLabel);
            }

            BuildButton("Start New Game Button", "START NEW GAME", startButtonCenter, buttonSize, primaryButtonResourcePath);
            BuildButton("Load Existing Game Button", "LOAD EXISTING GAME", loadButtonCenter, buttonSize, primaryButtonResourcePath);
        }

        private void BuildButton(string objectName, string label, Vector2 center, Vector2 size, string resourcePath)
        {
            var sprite = LoadSprite(resourcePath);
            if (sprite != null)
            {
                var shadow = new GameObject(objectName + " Shadow", typeof(SpriteRenderer));
                dynamicObjects.Add(shadow);
                shadow.transform.position = new Vector3(center.x + 0.04f, center.y - 0.05f, -0.5f);

                var shadowRenderer = shadow.GetComponent<SpriteRenderer>();
                shadowRenderer.sprite = sprite;
                shadowRenderer.color = new Color(0, 0, 0, 0.55f);
                shadowRenderer.sortingOrder = 1;

                var button = new GameObject(objectName, typeof(SpriteRenderer));
                dynamicObjects.Add(button);
                button.transform.position = new Vector3(center.x, center.y, -1);

                var renderer = button.GetComponent<SpriteRenderer>();
                renderer.sprite = sprite;
                renderer.sortingOrder = 2;

                if (sprite.bounds.size.x > 0 && sprite.bounds.size.y > 0)
                {
                    button.transform.localScale = new Vector3(
                        size.x / sprite.bounds.size.x,
                        size.y / sprite.bounds.size.y,
                        1);
                    shadow.transform.localScale = button.transform.localScale;
                }
            }

            BuildButtonText(label + " Shadow", label, new Vector3(center.x + 0.035f, center.y - 0.035f, -2.1f), Color.black, size);
            BuildButtonText(label, label, new Vector3(center.x, center.y + 0.02f, -2.2f), Color.white, size);
        }

        private void BuildButtonText(string objectName, string label, Vector3 position, Color color, Vector2 size)
        {
            var textObject = new GameObject(objectName, typeof(TextMesh));
            dynamicObjects.Add(textObject);
            textObject.transform.position = position;

            var text = textObject.GetComponent<TextMesh>();
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.fontSize = 64;
            text.characterSize = size.x < 2f ? 0.036f : 0.058f;
            text.color = color;
            text.text = label;

            var renderer = textObject.GetComponent<MeshRenderer>();
            renderer.sortingOrder = color == Color.black ? 4 : 5;
        }

        private void HandlePointer(Vector3 worldPosition)
        {
            var point = new Vector2(worldPosition.x, worldPosition.y);
            if (state == MenuState.MainMenu)
            {
                if (IsInsideButton(point, startButtonCenter, buttonSize))
                {
                    TryStartNewGame();
                    return;
                }

                if (IsInsideButton(point, loadButtonCenter, buttonSize))
                {
                    TryLoadExistingGame();
                }

                return;
            }

            if (state == MenuState.ResetWarning)
            {
                if (IsInsideButton(point, confirmButtonCenter, smallButtonSize))
                {
                    StartNewGame();
                    return;
                }

                if (IsInsideButton(point, cancelButtonCenter, smallButtonSize))
                {
                    ShowMenu();
                }

                return;
            }

            if (state == MenuState.NoSaveWarning)
            {
                ShowMenu();
            }
        }

        private bool IsInsideButton(Vector2 point, Vector2 center, Vector2 size)
        {
            var halfSize = size * 0.5f;
            return point.x >= center.x - halfSize.x
                && point.x <= center.x + halfSize.x
                && point.y >= center.y - halfSize.y
                && point.y <= center.y + halfSize.y;
        }

        private void TryStartNewGame()
        {
            if (SimpleSaveService.HasSave())
            {
                ShowResetWarning();
                return;
            }

            StartNewGame();
        }

        private void StartNewGame()
        {
            SimpleSaveService.StartNewGame();
            SceneManager.LoadScene(nextSceneName);
        }

        private void TryLoadExistingGame()
        {
            var save = SimpleSaveService.Load();
            if (save == null)
            {
                ShowNoSaveWarning();
                return;
            }

            SceneManager.LoadScene(string.IsNullOrEmpty(save.currentScene) ? nextSceneName : save.currentScene);
        }

        private void ShowResetWarning()
        {
            state = MenuState.ResetWarning;
            ClearDynamicObjects();
            BuildTextLine("RESET PROGRESS", new Vector3(0, -0.52f, -2), 0.06f, 64, new Color(1f, 0.92f, 0.45f));
            BuildTextLine("THIS WILL DELETE YOUR LOCAL PROTOTYPE SAVE.", new Vector3(0, -0.95f, -2), 0.04f, 44, Color.white);
            BuildButton("Confirm Reset Button", "YES", confirmButtonCenter, smallButtonSize, primaryButtonResourcePath);
            BuildButton("Cancel Reset Button", "NO", cancelButtonCenter, smallButtonSize, cancelButtonResourcePath);
        }

        private void ShowNoSaveWarning()
        {
            state = MenuState.NoSaveWarning;
            ClearDynamicObjects();
            BuildTextLine("NO SAVED GAME", new Vector3(0, -0.65f, -2), 0.06f, 64, new Color(1f, 0.92f, 0.45f));
            BuildTextLine("START A NEW GAME TO CONTINUE.", new Vector3(0, -1.1f, -2), 0.04f, 44, Color.white);
            BuildTextLine("PRESS ENTER, SPACE, OR CLICK TO GO BACK.", new Vector3(0, -1.65f, -2), 0.035f, 38, new Color(0.75f, 1f, 0.78f));
        }

        private void BuildTextLine(string content, Vector3 position, float characterSize, int fontSize, Color color)
        {
            var label = new GameObject(content, typeof(TextMesh));
            dynamicObjects.Add(label);
            label.transform.position = position;

            var text = label.GetComponent<TextMesh>();
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.fontSize = fontSize;
            text.characterSize = characterSize;
            text.color = color;
            text.text = content;

            var renderer = label.GetComponent<MeshRenderer>();
            renderer.sortingOrder = 5;
        }

        private void ClearDynamicObjects()
        {
            foreach (var target in dynamicObjects)
            {
                if (target != null)
                {
                    Destroy(target);
                }
            }

            dynamicObjects.Clear();
        }

        private bool IsConfirmKeyPressed()
        {
            return Input.GetKeyDown(KeyCode.Return)
                || Input.GetKeyDown(KeyCode.KeypadEnter)
                || Input.GetKeyDown(KeyCode.Space);
        }

        private bool IsCancelKeyPressed()
        {
            return Input.GetKeyDown(KeyCode.Escape)
                || Input.GetKeyDown(KeyCode.Backspace);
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
