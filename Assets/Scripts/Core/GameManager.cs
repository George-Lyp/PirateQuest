using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PirateQuest.Core
{
    public sealed class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public const int MainMenuSceneIndex = 1;
        public const int FirstAreaSceneIndex = 2;

        private int coins;
        private int currentArea;
        private bool dashUnlocked;
        private float runStartTime;
        private bool mapFragmentCollected;

        public int Coins => coins;
        public int CurrentArea => currentArea;
        public bool DashUnlocked => dashUnlocked;
        public float ElapsedTime => Time.time - runStartTime;
        public bool MapFragmentCollected => mapFragmentCollected;

        public Vector2 PendingSpawnPosition { get; private set; }
        public bool HasPendingSpawn { get; private set; }

        public event Action<int> CoinsChanged;

        private void Awake()
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            currentArea = FirstAreaSceneIndex;
            runStartTime = Time.time;
        }
        public void BeginNewRun()
        {
            SaveSystem.Delete();
            coins = 0;
            mapFragmentCollected = false;
            dashUnlocked = false;
            currentArea = FirstAreaSceneIndex;
            runStartTime = Time.time;
            HasPendingSpawn = false;
            CoinsChanged?.Invoke(coins);
        }

        public void BeginFromSave(SaveData data)
        {
            coins = 0;
            mapFragmentCollected = false;
            currentArea = data.AreaIndex;
            runStartTime = Time.time;
            dashUnlocked = currentArea >= FirstAreaSceneIndex + 2;
            CoinsChanged?.Invoke(coins);
        }

        public void SetCurrentArea(int areaIndex)
        {
            currentArea = areaIndex;
            dashUnlocked = currentArea >= FirstAreaSceneIndex + 2;
            mapFragmentCollected = false;
        }

        public void UnlockDash()
        {
            dashUnlocked = true;
        }

        public void AddCoins(int amount)
        {
            if (amount == 0)
            {
                return;
            }

            coins = Mathf.Max(coins + amount, 0);
            CoinsChanged?.Invoke(coins);
        }
        public void CollectMapFragment()
        {
            mapFragmentCollected = true;
        }
        public void ResetRunStats()
        {
            coins = 0;
            mapFragmentCollected = false;
            dashUnlocked = currentArea >= FirstAreaSceneIndex + 2;
            CoinsChanged?.Invoke(coins);
        }
        public void SaveNow()
        {
            SaveSystem.Save(currentArea);
        }

        public void ReturnToMainMenu()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(MainMenuSceneIndex);
        }
        /*
        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }
        */

    }
}
