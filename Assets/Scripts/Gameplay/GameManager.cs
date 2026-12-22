using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using DemoGame.Data;
using DemoGame.UI;

namespace DemoGame.Gameplay
{
    /// <summary>
    /// Quản lý luồng chơi chính: điểm số, cấp độ, thời gian, Pause, Save/Load JSON (A10) và chuyển Scene (A9).
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Tham chiếu trong Scene")]
        [SerializeField] private PlayerController player;
        [SerializeField] private HUDController hudController;
        [SerializeField] private PauseMenuUI pauseMenuUI;

        private int score;
        private int level = 1;
        private float elapsedTime;
        private readonly List<string> collectedItems = new List<string>();
        private bool isPaused;

        public int Score => score;
        public int Level => level;
        public float ElapsedTime => elapsedTime;
        public bool IsPaused => isPaused;

        private void Awake()
        {
            Instance = this;
            Time.timeScale = 1f;
            EnsureSessionManagerExists();
        }

        private void Start()
        {
            if (player == null) player = FindAnyObjectByType<PlayerController>();
            if (hudController == null) hudController = FindAnyObjectByType<HUDController>();
            if (pauseMenuUI == null) pauseMenuUI = FindAnyObjectByType<PauseMenuUI>();

            // Nếu người chơi nhấn Continue từ MainMenu, tự động tải dữ liệu JSON đã lưu
            if (GameSessionManager.LoadFromSaveOnStart && SaveSystem.HasSaveFile())
            {
                GameSessionManager.LoadFromSaveOnStart = false;
                LoadSavedGame();
            }
            else
            {
                RefreshAllHUD();
            }
        }

        private void Update()
        {
            // Phím tắt Pause (Esc), Save nhanh (F5), Load nhanh (F9)
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                TogglePause();
            }
            else if (Input.GetKeyDown(KeyCode.F5))
            {
                SaveCurrentGame();
            }
            else if (Input.GetKeyDown(KeyCode.F9))
            {
                LoadSavedGame();
            }

            if (isPaused) return;

            elapsedTime += Time.deltaTime;
            if (hudController != null)
            {
                hudController.UpdateTimer(elapsedTime);
            }
        }

        private void EnsureSessionManagerExists()
        {
            if (GameSessionManager.Instance == null)
            {
                GameObject go = new GameObject("GameSessionManager");
                go.AddComponent<GameSessionManager>();
            }
        }

        /// <summary>
        /// Cộng điểm, tính Level mới và cập nhật PlayerPrefs HighScore nếu phá kỷ lục.
        /// </summary>
        public void AddScore(int amount)
        {
            score += amount;
            level = 1 + (score / 100);
            PlayerPrefsManager.TryUpdateHighScore(score);
            RefreshAllHUD();
        }

        /// <summary>
        /// Ghi nhận vật phẩm đã nhặt vào danh sách để lưu trong SaveData JSON.
        /// </summary>
        public void CollectItem(string itemName, int scoreBonus)
        {
            collectedItems.Add(itemName);
            AddScore(scoreBonus);
        }

        public void NotifyHealthChanged(int currentHp, int maxHp)
        {
            if (hudController != null)
            {
                hudController.UpdateHealth(currentHp, maxHp);
            }
        }

        /// <summary>
        /// Lưu trạng thái màn chơi hiện tại (Level, Score, HP, Vị trí, Vật phẩm) ra file JSON (Yêu cầu A10).
        /// </summary>
        public void SaveCurrentGame()
        {
            SaveData data = new SaveData
            {
                level = level,
                score = score,
                currentHealth = player != null ? player.CurrentHealth : 100,
                elapsedTime = elapsedTime,
                playerPosition = player != null ? player.transform.position : Vector3.zero,
                collectedItems = new List<string>(collectedItems)
            };

            SaveSystem.SaveGame(data);
            PlayerPrefsManager.TryUpdateHighScore(score);

            if (hudController != null)
            {
                hudController.ShowToast($"Game Saved! (Score: {score}, Lv.{level})");
            }
        }

        /// <summary>
        /// Đọc file JSON từ persistentDataPath và khôi phục trạng thái nhân vật + điểm số (Yêu cầu A10).
        /// </summary>
        public void LoadSavedGame()
        {
            SaveData data = SaveSystem.LoadGame();
            if (data == null)
            {
                if (hudController != null)
                {
                    hudController.ShowToast("No save file found!");
                }
                return;
            }

            level = Mathf.Max(1, data.level);
            score = data.score;
            elapsedTime = data.elapsedTime;
            collectedItems.Clear();
            if (data.collectedItems != null)
            {
                collectedItems.AddRange(data.collectedItems);
            }

            if (player != null)
            {
                player.transform.position = data.playerPosition;
                player.SetHealth(data.currentHealth);
            }

            RefreshAllHUD();
            if (hudController != null)
            {
                hudController.ShowToast($"Game Loaded! (Score: {score}, Lv.{level})");
            }
        }

        /// <summary>
        /// Bật/tắt tạm dừng game và hiển thị bảng Pause.
        /// </summary>
        public void TogglePause()
        {
            SetPaused(!isPaused);
        }

        public void SetPaused(bool paused)
        {
            isPaused = paused;
            Time.timeScale = isPaused ? 0f : 1f;
            if (pauseMenuUI != null)
            {
                pauseMenuUI.SetVisible(isPaused);
            }
        }

        /// <summary>
        /// Kết thúc màn chơi: truyền dữ liệu sang Scene GameOver, lưu PlayerPrefs + Top 5 JSON Leaderboard.
        /// </summary>
        public void TriggerGameOver()
        {
            Time.timeScale = 1f;
            PlayerPrefsManager.TryUpdateHighScore(score);
            SaveSystem.AddLeaderboardScore(PlayerPrefsManager.GetPlayerName(), score, level);

            if (GameSessionManager.Instance != null)
            {
                GameSessionManager.Instance.RecordRunResult(score, level, elapsedTime);
            }
            else
            {
                GameSessionManager.LastScore = score;
                GameSessionManager.LastLevel = level;
                GameSessionManager.LastElapsedTime = elapsedTime;
            }

            SceneManager.LoadScene("GameOver");
        }

        public void ReturnToMainMenu()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("MainMenu");
        }

        private void RefreshAllHUD()
        {
            if (hudController == null) return;
            hudController.UpdateScore(score, PlayerPrefsManager.GetHighScore(), level, collectedItems.Count);
            hudController.UpdateTimer(elapsedTime);
            if (player != null)
            {
                hudController.UpdateHealth(player.CurrentHealth, player.MaxHealth);
            }
        }
    }
}
