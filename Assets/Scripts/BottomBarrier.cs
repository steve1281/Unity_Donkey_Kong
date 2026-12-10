using UnityEngine;

namespace DonkeyKong
{
    public class BottomBarrier : MonoBehaviour
    {
        private void OnTriggerEnter2D(Collider2D collision)
        {
            GameManager.Instance.BarrelEscaped();
            Destroy(collision.gameObject);
        }
    }
}
