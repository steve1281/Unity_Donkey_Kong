using UnityEngine;
using System.Collections;

namespace DonkeyKong
{
    public class Spawner : MonoBehaviour
    {
        [SerializeField] private GameObject prefab;
        [SerializeField] private float minTime=2f;
        [SerializeField] private float maxTime=4f;

        private void OnEnable()
        {
            StartCoroutine(Spawn());
        }
        private void OnDisable()
        {
            StopAllCoroutines();
        }
        private IEnumerator Spawn()
        {
            while (true)
            {
                float waitTime = Random.Range(minTime, maxTime);
                yield return new WaitForSecondsRealtime(waitTime);
                Instantiate(prefab, transform.position, Quaternion.identity);
            }
        }

    }
}
