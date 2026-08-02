using UnityEngine;
using UnityEngine.SceneManagement;

namespace ZombieBattles.Presentation.Scenes
{
    public sealed class AppStartup : MonoBehaviour
    {
        private const string ProvisionalStartScreenName = "ProvisionalStartScreen";

        [SerializeField] private string startScreenName = ProvisionalStartScreenName;

        private void Awake()
        {
            EnsureBootCamera();
            LoadStartScreen();
        }

        public void LoadStartScreen()
        {
            if (string.IsNullOrWhiteSpace(startScreenName))
            {
                Debug.LogWarning("No start screen name was configured.");
                return;
            }

            SceneManager.LoadScene(startScreenName);
        }

        private void EnsureBootCamera()
        {
            if (Camera.main != null)
            {
                return;
            }

            var cameraObject = new GameObject("Boot Camera", typeof(Camera), typeof(AudioListener));
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0, 0, -10);

            var camera = cameraObject.GetComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Color.black;
            camera.orthographic = true;
            camera.orthographicSize = 3.2f;
        }
    }
}
