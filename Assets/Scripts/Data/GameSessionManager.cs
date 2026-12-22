using UnityEngine;

namespace DemoGame.Data
{
    /// <summary>
    /// Truyền dữ liệu giữa các scene (MainMenu -> Gameplay -> GameOver) bằng DontDestroyOnLoad kết hợp biến static.
    /// Đáp ứng yêu cầu A9 (Chương 9).
    /// </summary>
    public class GameSessionManager : MonoBehaviour
    {
        public static GameSessionManager Instance { get; private set; }

        // Biến static truyền nhanh kết quả màn chơi sang scene GameOver
        public static int LastScore { get; set; }
        public static int LastLevel { get; set; } = 1;
        public static float LastElapsedTime { get; set; }
        public static bool LoadFromSaveOnStart { get; set; }

        [Header("Dữ liệu phiên hiện tại (giữ xuyên suốt các Scene)")]
        [SerializeField] private int sessionGamesPlayed = 0;

        public int SessionGamesPlayed => sessionGamesPlayed;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            // Áp dụng âm lượng đã lưu trong PlayerPrefs ngay khi khởi động
            AudioListener.volume = PlayerPrefsManager.GetMasterVolume();
        }

        /// <summary>
        /// Lưu thông tin trận đấu vừa kết thúc để hiển thị ở màn hình GameOver.
        /// </summary>
        public void RecordRunResult(int score, int level, float elapsedTime)
        {
            LastScore = score;
            LastLevel = level;
            LastElapsedTime = elapsedTime;
            sessionGamesPlayed++;
        }
    }
}
