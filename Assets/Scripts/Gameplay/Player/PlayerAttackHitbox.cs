using System;
using PirateQuest.Core.Combat;
using UnityEngine;
using System.Collections.Generic;
namespace PirateQuest.Gameplay.Player
{
    public sealed class PlayerAttackHitbox : MonoBehaviour
    {
        [SerializeField] private Collider2D hitboxCollider;
        [SerializeField] private LayerMask targetLayers;
        [SerializeField] private int damage = 20;
        private readonly HashSet<IDamageable> damagedTargets = new HashSet<IDamageable>();
        public event Action<Collider2D> Hit;

        private void Awake()
        {
            hitboxCollider.enabled = false;
        }

        public void Open()
        {
            damagedTargets.Clear();
            hitboxCollider.enabled = true;
        }

        public void Close()
        {
            hitboxCollider.enabled = false;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (((1 << other.gameObject.layer) & targetLayers) == 0)
            {
                return;
            }

            IDamageable damageable = other.GetComponentInParent<IDamageable>();
            if (damageable == null)
            {
                return;
            }
            if (!damagedTargets.Add(damageable))
            {
                return;
            }
            damageable.TakeDamage(damage, transform.position);
            Hit?.Invoke(other);
        }
    }
}
