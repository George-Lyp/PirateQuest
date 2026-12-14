using PirateQuest.Core;
using UnityEngine;
using UnityEngine.UI;

namespace PirateQuest.UI
{
    public sealed class SettingsPanel : MonoBehaviour
    {
        private const float DefaultVolume = 0.8f;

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
            musicOn = PlayerPrefs.GetInt(SettingsPanelKeys.MusicOn, 1) == 1;
            sfxOn = PlayerPrefs.GetInt(SettingsPanelKeys.SfxOn, 1) == 1;

            float volume = PlayerPrefs.GetFloat(SettingsPanelKeys.MasterVolume, DefaultVolume);

            if (volumeSlider != null)
            {
                volumeSlider.SetValueWithoutNotify(volume);
            }

            RefreshIcons();
            ApplyVolumeToAudio(volume);
        }

        public void ToggleMusic()
        {
            musicOn = !musicOn;

            PlayerPrefs.SetInt(SettingsPanelKeys.MusicOn, musicOn ? 1 : 0);
            PlayerPrefs.Save();

            RefreshIcons();

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.SetMusicMuted(!musicOn);
            }
        }

        public void ToggleSfx()
        {
            sfxOn = !sfxOn;

            PlayerPrefs.SetInt(SettingsPanelKeys.SfxOn, sfxOn ? 1 : 0);
            PlayerPrefs.Save();

            RefreshIcons();

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.SetSfxMuted(!sfxOn);
            }
        }

        public void OnVolumeChanged(float value)
        {
            PlayerPrefs.SetFloat(SettingsPanelKeys.MasterVolume, value);
            PlayerPrefs.Save();

            ApplyVolumeToAudio(value);
        }

        private void ApplyVolumeToAudio(float volume)
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.SetMasterVolume(volume);
            }
        }

        private void RefreshIcons()
        {
            if (musicIcon != null && iconOn != null && iconOff != null)
            {
                musicIcon.sprite = musicOn ? iconOn : iconOff;
            }

            if (sfxIcon != null && iconOn != null && iconOff != null)
            {
                sfxIcon.sprite = sfxOn ? iconOn : iconOff;
            }
        }
    }
}
