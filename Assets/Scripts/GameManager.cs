using UnityEngine;
using UnityEngine.SceneManagement;

namespace DonkeyKong
{
    public class GameManager : MonoBehaviour
    {
        private int lives = 3;
        private int score = 0;
        private int level = 0;


        private static GameManager instance;
        public static GameManager Instance { get => instance; private set => instance = value; }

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
        private void Start()
        {
            NewGame();
        }
        private void NewGame()
        {
            Debug.Log("GameManager::NewGame called.");

            lives = 3;
            score = 0;
            ScoreCanvas.Instance.SetScore(score);
            ScoreCanvas.Instance.SetLives(lives);
            LoadLevel(1);
            
        }
        public void LevelComplete()
        {
            AudioManager.Instance.PlaySuccessSFX();

            Debug.Log("GameManager::LevelComplete called.");
            score += 1000; // apply level bonus
            ScoreCanvas.Instance.SetScore(score);

            int nextlevel = level + 1;
            if (nextlevel < SceneManager.sceneCountInBuildSettings)
            {
                LoadLevel(nextlevel);
            } else
            {
                LoadLevel(1);
            }

        }
        public void LevelFailed()
        {
            AudioManager.Instance.PlayDeathSFX();

            Debug.Log("GameManager::LevelFailed called.");
            lives--;
            ScoreCanvas.Instance.SetLives(lives);

            if (lives <=0)
            {
                // game over
                NewGame();
            } else
            {
                // ... reload current level 
                LoadLevel(level);
            }
        }

        private async void LoadLevel(int index)
        {
            level = index;
            Camera camera = Camera.main;
            if (camera != null) // note: this will happen, in Preload
            {
                camera.cullingMask = 0;
            }
            await Awaitable.WaitForSecondsAsync(1f, destroyCancellationToken);
            SceneManager.LoadScene(level);

        }

        public void BarrelEscaped()
        {
            score += 10;
            ScoreCanvas.Instance.SetScore(score);
        }
    }
    
}
