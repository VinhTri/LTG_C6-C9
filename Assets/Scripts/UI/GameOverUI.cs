using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using DemoGame.Data;

namespace DemoGame.UI
{
    /// <summary>
    /// Màn hình kết thúc: nhận điểm từ Scene Gameplay qua GameSessionManager (static / DontDestroyOnLoad - A9)
    /// và hiển thị bảng xếp hạng Top 5 JSON.
    /// </summary>
    public class GameOverUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text resultSummaryText;
        [SerializeField] private TMP_Text highScoreText;
        [SerializeField] private TMP_Text leaderboardText;
        [SerializeField] private Button playAgainButton;
        [SerializeField] private Button mainMenuButton;

        private void Start()
        {
            Time.timeScale = 1f;

            // Đọc dữ liệu được truyền từ Scene Gameplay sang Scene GameOver (A9)
            int lastScore = GameSessionManager.LastScore;
            int lastLevel = GameSessionManager.LastLevel;
            int mins = Mathf.FloorToInt(GameSessionManager.LastElapsedTime / 60f);
            int secs = Mathf.FloorToInt(GameSessionManager.LastElapsedTime % 60f);
            int gamesInSession = GameSessionManager.Instance != null ? GameSessionManager.Instance.SessionGamesPlayed : 1;

            if (resultSummaryText != null)
            {
                resultSummaryText.text =
                    $"FINAL SCORE: {lastScore}\n" +
                    $"LEVEL REACHED: {lastLevel}  |  TIME: {mins:00}:{secs:00}\n" +
                    $"(Session Runs via DontDestroyOnLoad: {gamesInSession})";
            }

            if (highScoreText != null)
            {
                highScoreText.text = $"BEST HIGH SCORE (PlayerPrefs): {PlayerPrefsManager.GetHighScore()}";
            }

            RenderLeaderboard();

            if (playAgainButton != null)
                playAgainButton.onClick.AddListener(OnPlayAgainClicked);
            if (mainMenuButton != null)
                mainMenuButton.onClick.AddListener(OnMainMenuClicked);
        }

        private void RenderLeaderboard()
        {
            if (leaderboardText == null) return;
            LeaderboardData board = SaveSystem.LoadLeaderboard();
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("TOP 5 LEADERBOARD (leaderboard.json)");
            if (board.entries == null || board.entries.Count == 0)
            {
                sb.AppendLine("No records yet.");
            }
            else
            {
                for (int i = 0; i < board.entries.Count; i++)
                {
                    LeaderboardEntry e = board.entries[i];
                    sb.AppendLine($"{i + 1}. {e.playerName} - {e.score} pts (Lv.{e.level}) [{e.date}]");
                }
            }
            leaderboardText.text = sb.ToString();
        }

        public void OnPlayAgainClicked()
        {
            GameSessionManager.LoadFromSaveOnStart = false;
            SceneManager.LoadScene("Gameplay");
        }

        public void OnMainMenuClicked()
        {
            SceneManager.LoadScene("MainMenu");
        }
    }
}
