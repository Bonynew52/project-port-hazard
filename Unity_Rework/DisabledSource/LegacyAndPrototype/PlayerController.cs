using UnityEngine;

namespace ZombieBattles.Core
{
    public sealed class PlayerController : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 6f;
        [SerializeField] private Vector2 movementBounds = new(4.15f, 2.15f);

        private void Update()
        {
            Vector2 input = new(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            Vector2 movement = Vector2.ClampMagnitude(input, 1f) * moveSpeed * Time.deltaTime;
            Vector3 nextPosition = transform.position + new Vector3(movement.x, movement.y, 0f);

            nextPosition.x = Mathf.Clamp(nextPosition.x, -movementBounds.x, movementBounds.x);
            nextPosition.y = Mathf.Clamp(nextPosition.y, -movementBounds.y, movementBounds.y);
            transform.position = nextPosition;
        }
    }
}
