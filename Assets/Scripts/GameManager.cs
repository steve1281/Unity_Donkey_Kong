using UnityEngine;

namespace DonkeyKong
{
    public class GameManager : MonoBehaviour
    {
        private int lives = 3;
        private int score = 0;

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
            // .. load level ... @todo
        }
        public void LevelComplete()
        {
            Debug.Log("GameManager::LevelComplete called.");
            score += 1000; // apply level bonus

            // ... load next level ... @todo

        }
        public void LevelFailed()
        {
            Debug.Log("GameManager::LevelFailed called.");
            lives--; 
            if (lives <=0)
            {
                // game over
                NewGame();
            } else
            {
                // ... reload current level 
            }
        }

    }
    
}
