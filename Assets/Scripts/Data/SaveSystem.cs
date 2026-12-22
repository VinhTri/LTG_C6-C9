using System;
using System.IO;
using UnityEngine;

namespace DemoGame.Data
{
    /// <summary>
    /// Quản lý lưu và đọc file JSON trong Application.persistentDataPath (Yêu cầu A10 & Phần B).
    /// </summary>
    public static class SaveSystem
    {
        private const string SaveFileName = "savegame.json";
        private const string LeaderboardFileName = "leaderboard.json";
        private const int MaxLeaderboardEntries = 5;

        public static string SaveFilePath => Path.Combine(Application.persistentDataPath, SaveFileName);
        public static string LeaderboardFilePath => Path.Combine(Application.persistentDataPath, LeaderboardFileName);

        /// <summary>
        /// Chuyển đối tượng SaveData thành chuỗi JSON và ghi xuống file.
        /// </summary>
        public static void SaveGame(SaveData data)
        {
            if (data == null) return;
            data.savedTimestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string json = JsonUtility.ToJson(data, true);
            File.WriteAllText(SaveFilePath, json);
            Debug.Log($"[SaveSystem] Đã lưu game tại: {SaveFilePath}\n{json}");
        }

        /// <summary>
        /// Kiểm tra file lưu có tồn tại hay không.
        /// </summary>
        public static bool HasSaveFile()
        {
            return File.Exists(SaveFilePath);
        }

        /// <summary>
        /// Đọc file JSON từ persistentDataPath và giải mã về đối tượng SaveData.
        /// </summary>
        public static SaveData LoadGame()
        {
            if (!File.Exists(SaveFilePath))
            {
                Debug.LogWarning("[SaveSystem] Không tìm thấy file savegame.json.");
                return null;
            }

            string json = File.ReadAllText(SaveFilePath);
            SaveData data = JsonUtility.FromJson<SaveData>(json);
            Debug.Log($"[SaveSystem] Đã tải game: Score={data.score}, Level={data.level}, HP={data.currentHealth}");
            return data;
        }

        /// <summary>
        /// Xóa file lưu hiện tại nếu cần bắt đầu lại.
        /// </summary>
        public static void DeleteSaveFile()
        {
            if (File.Exists(SaveFilePath))
            {
                File.Delete(SaveFilePath);
            }
        }

        /// <summary>
        /// Thêm điểm mới vào bảng xếp hạng Top 5 và lưu ra file leaderboard.json (Phần B - Nâng cao).
        /// </summary>
        public static LeaderboardData AddLeaderboardScore(string playerName, int score, int level)
        {
            LeaderboardData board = LoadLeaderboard();
            board.entries.Add(new LeaderboardEntry
            {
                playerName = string.IsNullOrWhiteSpace(playerName) ? "Knight" : playerName,
                score = score,
                level = level,
                date = DateTime.Now.ToString("dd/MM HH:mm")
            });

            // Sắp xếp giảm dần theo điểm và chỉ giữ lại Top 5
            board.entries.Sort((a, b) => b.score.CompareTo(a.score));
            if (board.entries.Count > MaxLeaderboardEntries)
            {
                board.entries.RemoveRange(MaxLeaderboardEntries, board.entries.Count - MaxLeaderboardEntries);
            }

            string json = JsonUtility.ToJson(board, true);
            File.WriteAllText(LeaderboardFilePath, json);
            return board;
        }

        /// <summary>
        /// Đọc bảng xếp hạng Top 5 từ file JSON.
        /// </summary>
        public static LeaderboardData LoadLeaderboard()
        {
            if (!File.Exists(LeaderboardFilePath))
            {
                return new LeaderboardData();
            }

            string json = File.ReadAllText(LeaderboardFilePath);
            LeaderboardData board = JsonUtility.FromJson<LeaderboardData>(json);
            return board ?? new LeaderboardData();
        }
    }
}
