using UnityEngine;
using UnityEngine.InputSystem;

namespace DonkeyKong
{
    public class Player : MonoBehaviour
    {

        [SerializeField] private float jumpStrength = 1.0f;
        [SerializeField] private float moveSpeed = 1.0f;


        private InputAction moveAction;
        private InputAction jumpAction;
        private Vector2 direction;


        private Rigidbody2D rigidbody;
        private void Awake()
        {
            rigidbody = GetComponent<Rigidbody2D>();
            moveAction = InputSystem.actions.FindAction("Move");
            jumpAction = InputSystem.actions.FindAction("Jump");
        }

        private void Update()
        {
            Vector2 input = moveAction.ReadValue<Vector2>();

            if (jumpAction.WasPressedThisFrame())
            {
                direction = Vector2.up * jumpStrength;
            } else
            {
                direction += Physics2D.gravity * Time.deltaTime;
            }
            direction.x = input.x * moveSpeed;
            direction.y = Mathf.Max(direction.y, -1f);

            //direction.y = input.y * moveSpeed;

            //Debug.Log($"Player::Update x:{direction.x}, y:{direction.y}");

            if (direction.x > 0f)
            {
                transform.eulerAngles = Vector3.zero;
            } else if (direction.x < 0f) 
            {
                transform.eulerAngles = new Vector3(0, 180f, 0); 
            }
        }

        private void FixedUpdate()
        {
            rigidbody.MovePosition(rigidbody.position + direction * Time.fixedDeltaTime);
        }

    }
}
