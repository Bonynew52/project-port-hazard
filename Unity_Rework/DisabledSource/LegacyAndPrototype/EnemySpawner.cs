using UnityEngine;

namespace ZombieBattles.Core
{
    public sealed class EnemySpawner : MonoBehaviour
    {
        private Transform target;
        private int startingEnemies;
        private Vector2 playAreaSize;
        private Sprite zombieSprite;

        public void Configure(Transform player, int enemyCount, Vector2 bounds, Sprite enemySprite)
        {
            target = player;
            startingEnemies = Mathf.Max(1, enemyCount);
            playAreaSize = bounds;
            zombieSprite = enemySprite;
        }

        private void Start()
        {
            for (int index = 0; index < startingEnemies; index++)
            {
                SpawnEnemy(index);
            }
        }

        private void SpawnEnemy(int index)
        {
            GameObject enemy = new($"Zombie {index + 1}");
            enemy.name = $"Zombie {index + 1}";
            enemy.transform.position = GetSpawnPoint(index);
            enemy.transform.localScale = new Vector3(0.34f, 0.34f, 1f);

            SpriteRenderer renderer = enemy.AddComponent<SpriteRenderer>();
            renderer.sprite = zombieSprite;
            renderer.sortingOrder = 8;

            CircleCollider2D collider = enemy.AddComponent<CircleCollider2D>();
            collider.isTrigger = true;
            collider.radius = 0.75f;

            EnemyChaser chaser = enemy.AddComponent<EnemyChaser>();
            chaser.SetTarget(target);
        }

        private Vector3 GetSpawnPoint(int index)
        {
            float angle = index * Mathf.PI * 2f / startingEnemies;
            float radiusX = playAreaSize.x * 0.38f;
            float radiusY = playAreaSize.y * 0.35f;
            return new Vector3(Mathf.Cos(angle) * radiusX, Mathf.Sin(angle) * radiusY, 0f);
        }
    }
}
