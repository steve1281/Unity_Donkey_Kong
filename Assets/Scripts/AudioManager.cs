using UnityEngine;

namespace DonkeyKong
{
    public class AudioManager : MonoBehaviour
    {
        [Header("Death SFX")]
        [SerializeField] private AudioClip deathClip;
        [SerializeField][Range(0, 1f)] private float deathVolume = 0.5f;   //0 to 1

        [Header("Jump SFX")]
        [SerializeField] private AudioClip jumpClip;
        [SerializeField][Range(0, 1f)] private float jumpVolume = 0.5f;   //0 to 1

        [Header("Success SFX")]
        [SerializeField] private AudioClip successClip;
        [SerializeField][Range(0, 1f)] private float successVolume = 0.5f;   //0 to 1

        private static AudioManager instance;
        public static AudioManager Instance { get => instance; private set => instance = value; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }


        public void PlayDeathSFX()
        {
            if (deathClip == null) return;
            AudioSource.PlayClipAtPoint(deathClip,
                Camera.main.transform.position,
                deathVolume);
        }

        public void PlayJumpSFX()
        {
            if (jumpClip == null) return;
            AudioSource.PlayClipAtPoint(jumpClip, 
                Camera.main.transform.position, 
                jumpVolume);
        }
        public void PlaySuccessSFX()
        {
            if (successClip == null) return;
            AudioSource.PlayClipAtPoint(successClip, 
                Camera.main.transform.position, 
                successVolume);
        }



        
    }
}
