using PirateQuest.Core;
using PirateQuest.Gameplay.Player;
using UnityEngine;

namespace PirateQuest.Gameplay.Items
{
    public enum PickupType
    {
        Coin,
        Diamond,
        MapFragment,
        Dash,
        Heal,
    }

    public sealed class PickupItem : MonoBehaviour
    {
        [SerializeField] private PickupType type = PickupType.Coin;
        [SerializeField] private int amount = 1;
        [SerializeField] private string hitStateName = "Coin_Hit";
        [SerializeField] private float destroyDelay = 0.5f;

        private Animator animator;
        private Collider2D triggerCollider;
        private bool collected;

        private void Awake()
        {
            animator = GetComponent<Animator>();
            triggerCollider = GetComponent<Collider2D>();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (collected || !other.CompareTag("Player"))
            {
                return;
            }

            collected = true;
            triggerCollider.enabled = false;

            switch (type)
            {
                case PickupType.Coin:
                case PickupType.Diamond:
                    GameManager.Instance.AddCoins(amount);
                    break;
                case PickupType.MapFragment:
                    GameManager.Instance.CollectMapFragment();
                    break;
                case PickupType.Dash:
                    GameManager.Instance.UnlockDash();
                    break;
                case PickupType.Heal:
                    PlayerHealth health = other.GetComponent<PlayerHealth>();
                    health.Heal(PlayerHealth.MaxHealth / 2);
                    break;
            }
            animator.Play(hitStateName, 0, 0f);
            AudioManager.Play(type == PickupType.Dash ? SfxId.PickupDash : SfxId.PickupItem);
            Destroy(gameObject, destroyDelay);
        }
    }
}
