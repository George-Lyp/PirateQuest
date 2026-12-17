using PirateQuest.Core;
using PirateQuest.Gameplay.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PirateQuest.UI
{
    public sealed class GameOverPanel : MonoBehaviour
    {
        [SerializeField] private GameObject panelRoot;
        [SerializeField] private PixelNumber scoreNumber;
        [SerializeField] private PlayerHealth playerHealth;
        [SerializeField] private PlayerController playerController;
        [SerializeField] private PlayerCombat playerCombat;

        private void Start()
        {
            if (panelRoot != null) panelRoot.SetActive(false);
            if (playerHealth == null) playerHealth = FindObjectOfType<PlayerHealth>();
            if (playerHealth != null) playerHealth.Died += OnPlayerDied;
        }

        private void OnDestroy()
        {
            if (playerHealth != null) playerHealth.Died -= OnPlayerDied;
        }

        private void OnPlayerDied()
        {
            Time.timeScale = 0f;
            if (playerController != null) playerController.enabled = false;
            if (playerCombat != null) playerCombat.enabled = false;

            if (scoreNumber != null && GameManager.Instance != null)
            {
                scoreNumber.SetValue(GameManager.Instance.Coins);
            }

            if (panelRoot != null) panelRoot.SetActive(true);
            AudioManager.Play(SfxId.GameOver);
        }

        public void Retry()
        {
            Time.timeScale = 1f;
            if (GameManager.Instance != null)
            {
                GameManager.Instance.ResetRunStats();
            }
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        public void ReturnToMainMenu()
        {
            Time.timeScale = 1f;
            if (GameManager.Instance != null) GameManager.Instance.ReturnToMainMenu();
        }
    }
}
