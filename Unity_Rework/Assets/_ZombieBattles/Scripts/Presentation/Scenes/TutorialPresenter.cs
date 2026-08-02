using UnityEngine;
using UnityEngine.SceneManagement;

namespace ZombieBattles.Presentation.Scenes
{
    public sealed class TutorialPresenter : MonoBehaviour
    {
        [SerializeField] private string nextSceneName = "Main";

        private void Awake()
        {
            EnsureCamera();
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

        private void BuildText()
        {
            BuildTextLine("Tutorial pendiente", new Vector3(0, 0.35f, -2), 0.08f, 72, new Color(1f, 0.92f, 0.45f));
            BuildTextLine("Esperando el flujo definitivo.", new Vector3(0, -0.15f, -2), 0.05f, 48, Color.white);
            BuildTextLine("Toca o presiona una tecla para continuar.", new Vector3(0, -2.65f, -2), 0.042f, 44, new Color(0.75f, 1f, 0.78f));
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

    }
}
