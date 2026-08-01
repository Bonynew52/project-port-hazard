using UnityEngine;

namespace ZombieBattles.Core
{
    public sealed class RuntimeHud : MonoBehaviour
    {
        private PlayerHealth healthSource;
        private GUIStyle labelStyle;

        public void SetHealthSource(PlayerHealth health)
        {
            healthSource = health;
        }

        private void OnGUI()
        {
            if (healthSource == null)
            {
                return;
            }

            labelStyle ??= new GUIStyle(GUI.skin.label)
            {
                fontSize = 22,
                normal = { textColor = Color.white }
            };

            GUI.Label(new Rect(18f, 18f, 420f, 40f), $"2D Port Prototype | Health: {healthSource.CurrentHealth}/{healthSource.MaxHealth}", labelStyle);
        }
    }
}
