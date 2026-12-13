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

        public int Coins => coins;
        public int CurrentArea => currentArea;
        public bool DashUnlocked => dashUnlocked;
        public float ElapsedTime => Time.time - runStartTime;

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
            dashUnlocked = false;
            currentArea = FirstAreaSceneIndex;
            runStartTime = Time.time;
            HasPendingSpawn = false;
            CoinsChanged?.Invoke(coins);
        }

        public void BeginFromSave(SaveData data)
        {
            coins = data.Coins;
            dashUnlocked = data.DashUnlocked;
            currentArea = data.AreaIndex;
            runStartTime = Time.time;
            PendingSpawnPosition = data.Position;
            HasPendingSpawn = true;
            CoinsChanged?.Invoke(coins);
        }

        public void SetCurrentArea(int areaIndex)
        {
            currentArea = areaIndex;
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

        public void SaveNow(Vector2 playerPosition)
        {
            SaveSystem.Save(currentArea, playerPosition, coins, dashUnlocked);
        }

        public void ReturnToMainMenu()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(MainMenuSceneIndex);
        }
                // 待应用出生点只生效一次
        public void ConsumePendingSpawn()
        {
            HasPendingSpawn = false;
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
