using PirateQuest.Core;
using PirateQuest.Gameplay.Player;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PirateQuest.UI
{
    public sealed class PlayerHUD : MonoBehaviour
    {
        [Header("引用")]
        [SerializeField] private Image healthFill;
        [SerializeField] private TMP_Text coinText;

        private PlayerHealth playerHealth;
        private GameManager gameManager;

        private void Start()
        {
            playerHealth = FindObjectOfType<PlayerHealth>();
            playerHealth.HealthChanged += OnHealthChanged;
            OnHealthChanged(playerHealth.CurrentHealth, PlayerHealth.MaxHealth);

            gameManager = GameManager.Instance;
            gameManager.CoinsChanged += OnCoinsChanged;
            OnCoinsChanged(gameManager.Coins);
        }

        private void OnDestroy()
        {
            playerHealth.HealthChanged -= OnHealthChanged;
            gameManager.CoinsChanged -= OnCoinsChanged;
        }

        private void OnHealthChanged(int current, int max)
        {
            healthFill.fillAmount = current / (float)max;
        }

        private void OnCoinsChanged(int value)
        {
            coinText.text = value.ToString();
        }
    }
}
