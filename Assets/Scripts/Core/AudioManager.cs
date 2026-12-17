using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using PirateQuest.UI;

namespace PirateQuest.Core
{
    public enum SfxId
    {
        Attack,
        Jump,
        Hurt,
        Dash,
        PickupItem,
        PickupDash,
        MenuConfirm,
        GameOver,
        Victory,
    }

    [Serializable]
    public sealed class SfxEntry
    {
        public SfxId id;
        public AudioClip clip;
        [Range(0f, 1f)] public float volume = 1f;
    }

    public sealed class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [SerializeField] private AudioMixer mixer;
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private SfxEntry[] sfxEntries;

        private Dictionary<SfxId, SfxEntry> sfxLookup;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            sfxLookup = new Dictionary<SfxId, SfxEntry>();
            foreach (SfxEntry entry in sfxEntries)
            {
                sfxLookup[entry.id] = entry;
            }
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

        public static void Play(SfxId id)
        {
            if (Instance == null)
            {
                return;
            }

            if (!Instance.sfxLookup.TryGetValue(id, out SfxEntry entry) || entry.clip == null)
            {
                return;
            }

            Instance.sfxSource.PlayOneShot(entry.clip, entry.volume);
        }

        public void PlayMusic(AudioClip clip)
        {
            if (clip == null || musicSource == null)
            {
                return;
            }

            if (musicSource.clip == clip && musicSource.isPlaying)
            {
                return;
            }

            musicSource.clip = clip;
            musicSource.loop = true;
            musicSource.Play();
        }

        public void StopMusic()
        {
            if (musicSource != null)
            {
                musicSource.Stop();
            }
        }

        public void PlaySfx(AudioClip clip, float volume = 1f)
        {
            if (clip == null || sfxSource == null)
            {
                return;
            }

            sfxSource.PlayOneShot(clip, volume);
        }

        public void SetMasterVolume(float value01) => ApplyDb(SettingsPanelKeys.MasterMixer, value01);
        public void SetMusicMuted(bool muted) => ApplyDb(SettingsPanelKeys.MusicMixer, muted ? 0f : 1f);
        public void SetSfxMuted(bool muted) => ApplyDb(SettingsPanelKeys.SfxMixer, muted ? 0f : 1f);

        private void ApplyDb(string parameter, float value01)
        {
            if (mixer == null)
            {
                return;
            }

            float clamped = Mathf.Clamp(value01, 0.0001f, 1f);
            mixer.SetFloat(parameter, Mathf.Log10(clamped) * 20f);
        }
    }
}
