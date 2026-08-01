using UnityEngine;

namespace ZombieBattles.Core
{
    public sealed class EnemyChaser : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 2.4f;
        [SerializeField] private int contactDamage = 10;
        [SerializeField] private float damageCooldown = 1f;

        private Transform target;
        private float nextDamageTime;

        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
        }

        private void Update()
        {
            if (target == null)
            {
                return;
            }

            Vector3 direction = target.position - transform.position;
            direction.z = 0f;

            if (direction.sqrMagnitude <= 0.01f)
            {
                return;
            }

            transform.position += direction.normalized * moveSpeed * Time.deltaTime;
        }

        private void OnTriggerStay2D(Collider2D collision)
        {
            if (Time.time < nextDamageTime || !collision.TryGetComponent(out PlayerHealth health))
            {
                return;
            }

            health.TakeDamage(contactDamage);
            nextDamageTime = Time.time + damageCooldown;
        }
    }
}
