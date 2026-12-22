# Bài tập Lập trình Game với Unity — Chương 6–9: Knight Coin Dash

## Thông tin sinh viên
- **Họ và tên**: `<Điền họ tên sinh viên>`
- **Mã sinh viên**: `<Điền mã sinh viên>`
- **Lớp**: `<Điền lớp>`
- **Link video thuyết minh**: `<Dán link YouTube Public/Unlisted hoặc Google Drive công khai>`

---

## Giới thiệu game
**Knight Coin Dash** là game 2D top-down sinh tồn phát triển trên **Unity 6 (`6000.6.12f1`)** gồm 3 scene (`MainMenu`, `Gameplay`, `GameOver`), đáp ứng đầy đủ các yêu cầu **A1–A10** (Chương 6–9) và nhiều mục nâng cao ở **Phần B**.

### Điều khiển
- `WASD` / `Phím mũi tên`: Di chuyển nhân vật
- `Space` / `Chuột trái`: Bắn cầu lửa (Object Pooling)
- `F5`: Lưu nhanh trạng thái màn chơi ra file JSON (`savegame.json`)
- `F9`: Tải lại trạng thái màn chơi từ file JSON
- `Esc`: Mở / đóng bảng Pause

---

## Bản đồ đối chiếu yêu cầu (Phần A & Phần B)

| Mục | Nội dung yêu cầu | Vị trí trong Project |
| :--- | :--- | :--- |
| **A1** | Sprite sheet, `Multiple`, Sprite Editor slicing & Pivot ở chân | `Assets/Sprites/PlayerSheet.png`, `EnemySheet.png`, `ItemsSheet.png` |
| **A2** | `SpriteRenderer`, `Order in Layer` (0/5/10/15), `Custom Axis (0,1,0)` | `Assets/Scenes/Gameplay.unity` (`Main Camera`, `ArenaBackground`, `Player`) |
| **A3** | ≥ 2 Animation Clip từ sprite cắt + 1 clip Record mode (Transform & Color) | `Assets/Animations/Player_Idle.anim`, `Player_Run.anim`, `Coin_FloatPulse.anim` |
| **A4** | `Animator Controller` (state, transition, parameter) + gọi từ script | `Assets/Animations/PlayerAnimator.controller`, `Assets/Scripts/Gameplay/PlayerController.cs` |
| **A5** | HUD `Canvas` (Screen Space - Overlay), `RectTransform` Anchor/Pivot, TMP | `Assets/Scenes/Gameplay.unity` (`HUDCanvas`), `Assets/Scripts/UI/HUDController.cs` |
| **A6** | `UI Image` (`Filled` thanh máu + icon), Menu & Pause Buttons (`OnClick` Inspector & Code) | `Assets/Scripts/UI/MainMenuUI.cs`, `PauseMenuUI.cs`, `MainMenu.unity`, `Gameplay.unity` |
| **A7** | ≥ 2 Prefab (`Enemy`, `Coin`, `Fireball`), sinh lúc chạy bằng `Instantiate` | `Assets/Prefabs/`, `Assets/Scripts/Gameplay/Spawner.cs` |
| **A8** | Prefab Variant (`EnemyFast`) + Instance Override demo (`Enemy_OverrideDemo`) | `Assets/Prefabs/EnemyFast.prefab`, `Gameplay.unity` (`Enemy_OverrideDemo`) |
| **A9** | `PlayerPrefs` (HighScore, MasterVolume, PlayerName) + Truyền dữ liệu giữa Scene | `Assets/Scripts/Data/PlayerPrefsManager.cs`, `GameSessionManager.cs` |
| **A10** | `[Serializable] SaveData` + `JsonUtility` + `File` (`persistentDataPath`) + `ScriptableObject` | `Assets/Scripts/Data/SaveData.cs`, `SaveSystem.cs`, `GameConfigSO.cs`, `Assets/ScriptableObjects/DefaultGameConfig.asset` |
| **B1** | Animation Event (`OnFootstep`) phát tiếng bước chân | `Assets/Animations/Player_Run.anim`, `PlayerController.OnFootstep()` |
| **B2** | Sprite Atlas gom các sprite sheet để tối ưu Batches | `Assets/Sprites/GameSpriteAtlas.spriteatlasv2` |
| **B3** | Canvas World Space (thanh máu trên đầu Enemy) | `Assets/Prefabs/Enemy.prefab` (`WorldHealthCanvas`) |
| **B4** | Object Pooling cho đạn cầu lửa | `Assets/Scripts/Gameplay/BulletPool.cs`, `FireballProjectile.cs` |
| **B5** | Bảng xếp hạng Top 5 lưu bằng JSON (`leaderboard.json`) | `Assets/Scripts/Data/SaveSystem.cs`, `MainMenuUI.cs`, `GameOverUI.cs` |

---

## Cách mở và chạy trong Unity
1. Mở Unity Hub → **Add project from disk** → chọn thư mục dự án này (Unity `6000.6.12f1` hoặc Unity 6 LTS).
2. Mở scene `Assets/Scenes/MainMenu.unity` và nhấn nút **Play**.
3. *(Tùy chọn)* Nếu muốn tái tạo lại toàn bộ asset/scene bằng script Editor, chọn menu `DemoGame -> Rebuild Entire Demo Project`.
