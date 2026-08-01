using UnityEngine;

namespace ZombieBattles.Core
{
    public sealed class GameBootstrap : MonoBehaviour
    {
        [SerializeField] private string startState = "Boot";

        public string StartState => startState;

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
            Debug.Log($"ZombieBattles rework started in state: {startState}");
        }
    }
}
