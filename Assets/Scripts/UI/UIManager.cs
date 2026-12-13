using UnityEngine;

namespace PirateQuest.UI
{
    public sealed class UIManager : MonoBehaviour
    {
        [Header("面板")]
        [SerializeField] private GameObject mainMenuPanel;
        [SerializeField] private GameObject settingsPanel;
        [SerializeField] private GameObject infoPanel;

        private void Awake()
        {
            ShowMainMenu();
        }

        public void ShowMainMenu()
        {
            SetActive(settingsPanel, false);
            SetActive(infoPanel, false);
            SetActive(mainMenuPanel, true);
        }

        public void OpenSettings()
        {
            SetActive(settingsPanel, true);
            SetActive(mainMenuPanel, false);
        }

        public void CloseSettings()
        {
            SetActive(settingsPanel, false);
            SetActive(mainMenuPanel, true);
        }

        public void OpenInfo()
        {
            SetActive(infoPanel, true);
            SetActive(mainMenuPanel, false);
        }

        public void CloseInfo()
        {
            SetActive(infoPanel, false);
            SetActive(mainMenuPanel, true);
        }

        public void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private static void SetActive(GameObject target, bool value)
        {
            if (target != null)
            {
                target.SetActive(value);
            }
        }
    }
}
