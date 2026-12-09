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

        private Collider2D collider;
        private Collider2D[] results;
        private ContactFilter2D filter;
        private bool grounded = false; 
        private bool climbing = false; 


        private Rigidbody2D rigidbody;
        private void Awake()
        {
            rigidbody = GetComponent<Rigidbody2D>();
            moveAction = InputSystem.actions.FindAction("Move");
            jumpAction = InputSystem.actions.FindAction("Jump");

            collider = GetComponent<Collider2D>();
            results = new Collider2D[4]; // how many things mario can collide with

        }

        private void Update()
        {
            CheckCollision();

            Vector2 input = moveAction.ReadValue<Vector2>();

            if (climbing)
            {
                direction.y = input.y * moveSpeed;
            }
            else
            {
                if (grounded && jumpAction.WasPressedThisFrame())
                {
                    direction = Vector2.up * jumpStrength;
                }
                else
                {
                    direction += Physics2D.gravity * Time.deltaTime;
                }
            }

            direction.x = input.x * moveSpeed;
            if (grounded) direction.y = Mathf.Max(direction.y, -1f);
            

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
        private void CheckCollision()
        {
            climbing = false;
            grounded = false;


            Vector2 size = collider.bounds.size;
            size.y += 0.1f; // make collider check a wee bit bigger
            size.x /= 2f;   // make collider check thinner

            int amount = Physics2D.OverlapBox(
                             transform.position,
                             size,
                             0f,
                             ContactFilter2D.noFilter,
                             results);

            for (int i = 0; i < amount; i++)
            {
                GameObject hit = results[i].gameObject;
                if (hit.layer == Layers.Ground)
                {
                    grounded = hit.transform.position.y 
                        < (transform.position.y - 0.5f);
                    Physics2D.IgnoreCollision(collider, results[i], !grounded);
                } else if (hit.layer == Layers.Ladder)
                {
                    climbing = true;
                }
            }

        }
    }
}
