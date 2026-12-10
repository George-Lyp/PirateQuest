using UnityEngine;

namespace PirateQuest.Core
{
    public struct SaveData
    {
        public int AreaIndex;
        public Vector2 Position;
        public int Coins;
        public bool DashUnlocked;
    }

    public static class SaveSystem
    {
        private const string KeyExists = "save_exists";
        private const string KeyArea = "save_area";
        private const string KeyX = "save_x";
        private const string KeyY = "save_y";
        private const string KeyCoins = "save_coins";
        private const string KeyDash = "save_dash";
        private const string KeyMusic = "opt_music";
        private const string KeySfx = "opt_sfx";
        private const string KeyVolume = "opt_volume";

        public static bool HasSave => PlayerPrefs.GetInt(KeyExists, 0) == 1;

        public static void Save(int areaIndex, Vector2 position, int coins, bool dashUnlocked)
        {
            PlayerPrefs.SetInt(KeyExists, 1);
            PlayerPrefs.SetInt(KeyArea, areaIndex);
            PlayerPrefs.SetFloat(KeyX, position.x);
            PlayerPrefs.SetFloat(KeyY, position.y);
            PlayerPrefs.SetInt(KeyCoins, coins);
            PlayerPrefs.SetInt(KeyDash, dashUnlocked ? 1 : 0);
            PlayerPrefs.Save();
        }

        public static bool TryLoad(out SaveData data)
        {
            data = default;

            if (!HasSave)
            {
                return false;
            }

            data.AreaIndex = PlayerPrefs.GetInt(KeyArea, GameManager.FirstAreaSceneIndex);
            data.Position = new Vector2(PlayerPrefs.GetFloat(KeyX, 0f), PlayerPrefs.GetFloat(KeyY, 0f));
            data.Coins = PlayerPrefs.GetInt(KeyCoins, 0);
            data.DashUnlocked = PlayerPrefs.GetInt(KeyDash, 0) == 1;
            return true;
        }

        public static void Delete()
        {
            PlayerPrefs.DeleteKey(KeyExists);
            PlayerPrefs.DeleteKey(KeyArea);
            PlayerPrefs.DeleteKey(KeyX);
            PlayerPrefs.DeleteKey(KeyY);
            PlayerPrefs.DeleteKey(KeyCoins);
            PlayerPrefs.DeleteKey(KeyDash);
            PlayerPrefs.Save();
        }

        public static bool MusicOn
        {
            get => PlayerPrefs.GetInt(KeyMusic, 1) == 1;
            set { PlayerPrefs.SetInt(KeyMusic, value ? 1 : 0); PlayerPrefs.Save(); }
        }

        public static bool SfxOn
        {
            get => PlayerPrefs.GetInt(KeySfx, 1) == 1;
            set { PlayerPrefs.SetInt(KeySfx, value ? 1 : 0); PlayerPrefs.Save(); }
        }

        public static float Volume
        {
            get => PlayerPrefs.GetFloat(KeyVolume, 0.8f);
            set { PlayerPrefs.SetFloat(KeyVolume, Mathf.Clamp01(value)); PlayerPrefs.Save(); }
        }
    }
}
