using PirateQuest.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PirateQuest.UI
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
