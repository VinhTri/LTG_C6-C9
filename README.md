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

## Bản đồ đối chiếu yêu cầu bài tập (Chương 6–9)

### Phần A — Yêu cầu chức năng (A1–A10)
| Mã | Kiến thức | Triển khai trong Project |
| :--- | :--- | :--- |
| **A1** | 6.1 Sprites — Import, Slicing, Pivot | `Assets/Sprites/PlayerSheet.png`, `EnemySheet.png`, `ItemsSheet.png` (`Sprite (2D and UI)`, `Multiple`, cắt lưới 64×64, Pivot ở chân `(0.5, 0)` cho nhân vật & quái) |
| **A2** | 6.1 Sprites — SpriteRenderer & Sort Order | `Order in Layer` phân tầng (`ArenaBackground = 0`, `Coin = 5`, `Player/Enemy = 10`, `Fireball = 15`) kết hợp `Transparency Sort Mode = Custom Axis (0, 1, 0)` trên `Main Camera` |
| **A3** | 6.2 Animations — Clips & Record mode | `Player_Idle.anim`, `Player_Run.anim`, `Enemy_Move.anim` (từ sprite sheet) + `Coin_FloatPulse.anim` (keyframe Transform Position/Scale & Color theo Record mode) |
| **A4** | 6.2 Animations — Animator Controller & Code | `Assets/Animations/PlayerAnimator.controller` (State `Idle`, `Run`, `Hurt`; Parameter `Speed`, `IsMoving`, `Hurt`) gọi qua `SetFloat`, `SetBool`, `SetTrigger` trong `Assets/Scripts/Gameplay/PlayerController.cs` |
| **A5** | 7.1–7.3 UI — Canvas, HUD, RectTransform | `HUDCanvas` (`Screen Space - Overlay`, `Scale With Screen Size 1920x1080`), Anchor & Pivot bám chuẩn 4 góc, cập nhật điểm/máu/thời gian/level qua `Assets/Scripts/UI/HUDController.cs` |
| **A6** | 7.4–7.5 UI — Image & Button OnClick | Thanh máu `UI Image` (`Type = Filled`, `Horizontal`) + icon tim/xu; `PlayButton` gắn `OnClick` trực tiếp trong Inspector, các nút `Continue`/`Quit`/`Pause` gắn bằng `onClick.AddListener` trong `MainMenuUI.cs` & `PauseMenuUI.cs` |
| **A7** | 8.1 Prefabs — Prefab Mode & `Instantiate` | 4 Prefab trong `Assets/Prefabs/` (`Enemy`, `EnemyFast`, `Coin`, `Fireball`); sinh quái & xu lúc chạy bằng `Instantiate` trong `Assets/Scripts/Gameplay/Spawner.cs` |
| **A8** | 8.2–8.3 Prefabs — Prefab Variant & Override | `Assets/Prefabs/EnemyFast.prefab` là **Prefab Variant** kế thừa từ `Enemy.prefab` (override tốc độ `4.1`, máu `20`, màu đỏ cam, scale `0.85`); đặt sẵn instance `Enemy_OverrideDemo` trong `Gameplay.unity` để minh họa Override → Apply/Revert |
| **A9** | 9.1–9.2 Data — `PlayerPrefs` & Cross-Scene | `Assets/Scripts/Data/PlayerPrefsManager.cs` lưu `HighScore`, `MasterVolume`, `PlayerName` có giá trị mặc định; `GameSessionManager.cs` dùng `DontDestroyOnLoad` + biến `static` truyền dữ liệu qua `GameOver` |
| **A10** | 9.3, 9.5 Data — JSON, File & `ScriptableObject` | `SaveData.cs` (`[Serializable]`) & `SaveSystem.cs` lưu/đọc `savegame.json` tại `Application.persistentDataPath` bằng `JsonUtility` + `File`; `GameConfigSO.cs` & `Assets/ScriptableObjects/DefaultGameConfig.asset` cấu hình cân bằng game |

### Phần B — Tính năng nâng cao (Cộng điểm)
- **Animation Event**: `Player_Run.anim` gắn 2 event gọi `PlayerController.OnFootstep()` phát âm thanh bước chân (`Footstep.wav`).
- **Sprite Atlas**: `Assets/Sprites/GameSpriteAtlas.spriteatlasv2` gom các sprite sheet để tối ưu số lượng Batches.
- **World Space Canvas**: Thanh máu nổi đặt ngay trên đầu `Enemy.prefab` và kế thừa sang `EnemyFast.prefab`.
- **Object Pooling**: `Assets/Scripts/Gameplay/BulletPool.cs` & `FireballProjectile.cs` tái sử dụng đạn cầu lửa thay cho `Instantiate`/`Destroy` liên tục.
- **Bảng xếp hạng Top 5 JSON**: Tự động sắp xếp giảm dần và lưu Top 5 điểm cao nhất ra `leaderboard.json`, hiển thị tại `MainMenu` và `GameOver`.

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
