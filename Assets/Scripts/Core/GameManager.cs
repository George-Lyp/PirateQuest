using System;
using UnityEngine;

namespace PirateQuest.Core
{
    public sealed class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }
        private int coins;
        public int Coins => coins;
        public event Action<int> CoinsChanged;
        private void Awake()
        {
            Instance = this;
        }
        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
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
    }
}
