using UnityEngine;
using UnityEngine.InputSystem;

namespace PirateQuest.UI
{
    public sealed class TempStartHotkey : MonoBehaviour
    {
        [SerializeField] private MainMenuUI menu;

        private void Update()
        {
            if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                menu.OnPlay();
            }
        }
    }
}
