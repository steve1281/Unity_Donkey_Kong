using UnityEngine;
using TMPro;

namespace DonkeyKong
{
    public class ScoreCanvas : MonoBehaviour
    {
        [Header("UI Elements")]
        [SerializeField] private TextMeshProUGUI ScoreText;

        private static ScoreCanvas instance;
        public static ScoreCanvas Instance { get => instance; private set => instance = value; }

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

        public void SetScore(int score)
        {
            ScoreText.text = score.ToString("000000");
        }
    }
}
