using UnityEngine;
using UnityEngine.SceneManagement;

namespace PirateQuest.Core
{
    public sealed class AreaAutoSave : MonoBehaviour
    {
        [SerializeField] private Transform player;

        private void Start()
        {
            if (GameManager.Instance == null)
            {
                return;
            }

            int sceneIndex = SceneManager.GetActiveScene().buildIndex;
            GameManager.Instance.SetCurrentArea(sceneIndex);
            GameManager.Instance.SaveNow();
        }
    }
}
