using PirateQuest.Core;
using PirateQuest.Gameplay.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PirateQuest.UI
{
    public sealed class VictoryPanel : MonoBehaviour
    {
        [SerializeField] private GameObject panelRoot;
        [SerializeField] private PixelNumber scoreNumber;
        [SerializeField] private PlayerController playerController;
        [SerializeField] private PlayerCombat playerCombat;
        [SerializeField] private Key debugKey = Key.F9;

        private void Start()
        {
            if (panelRoot != null) panelRoot.SetActive(false);
        }

        private void Update()
        {
            if (Keyboard.current != null && Keyboard.current[debugKey].wasPressedThisFrame)
            {
                Show();
            }
        }

        public void Show()
        {
            Time.timeScale = 0f;
            if (playerController != null) playerController.enabled = false;
            if (playerCombat != null) playerCombat.enabled = false;

            if (scoreNumber != null && GameManager.Instance != null)
            {
                scoreNumber.SetValue(GameManager.Instance.Coins);
            }

            if (panelRoot != null) panelRoot.SetActive(true);
        }

        public void ReturnToMainMenu()
        {
            Time.timeScale = 1f;
            if (GameManager.Instance != null && playerController != null)
            {
                GameManager.Instance.SaveNow(playerController.transform.position);
                GameManager.Instance.ReturnToMainMenu();
            }
        }
    }
}
