using PirateQuest.Core.Combat;
using UnityEngine;

namespace PirateQuest.Gameplay.Combat
{
    public sealed class ContactDamage : MonoBehaviour
    {
        [SerializeField] private int damage = 20;
        [SerializeField] private LayerMask targetLayers;

        private void OnTriggerStay2D(Collider2D other)
        {
            if (other.isTrigger)
            {
                return;
            }

            if (((1 << other.gameObject.layer) & targetLayers) == 0)
            {
                return;
            }

            IDamageable damageable = other.GetComponentInParent<IDamageable>();
            if (damageable != null)
            {
                damageable.TakeDamage(damage, transform.position);
            }
        }
    }
}
