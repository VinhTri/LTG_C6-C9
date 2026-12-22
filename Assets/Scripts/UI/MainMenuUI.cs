using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using DemoGame.Data;

namespace DemoGame.UI
{
    /// <summary>
    /// Điều khiển màn hình MainMenu: nút Play (gắn OnClick trong Inspector), nút Continue/Quit (gắn trong code),
    /// thanh chỉnh âm lượng PlayerPrefs, điểm cao nhất và bảng xếp hạng Top 5 JSON.
    /// </summary>
    public class MainMenuUI : MonoBehaviour
    {
        [Header("Buttons (A6)")]
        [SerializeField] private Button playButton;     // Gắn OnClick trực tiếp trong Inspector
        [SerializeField] private Button continueButton; // Gắn bằng onClick.AddListener trong code
        [SerializeField] private Button quitButton;     // Gắn bằng onClick.AddListener trong code

        [Header("PlayerPrefs UI (A9)")]
        [SerializeField] private TMP_Text highScoreText;
        [SerializeField] private Slider volumeSlider;
        [SerializeField] private TMP_Text volumeValueText;

        [Header("JSON Save & Leaderboard UI (A10 & Phần B)")]
        [SerializeField] private TMP_Text saveStatusText;
        [SerializeField] private TMP_Text leaderboardText;

        private void Start()
        {
            Time.timeScale = 1f;
            EnsureSessionManager();

            // Gắn sự kiện bằng code cho Continue và Quit (Play đã gắn trong Inspector để minh họa cả 2 cách của A6)
            if (continueButton != null)
                continueButton.onClick.AddListener(OnContinueClicked);
            if (quitButton != null)
                quitButton.onClick.AddListener(OnQuitClicked);

            // Đọc giá trị từ PlayerPrefs có giá trị mặc định (A9)
            int highScore = PlayerPrefsManager.GetHighScore();
            if (highScoreText != null)
                highScoreText.text = $"HIGH SCORE: {highScore}";

            float savedVol = PlayerPrefsManager.GetMasterVolume();
            AudioListener.volume = savedVol;
            if (volumeSlider != null)
            {
                volumeSlider.SetValueWithoutNotify(savedVol);
                volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
            }
            UpdateVolumeLabel(savedVol);

            // Kiểm tra file JSON Save để bật/tắt nút Continue (A10)
            bool hasSave = SaveSystem.HasSaveFile();
            if (continueButton != null)
                continueButton.interactable = hasSave;

            if (saveStatusText != null)
            {
                if (hasSave)
                {
                    SaveData preview = SaveSystem.LoadGame();
                    saveStatusText.text = preview != null
                        ? $"Save Found: Score {preview.score} | Lv.{preview.level} | HP {preview.currentHealth}"
                        : "Save file ready (savegame.json)";
                }
                else
                {
                    saveStatusText.text = "No save file yet (press F5 in Gameplay to save)";
                }
            }

            RefreshLeaderboard();
        }

        private void EnsureSessionManager()
        {
            if (GameSessionManager.Instance == null)
            {
                GameObject go = new GameObject("GameSessionManager");
                go.AddComponent<GameSessionManager>();
            }
        }

        /// <summary>
        /// Hàm public gắn vào Button Play qua OnClick trong Inspector (A6).
        /// </summary>
        public void OnPlayClicked()
        {
            GameSessionManager.LoadFromSaveOnStart = false;
            SceneManager.LoadScene("Gameplay");
        }

        /// <summary>
        /// Bắt đầu màn chơi và tự động nạp dữ liệu từ file JSON đã lưu (A10).
        /// </summary>
        public void OnContinueClicked()
        {
            if (!SaveSystem.HasSaveFile()) return;
            GameSessionManager.LoadFromSaveOnStart = true;
            SceneManager.LoadScene("Gameplay");
        }

        /// <summary>
        /// Lưu âm lượng mới vào PlayerPrefs ngay khi người dùng kéo Slider (A9).
        /// </summary>
        public void OnVolumeChanged(float value)
        {
            PlayerPrefsManager.SetMasterVolume(value);
            UpdateVolumeLabel(value);
        }

        private void UpdateVolumeLabel(float value)
        {
            if (volumeValueText != null)
                volumeValueText.text = $"Volume: {Mathf.RoundToInt(value * 100)}%";
        }

        public void OnQuitClicked()
        {
            Debug.Log("[MainMenuUI] Quit game requested.");
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void RefreshLeaderboard()
        {
            if (leaderboardText == null) return;
            LeaderboardData board = SaveSystem.LoadLeaderboard();
            if (board.entries == null || board.entries.Count == 0)
            {
                leaderboardText.text = "TOP 5 LEADERBOARD (JSON)\nNo records yet. Play a match!";
                return;
            }

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("TOP 5 LEADERBOARD (JSON)");
            for (int i = 0; i < board.entries.Count; i++)
            {
                LeaderboardEntry e = board.entries[i];
                sb.AppendLine($"{i + 1}. {e.playerName} - {e.score} pts (Lv.{e.level})");
            }
            leaderboardText.text = sb.ToString();
        }
    }
}
