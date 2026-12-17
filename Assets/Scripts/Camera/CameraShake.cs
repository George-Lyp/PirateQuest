using Cinemachine;
using UnityEngine;

namespace PirateQuest.Core
{
    public sealed class CameraShake : MonoBehaviour
    {
        [SerializeField] private CinemachineImpulseSource source;

        private static CameraShake instance;

        private void Awake()
        {
            instance = this;
        }

        public static void Shake(float force)
        {
            if (instance == null || instance.source == null)
            {
                return;
            }

            instance.source.GenerateImpulseWithForce(force);
        }
    }
}
