using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PirateQuest.Core
{
    public sealed class BootLoader : MonoBehaviour
    {
        [SerializeField] private string mainMenuSceneName = "MainMenu";
        [SerializeField] private float bootDelay = 0.3f;
        private IEnumerator Start()
        {
            yield return new WaitForSecondsRealtime(bootDelay);
            SceneManager.LoadScene(mainMenuSceneName);
        }
    }
}
