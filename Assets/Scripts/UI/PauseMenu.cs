using PirateQuest.Core;
using PirateQuest.Gameplay.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PirateQuest.UI
{
    public sealed class PauseMenu : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private PlayerInput playerInput;
        [SerializeField] private PlayerController playerController;
        [SerializeField] private PlayerCombat playerCombat;

        private InputAction pauseAction;
        private bool isPaused;

        private void Start()
        {
            if (panel != null) panel.SetActive(false);

            if (playerInput == null)
            {
                return;
            }

            pauseAction = playerInput.actions.FindAction("Pause", false);

            if (pauseAction != null)
            {
                pauseAction.performed += OnPausePerformed;
            }
        }

        private void OnDestroy()
        {
            if (pauseAction != null)
            {
                pauseAction.performed -= OnPausePerformed;
            }
        }

        private void OnPausePerformed(InputAction.CallbackContext context)
        {
            Toggle();
        }

        public void Toggle()
        {
            if (isPaused) Resume();
            else Pause();
        }

        public void Pause()
        {
            if (isPaused) return;

            isPaused = true;
            Time.timeScale = 0f;
            SetGameplayEnabled(false);
            if (panel != null) panel.SetActive(true);
        }

        public void Resume()
        {
            if (!isPaused) return;

            isPaused = false;
            Time.timeScale = 1f;
            SetGameplayEnabled(true);
            if (panel != null) panel.SetActive(false);
        }

        private void SetGameplayEnabled(bool value)
        {
            if (playerController != null) playerController.enabled = value;
            if (playerCombat != null) playerCombat.enabled = value;
        }

        public void SaveAndReturnToMenu()
        {
            Resume();

            if (GameManager.Instance != null && playerController != null)
            {
                GameManager.Instance.SaveNow(playerController.transform.position);
                GameManager.Instance.ReturnToMainMenu();
            }
        }

        private void OnDisable()
        {
            Time.timeScale = 1f;
        }
    }
}
