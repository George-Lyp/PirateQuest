using UnityEngine;

namespace PirateQuest.Core.Combat
{
    public interface IDamageable
    {
        void TakeDamage(int damage,Vector2 sourcePosition);
    }
}
