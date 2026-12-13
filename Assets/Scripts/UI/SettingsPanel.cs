using UnityEngine;
using UnityEngine.UI;

namespace PirateQuest.UI
{
    public sealed class SettingsPanel : MonoBehaviour
    {
        public const string MusicKey = "opt_music";
        public const string SfxKey = "opt_sfx";
        public const string VolumeKey = "opt_volume";

        [Header("引用")]
        [SerializeField] private Slider volumeSlider;
        [SerializeField] private Image musicIcon;
        [SerializeField] private Image sfxIcon;

        [Header("开关图标")]
        [SerializeField] private Sprite iconOn;
        [SerializeField] private Sprite iconOff;

        private bool musicOn;
        private bool sfxOn;

        private void OnEnable()
        {
            musicOn = PlayerPrefs.GetInt(MusicKey, 1) == 1;
            sfxOn = PlayerPrefs.GetInt(SfxKey, 1) == 1;

            if (volumeSlider != null)
            {
                volumeSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat(VolumeKey, 1f));
            }

            RefreshIcons();
        }

        public void ToggleMusic()
        {
            musicOn = !musicOn;
            PlayerPrefs.SetInt(MusicKey, musicOn ? 1 : 0);
            PlayerPrefs.Save();
            RefreshIcons();
        }

        public void ToggleSfx()
        {
            sfxOn = !sfxOn;
            PlayerPrefs.SetInt(SfxKey, sfxOn ? 1 : 0);
            PlayerPrefs.Save();
            RefreshIcons();
        }

        public void OnVolumeChanged(float value)
        {
            PlayerPrefs.SetFloat(VolumeKey, value);
            PlayerPrefs.Save();
        }

        private void RefreshIcons()
        {
            if (musicIcon != null && iconOn != null && iconOff != null)
                musicIcon.sprite = musicOn ? iconOn : iconOff;

            if (sfxIcon != null && iconOn != null && iconOff != null)
                sfxIcon.sprite = sfxOn ? iconOn : iconOff;
        }
    }
}
