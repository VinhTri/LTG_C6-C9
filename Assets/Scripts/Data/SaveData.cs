using System;
using System.Collections.Generic;
using UnityEngine;

namespace DemoGame.Data
{
    /// <summary>
    /// Lớp dữ liệu lưu trạng thái màn chơi, đánh dấu [Serializable] để chuyển sang JSON bằng JsonUtility.
    /// Đáp ứng yêu cầu A10 (Chương 9).
    /// </summary>
    [Serializable]
    public class SaveData
    {
        public int level = 1;
        public int score = 0;
        public int currentHealth = 100;
        public float elapsedTime = 0f;
        public Vector3 playerPosition = Vector3.zero;
        public List<string> collectedItems = new List<string>();
        public string savedTimestamp = "";
    }

    /// <summary>
    /// Một dòng trong bảng xếp hạng Top 5 (Phần B - Nâng cao).
    /// </summary>
    [Serializable]
    public class LeaderboardEntry
    {
        public string playerName;
        public int score;
        public int level;
        public string date;
    }

    /// <summary>
    /// Danh sách Top 5 điểm cao nhất lưu dưới dạng JSON.
    /// </summary>
    [Serializable]
    public class LeaderboardData
    {
        public List<LeaderboardEntry> entries = new List<LeaderboardEntry>();
    }
}
