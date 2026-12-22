using UnityEngine;

namespace DemoGame.Data
{
    /// <summary>
    /// Quản lý lưu các giá trị cài đặt và điểm cao bằng PlayerPrefs (Yêu cầu A9 - Chương 9).
    /// Lưu 3 khóa: HighScore (Int), MasterVolume (Float), PlayerName (String).
    /// </summary>
    public static class PlayerPrefsManager
    {
        private const string KeyHighScore = "DemoGame_HighScore";
        private const string KeyMasterVolume = "DemoGame_MasterVolume";
        private const string KeyPlayerName = "DemoGame_PlayerName";

        public static int GetHighScore()
        {
            // Có giá trị mặc định là 0 khi chưa từng lưu
            return PlayerPrefs.GetInt(KeyHighScore, 0);
        }

        /// <summary>
        /// Cập nhật điểm cao nếu điểm mới lớn hơn điểm cũ.
        /// </summary>
        public static bool TryUpdateHighScore(int newScore)
        {
            int currentHigh = GetHighScore();
            if (newScore > currentHigh)
            {
                PlayerPrefs.SetInt(KeyHighScore, newScore);
                PlayerPrefs.Save();
                return true;
            }
            return false;
        }

        public static float GetMasterVolume()
        {
            // Giá trị mặc định là 0.8f
            return PlayerPrefs.GetFloat(KeyMasterVolume, 0.8f);
        }

        public static void SetMasterVolume(float volume)
        {
            float clamped = Mathf.Clamp01(volume);
            PlayerPrefs.SetFloat(KeyMasterVolume, clamped);
            PlayerPrefs.Save();
            AudioListener.volume = clamped;
        }

        public static string GetPlayerName()
        {
            return PlayerPrefs.GetString(KeyPlayerName, "Knight");
        }

        public static void SetPlayerName(string playerName)
        {
            string clean = string.IsNullOrWhiteSpace(playerName) ? "Knight" : playerName.Trim();
            PlayerPrefs.SetString(KeyPlayerName, clean);
            PlayerPrefs.Save();
        }
    }
}
