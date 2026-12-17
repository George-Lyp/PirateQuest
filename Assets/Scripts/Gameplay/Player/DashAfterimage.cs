using UnityEngine;

namespace PirateQuest.Gameplay.Player
{
    public sealed class DashAfterimage : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer sourceRenderer;
        [SerializeField] private Color ghostColor = new Color(0.6f, 0.85f, 1f, 0.55f);
        [SerializeField] private float spawnInterval = 0.03f;
        [SerializeField] private float ghostLife = 0.18f;

        private float spawnTimer;
        private bool emitting;

        public void BeginEmit()
        {
            SetEmitting(true);
        }

        public void EndEmit()
        {
            SetEmitting(false);
        }

        public void SetEmitting(bool value)
        {
            if (emitting == value)
            {
                return;
            }

            emitting = value;
            if (value)
            {
                spawnTimer = 0f;
            }
        }

        private void Update()
        {
            if (!emitting)
            {
                return;
            }

            spawnTimer -= Time.deltaTime;
            if (spawnTimer > 0f)
            {
                return;
            }

            spawnTimer = spawnInterval;
            SpawnGhost();
        }

        private void SpawnGhost()
        {
            if (sourceRenderer == null || sourceRenderer.sprite == null)
            {
                return;
            }

            var go = new GameObject("DashGhost");
            go.transform.SetPositionAndRotation(transform.position, transform.rotation);
            go.transform.localScale = transform.localScale;

            SpriteRenderer ghostRenderer = go.AddComponent<SpriteRenderer>();
            ghostRenderer.sprite = sourceRenderer.sprite;
            ghostRenderer.flipX = sourceRenderer.flipX;
            ghostRenderer.sortingLayerID = sourceRenderer.sortingLayerID;
            ghostRenderer.sortingOrder = sourceRenderer.sortingOrder - 1;
            ghostRenderer.color = ghostColor;

            DashGhost ghost = go.AddComponent<DashGhost>();
            ghost.life = ghostLife;
        }
    }
}
