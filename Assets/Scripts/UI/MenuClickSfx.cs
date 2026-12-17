using PirateQuest.Core;
using UnityEngine;
using UnityEngine.UI;

namespace PirateQuest.UI
{
    public sealed class MenuClickSfx : MonoBehaviour
    {
        private void Start()
        {
            foreach (Button button in GetComponentsInChildren<Button>(true))
            {
                button.onClick.AddListener(PlayConfirm);
            }
        }

        private void PlayConfirm()
        {
            AudioManager.Play(SfxId.MenuConfirm);
        }
    }
}
