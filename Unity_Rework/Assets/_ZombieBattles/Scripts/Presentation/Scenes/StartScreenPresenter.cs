using UnityEngine;
using UnityEngine.UI;

namespace ZombieBattles.Presentation.Scenes
{
    public sealed class StartScreenPresenter : MonoBehaviour
    {
        [SerializeField] private string splashResourcePath = "StartScreen/splashPage_iphone";

        private void Awake()
        {
            BuildScreen();
        }

        private void BuildScreen()
        {
            var canvasObject = new GameObject("Start Screen Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(960, 640);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            var background = new GameObject("Legacy Splash", typeof(RectTransform), typeof(Image));
            background.transform.SetParent(canvasObject.transform, false);
            var backgroundRect = background.GetComponent<RectTransform>();
            backgroundRect.anchorMin = Vector2.zero;
            backgroundRect.anchorMax = Vector2.one;
            backgroundRect.offsetMin = Vector2.zero;
            backgroundRect.offsetMax = Vector2.zero;

            var image = background.GetComponent<Image>();
            image.color = Color.white;
            image.sprite = LoadSplashSprite();
            image.preserveAspect = true;

            var label = new GameObject("Provisional Label", typeof(RectTransform), typeof(Text));
            label.transform.SetParent(canvasObject.transform, false);
            var labelRect = label.GetComponent<RectTransform>();
            labelRect.anchorMin = new Vector2(0.5f, 0);
            labelRect.anchorMax = new Vector2(0.5f, 0);
            labelRect.pivot = new Vector2(0.5f, 0);
            labelRect.anchoredPosition = new Vector2(0, 28);
            labelRect.sizeDelta = new Vector2(720, 64);

            var text = label.GetComponent<Text>();
            text.alignment = TextAnchor.MiddleCenter;
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = 24;
            text.color = new Color(1f, 0.92f, 0.45f);
            text.text = "Pantalla inicial provisional";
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
