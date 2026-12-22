using TMPro;
using UnityEngine;
using UnityEngine.UI;
using DemoGame.Gameplay;

namespace DemoGame.UI
{
    /// <summary>
    /// Điều khiển HUD trên Canvas (Screen Space - Overlay): cập nhật điểm, máu (Image Filled),
    /// thời gian, cấp độ và thông báo lưu/tải game (Yêu cầu A5 & A6 - Chương 7).
    /// </summary>
    public class HUDController : MonoBehaviour
    {
        [Header("TextMeshPro hiển thị thông số (A5)")]
        [SerializeField] private TMP_Text healthText;
        [SerializeField] private TMP_Text scoreText;
        [SerializeField] private TMP_Text highScoreText;
        [SerializeField] private TMP_Text timerText;
        [SerializeField] private TMP_Text levelText;
        [SerializeField] private TMP_Text toastText;

        [Header("UI Image Thanh máu (Image Type = Filled) (A6)")]
        [SerializeField] private Image healthBarFill;

        [Header("Nút thao tác nhanh trên HUD")]
        [SerializeField] private Button saveQuickButton;
        [SerializeField] private Button loadQuickButton;
        [SerializeField] private Button pauseQuickButton;

        private float toastTimer;

        private void Awake()
        {
            // Gắn sự kiện cho các nút nhanh bằng code onClick.AddListener (A6)
            if (saveQuickButton != null)
                saveQuickButton.onClick.AddListener(() => GameManager.Instance?.SaveCurrentGame());
            if (loadQuickButton != null)
                loadQuickButton.onClick.AddListener(() => GameManager.Instance?.LoadSavedGame());
            if (pauseQuickButton != null)
                pauseQuickButton.onClick.AddListener(() => GameManager.Instance?.TogglePause());

            if (toastText != null)
                toastText.gameObject.SetActive(false);
        }

        private void Update()
        {
            if (toastTimer > 0f)
            {
                toastTimer -= Time.unscaledDeltaTime;
                if (toastTimer <= 0f && toastText != null)
                {
                    toastText.gameObject.SetActive(false);
                }
            }
        }

        /// <summary>
        /// Cập nhật thanh máu Filled Image và nhãn HP.
        /// </summary>
        public void UpdateHealth(int currentHp, int maxHp)
        {
            float ratio = Mathf.Clamp01((float)currentHp / Mathf.Max(1, maxHp));
            if (healthBarFill != null)
            {
                healthBarFill.fillAmount = ratio;
                // Đổi màu thanh máu từ xanh lá -> vàng -> đỏ theo tỉ lệ máu còn lại
                healthBarFill.color = ratio > 0.5f
                    ? Color.Lerp(new Color(0.95f, 0.8f, 0.2f), new Color(0.25f, 0.85f, 0.35f), (ratio - 0.5f) * 2f)
                    : Color.Lerp(new Color(0.92f, 0.22f, 0.22f), new Color(0.95f, 0.8f, 0.2f), ratio * 2f);
            }

            if (healthText != null)
            {
                healthText.text = $"HP: {currentHp}/{maxHp}";
            }
        }

        /// <summary>
        /// Cập nhật điểm hiện tại, điểm cao nhất và cấp độ.
        /// </summary>
        public void UpdateScore(int score, int highScore, int level, int coinsCollected)
        {
            if (scoreText != null) scoreText.text = $"Score: {score}";
            if (highScoreText != null) highScoreText.text = $"Best: {highScore}";
            if (levelText != null) levelText.text = $"Lv.{level}  |  Coins: {coinsCollected}";
        }

        /// <summary>
        /// Cập nhật đồng hồ thời gian sinh tồn (mm:ss).
        /// </summary>
        public void UpdateTimer(float elapsedSeconds)
        {
            if (timerText == null) return;
            int mins = Mathf.FloorToInt(elapsedSeconds / 60f);
            int secs = Mathf.FloorToInt(elapsedSeconds % 60f);
            timerText.text = $"{mins:00}:{secs:00}";
        }

        /// <summary>
        /// Hiện dòng thông báo ngắn khi lưu hoặc tải game.
        /// </summary>
        public void ShowToast(string message, float duration = 2.2f)
        {
            if (toastText == null) return;
            toastText.text = message;
            toastText.gameObject.SetActive(true);
            toastTimer = duration;
        }
    }
}
