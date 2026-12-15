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
            }

            animator.Play(hitStateName, 0, 0f);
            Destroy(gameObject, destroyDelay);
        }
    }
}
