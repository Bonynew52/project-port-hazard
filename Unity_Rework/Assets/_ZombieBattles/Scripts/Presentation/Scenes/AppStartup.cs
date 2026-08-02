using UnityEngine;
using UnityEngine.SceneManagement;

namespace ZombieBattles.Presentation.Scenes
{
    public sealed class AppStartup : MonoBehaviour
    {
        private const string ProvisionalStartScreenName = "ProvisionalStartScreen";

        [SerializeField] private string startScreenName = ProvisionalStartScreenName;

        private void Start()
        {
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
    }
}
