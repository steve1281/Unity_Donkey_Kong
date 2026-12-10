using UnityEngine;

namespace DonkeyKong
{
    public class Barrel : MonoBehaviour
    {
        private Rigidbody2D rigidbody;
        [SerializeField] private float speed = 1f;

        private void Awake()
        {
            rigidbody = GetComponent<Rigidbody2D>();
        }
        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.gameObject.layer == Layers.Ground)
            {
                //Debug.Log("Barrel::onCollisionEnter2D  apply a force.");
                // note: .right refers to the direction of the red vector. 
                // we rotated the platforms so the red vector points
                // downhill.
                rigidbody.AddForce(collision.transform.right * speed, ForceMode2D.Impulse);

            }
        }
    }
}
