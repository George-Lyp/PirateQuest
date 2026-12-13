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
            if (player == null || GameManager.Instance == null) return;

            if (GameManager.Instance.HasPendingSpawn)
            {
                player.position = GameManager.Instance.PendingSpawnPosition;
                Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
                if (rb != null) rb.velocity = Vector2.zero;
                GameManager.Instance.ConsumePendingSpawn();
            }

            int sceneIndex = SceneManager.GetActiveScene().buildIndex;
            if (GameManager.Instance.CurrentArea != sceneIndex)
            {
                GameManager.Instance.SetCurrentArea(sceneIndex);
            }

            GameManager.Instance.SaveNow(player.position);
        }
    }
}
