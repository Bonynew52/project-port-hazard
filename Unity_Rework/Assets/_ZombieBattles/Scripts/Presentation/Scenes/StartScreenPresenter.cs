using UnityEngine;
using UnityEngine.SceneManagement;

namespace ZombieBattles.Presentation.Scenes
{
    public sealed class StartScreenPresenter : MonoBehaviour
    {
        [SerializeField] private string splashResourcePath = "StartScreen/splashPage_iphone";
        [SerializeField] private string nextSceneName = "ProvisionalTutorial";

        private void Awake()
        {
            BuildScreen();
        }

        private void Update()
        {
            if (Input.anyKeyDown || Input.GetMouseButtonDown(0) || Input.touchCount > 0)
            {
                SceneManager.LoadScene(nextSceneName);
            }
        }

        private void BuildScreen()
        {
            EnsureCamera();
            BuildSplash();
            BuildLabel();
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

        private void BuildLabel()
        {
            var label = new GameObject("Provisional Label", typeof(TextMesh));
            label.transform.position = new Vector3(0, -2.75f, -1);

            var text = label.GetComponent<TextMesh>();
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.fontSize = 48;
            text.characterSize = 0.045f;
            text.color = new Color(1f, 0.92f, 0.45f);
            text.text = "Toca o presiona una tecla para comenzar";
        }

        private Sprite LoadSplashSprite()
        {
            var texture = Resources.Load<Texture2D>(splashResourcePath);
            if (texture == null)
            {
                Debug.LogWarning($"Could not load start screen texture at Resources/{splashResourcePath}.");
                return null;
            }

            var rect = new Rect(0, 0, texture.width, texture.height);
            return Sprite.Create(texture, rect, new Vector2(0.5f, 0.5f), 100f);
        }
    }
}
