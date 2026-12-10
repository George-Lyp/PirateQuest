using UnityEngine;
using UnityEngine.SceneManagement;
using PirateQuest.Core;

namespace PirateQuest.UI
{
    public sealed class MainMenuUI : MonoBehaviour
    {
        public void OnPlay()
        {
            if (GameManager.Instance == null || ScreenFader.Instance == null)
            {
                return;
            }

            ScreenFader.Instance.FadeOutThen(StartRun);
        }

        private void StartRun()
        {
            if (SaveSystem.TryLoad(out SaveData data))
            {
                GameManager.Instance.BeginFromSave(data);
            }
            else
            {
                GameManager.Instance.BeginNewRun();
            }

            SceneManager.LoadScene(GameManager.Instance.CurrentArea);
        }

        /// <summary>QUIT：打包后退出程序，编辑器内停止播放。</summary>
        public void OnQuit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
