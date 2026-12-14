using UnityEngine;
using PirateQuest.Core;

namespace PirateQuest.Audio
{
    public sealed class AreaBgm : MonoBehaviour
    {
        [SerializeField] private AudioClip bgm;

        private void Start()
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayMusic(bgm);
            }
        }
    }
}
