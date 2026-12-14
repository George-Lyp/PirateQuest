using UnityEngine;
using UnityEngine.Audio;
using PirateQuest.UI;

namespace PirateQuest.Core
{
    public sealed class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [SerializeField] private AudioMixer mixer;
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource sfxSource;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            float master = PlayerPrefs.GetFloat(SettingsPanelKeys.MasterVolume, 0.8f);
            bool musicOn = PlayerPrefs.GetInt(SettingsPanelKeys.MusicOn, 1) == 1;
            bool sfxOn = PlayerPrefs.GetInt(SettingsPanelKeys.SfxOn, 1) == 1;

            SetMasterVolume(master);
            SetMusicMuted(!musicOn);
            SetSfxMuted(!sfxOn);
        }

        public void PlayMusic(AudioClip clip)
        {
            if (clip == null || musicSource == null) return;
            if (musicSource.clip == clip && musicSource.isPlaying) return;

            musicSource.clip = clip;
            musicSource.loop = true;
            musicSource.Play();
        }

        public void StopMusic()
        {
            if (musicSource != null) musicSource.Stop();
        }

        public void PlaySfx(AudioClip clip, float volume = 1f)
        {
            if (clip == null || sfxSource == null) return;
            sfxSource.PlayOneShot(clip, volume);
        }

        public void SetMasterVolume(float value01) => ApplyDb(SettingsPanelKeys.MasterMixer, value01);
        public void SetMusicMuted(bool muted) => ApplyDb(SettingsPanelKeys.MusicMixer, muted ? 0f : 1f);
        public void SetSfxMuted(bool muted) => ApplyDb(SettingsPanelKeys.SfxMixer, muted ? 0f : 1f);
 
        private void ApplyDb(string parameter, float value01)
        {
            if (mixer == null) return;
            float clamped = Mathf.Clamp(value01, 0.0001f, 1f);
            mixer.SetFloat(parameter, Mathf.Log10(clamped) * 20f);
        }
    }
}
