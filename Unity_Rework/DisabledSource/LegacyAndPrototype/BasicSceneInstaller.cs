using UnityEngine;

namespace ZombieBattles.Core
{
    public sealed class BasicSceneInstaller : MonoBehaviour
    {
        [SerializeField] private Sprite farmBackground = null;
        [SerializeField] private Sprite battleHud = null;
        [SerializeField] private Sprite playerCard = null;
        [SerializeField] private Sprite zombieSprite = null;
        [SerializeField] private int startingZombies = 3;
        [SerializeField] private Vector2 playAreaSize = new(8.8f, 5.2f);

        private void Awake()
        {
            Application.targetFrameRate = 60;

            CreateCamera();
            CreateBackground();
            CreateHudFrame();
            CreatePlayBounds();
            GameObject player = CreatePlayer();
            CreateSpawner(player.transform);
            CreateHud(player.GetComponent<PlayerHealth>());
        }

        private void CreateCamera()
        {
            GameObject cameraObject = new("Main Camera");
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 3.2f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.08f, 0.11f, 0.08f);
            cameraObject.transform.position = new Vector3(0f, 0f, -10f);
            cameraObject.tag = "MainCamera";
        }

        private void CreateBackground()
        {
            GameObject background = CreateSprite("Legacy Farm Background", farmBackground, new Vector3(0f, 0.15f, 2f), 0);
            background.transform.localScale = new Vector3(1.65f, 1.65f, 1f);
        }

        private void CreateHudFrame()
        {
            GameObject hud = CreateSprite("Legacy Battle HUD", battleHud, new Vector3(0f, -2.55f, 0f), 20);
            hud.transform.localScale = new Vector3(4.5f, 1.35f, 1f);
        }

        private void CreatePlayBounds()
        {
            GameObject bounds = new("2D Play Area");
            BoxCollider2D collider = bounds.AddComponent<BoxCollider2D>();
            collider.size = playAreaSize;
            collider.isTrigger = true;
        }

        private GameObject CreatePlayer()
        {
            GameObject player = CreateSprite("Player Card", playerCard, new Vector3(-2.15f, -0.65f, 0f), 10);
            player.transform.localScale = new Vector3(0.42f, 0.42f, 1f);
            player.AddComponent<CircleCollider2D>().radius = 0.55f;
            player.AddComponent<PlayerHealth>();
            player.AddComponent<PlayerController>();
            return player;
        }

        private void CreateSpawner(Transform player)
        {
            GameObject spawnerObject = new("Zombie Spawner 2D");
            EnemySpawner spawner = spawnerObject.AddComponent<EnemySpawner>();
            spawner.Configure(player, startingZombies, playAreaSize, zombieSprite);
        }

        private static void CreateHud(PlayerHealth health)
        {
            GameObject hudObject = new("Runtime HUD");
            RuntimeHud hud = hudObject.AddComponent<RuntimeHud>();
            hud.SetHealthSource(health);
        }

        private static GameObject CreateSprite(string objectName, Sprite sprite, Vector3 position, int sortingOrder)
        {
            GameObject gameObject = new(objectName);
            gameObject.transform.position = position;

            SpriteRenderer renderer = gameObject.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = sortingOrder;
            return gameObject;
        }
    }
}
