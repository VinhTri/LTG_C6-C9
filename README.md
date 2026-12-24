# Knight Coin Dash — Bài tập Lập trình Game với Unity (Chương 6–9)

## Thông tin sinh viên
- **Họ và tên**: Trần Vinh Trí
- **Mã sinh viên**: `BIT230407`
- **Công cụ phát triển**: Unity 6 (`6000.6.12f1`), C#, TextMeshPro
- **Link video thuyết minh**: https://drive.google.com/drive/folders/1JIsL8DM1bVDmKpRGh5mrdElXSkikVznG

---

## Mô tả trò chơi
**Knight Coin Dash** là một tựa game hành động sinh tồn **2D Top-Down** xây dựng trên Unity 6, nơi người chơi vào vai một hiệp sĩ chiến đấu trong đấu trường cỏ:
- **Lối chơi chính**: Di chuyển linh hoạt né tránh các đợt quái Slime truy đuổi (gồm **Slime xanh** tốc độ chuẩn và **Slime đỏ `EnemyFast`** — Prefab Variant di chuyển nhanh hơn), thu thập **Xu vàng** để ghi điểm & tăng cấp độ (`Level`), đồng thời bắn **Cầu lửa** tự động nhắm vào con quái gần nhất để tiêu diệt chúng.
- **Luồng 3 Scene hoàn chỉnh**:
  1. **`MainMenu`**: Hiển thị điểm cao nhất (`PlayerPrefs`), thanh chỉnh âm lượng (`PlayerPrefs`), bảng xếp hạng **Top 5 Leaderboard** (`leaderboard.json`), trạng thái file lưu và các nút **Play (New Game)**, **Continue (Load JSON)**, **Quit**.
  2. **`Gameplay`**: Màn chơi chính với HUD đầy đủ (thanh máu `Filled`, HP, đồng hồ sinh tồn, điểm, Best, Level/Coins), bảng **Pause**, nút lưu/tải nhanh (`F5` / `F9`), thanh máu **World Space** trên đầu từng quái và cơ chế **Object Pooling** cho cầu lửa.
  3. **`GameOver`**: Nhận kết quả màn chơi từ `Gameplay` thông qua `GameSessionManager` (`DontDestroyOnLoad` + biến `static`), cập nhật `High Score`, ghi nhận vào Top 5 JSON và cho phép **Play Again** hoặc quay về **Main Menu**.

### Điều khiển
| Phím / Thao tác | Chức năng |
| :--- | :--- |
| `W A S D` hoặc `Phím mũi tên` | Di chuyển nhân vật trong đấu trường |
| `Space` hoặc `Chuột trái` | Bắn cầu lửa tự động nhắm vào quái gần nhất |
| `F5` (hoặc nút **Save**) | Lưu trạng thái màn chơi hiện tại ra file JSON (`savegame.json`) |
| `F9` (hoặc nút **Load**) | Tải lại trạng thái màn chơi từ file JSON đã lưu |
| `Esc` (hoặc nút **Pause**) | Mở / đóng bảng tạm dừng (Continue, Save, Load, Main Menu) |

---

## Hình ảnh minh họa trong Game

### 1. Màn hình chính (`MainMenu`)
![MainMenu - Knight Coin Dash](docs/screenshots/mainmenu.jpg)

### 2. Màn chơi chính (`Gameplay`)
![Gameplay - Knight Coin Dash](docs/screenshots/gameplay.jpg)

### 3. Màn hình kết thúc (`GameOver` & Top 5 Leaderboard JSON)
![GameOver - Knight Coin Dash](docs/screenshots/gameover.jpg)

---

## Cấu trúc thư mục chính
```text
├── Assets/
│   ├── Animations/        # Animation Clips (.anim) & Animator Controllers (.controller)
│   ├── Audio/             # Hiệu ứng âm thanh (Footstep, Shoot, CoinPickup, Hit)
│   ├── Editor/            # DemoProjectBuilder.cs (công cụ dựng asset/scene chuẩn Unity 6)
│   ├── Prefabs/           # Enemy, EnemyFast (Variant), Coin, Fireball
│   ├── Scenes/            # MainMenu.unity, Gameplay.unity, GameOver.unity
│   ├── ScriptableObjects/ # DefaultGameConfig.asset
│   ├── Scripts/
│   │   ├── Data/          # GameConfigSO, SaveData, SaveSystem, PlayerPrefsManager, GameSessionManager
│   │   ├── Gameplay/      # PlayerController, EnemyController, CoinItem, FireballProjectile, BulletPool, Spawner, GameManager
│   │   └── UI/            # HUDController, MainMenuUI, PauseMenuUI, GameOverUI
│   ├── Sprites/           # Sprite sheets & GameSpriteAtlas.spriteatlasv2
│   └── TextMesh Pro/      # TMP Essential Resources
├── Packages/              # manifest.json & packages-lock.json
├── ProjectSettings/       # Cấu hình Unity Project & Build Settings
├── docs/screenshots/      # Ảnh chụp màn hình game cho README
├── .gitignore             # Chuẩn GitHub Unity (loại bỏ Library/, Temp/, Obj/, Logs/, Build/)
└── README.md
```

---

## Hướng dẫn mở và chạy dự án
1. Clone repository về máy:
   ```bash
   git clone https://github.com/VinhTri/LTG_C6-C9.git
   ```
2. Mở **Unity Hub** → **Add project from disk** → chọn thư mục vừa clone (khuyến nghị **Unity `6000.6.12f1`** hoặc Unity 6 LTS).
3. Mở scene `Assets/Scenes/MainMenu.unity` và nhấn **Play** để trải nghiệm.
