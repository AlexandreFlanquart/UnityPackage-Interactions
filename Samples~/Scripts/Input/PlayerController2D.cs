using UnityEngine;

namespace MyUnityPackage.Interactions.Samples
{
    public class PlayerController2D : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 5f;
        private Rigidbody2D rb;
        private Vector2 moveInput;

        void Start()
        {
            rb = GetComponent<Rigidbody2D>();
            InputManager.GetInstance().OnPressDirection += Move;
        }

        void OnDestroy()
        {
            if (InputManager.GetInstance() != null)
                InputManager.GetInstance().OnPressDirection -= Move;
        }

        private void Move(Vector2 direction)
        {
            // Normaliser pour éviter une diagonale plus rapide
            moveInput = direction.normalized;
        }

        void FixedUpdate()
        {
            rb.linearVelocity = moveInput * moveSpeed;
            // InputManager n'envoie rien quand la touche est relâchée
            moveInput = Vector2.zero;
        }
    }
}
