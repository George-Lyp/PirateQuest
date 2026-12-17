using System.Collections;
using PirateQuest.Core;
using PirateQuest.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PirateQuest.Core
{
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class AreaPortal : MonoBehaviour
    {
        [SerializeField] private VictoryPanel victoryPanel;
        private bool armed;
        private bool loading;

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                armed = true;
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (loading || !armed)
            {
                return;
            }

            if (!other.CompareTag("Player"))
            {
                return;
            }

            if (GameManager.Instance == null)
            {
                return;
            }
            if (!GameManager.Instance.MapFragmentCollected)
            {
                return;
            }

            StartCoroutine(LoadNextArea());
        }

        private IEnumerator LoadNextArea()
        {
            loading = true;

            int currentArea = SceneManager.GetActiveScene().buildIndex;
            int nextArea = currentArea + 1;

            if (currentArea < 0)
            {
                loading = false;
                yield break;
            }

            if (nextArea >= SceneManager.sceneCountInBuildSettings)
            {
                if (victoryPanel != null)
                {
                    victoryPanel.Show();
                }
                loading = false;
                yield break;
            }

            if (ScreenFader.Instance != null)
            {
                yield return ScreenFader.Instance.FadeOut();
            }

            GameManager.Instance.SetCurrentArea(nextArea);
            GameManager.Instance.SaveNow();
            SceneManager.LoadScene(nextArea);
        }
    }
}
