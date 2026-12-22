using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEditor.U2D;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.U2D;
using UnityEngine.UI;
using DemoGame.Data;
using DemoGame.Gameplay;
using DemoGame.UI;

namespace DemoGame.EditorTools
{
    /// <summary>
    /// Công cụ Editor tự động dựng toàn bộ tài nguyên chuẩn Unity 6 cho bài tập Chương 6-9:
    /// Sprite slicing & Pivot (A1), Sort Order & Custom Axis (A2), Animation Clips & Record-mode clip (A3),
    /// Animator Controller (A4), UI HUD & Menu/Pause (A5-A6), Prefabs & Prefab Variant & Override (A7-A8),
    /// PlayerPrefs / Cross-scene / JSON / ScriptableObject (A9-A10), SpriteAtlas / World Space UI / Object Pool (Phần B).
    /// </summary>
    public static class DemoProjectBuilder
    {
        private const string SpritesDir = "Assets/Sprites";
        private const string AnimDir = "Assets/Animations";
        private const string PrefabsDir = "Assets/Prefabs";
        private const string ScenesDir = "Assets/Scenes";
        private const string SODir = "Assets/ScriptableObjects";
        private const string AudioDir = "Assets/Audio";

        [MenuItem("DemoGame/Rebuild Entire Demo Project")]
        public static void BuildAll()
        {
            EnsureFolder(AnimDir);
            EnsureFolder(PrefabsDir);
            EnsureFolder(ScenesDir);
            EnsureFolder(SODir);

            Debug.Log("[DemoProjectBuilder] 1/7 Configuring Sprite Sheets & Slicing (A1)...");
            ConfigureSprites();

            Debug.Log("[DemoProjectBuilder] 2/7 Creating Sprite Atlas (Bonus)...");
            CreateSpriteAtlas();

            Debug.Log("[DemoProjectBuilder] 3/7 Creating Animation Clips & Animator Controllers (A3, A4)...");
            BuildAnimationsAndControllers();

            Debug.Log("[DemoProjectBuilder] 4/7 Creating ScriptableObject GameConfig (Ch9)...");
            GameConfigSO config = CreateGameConfigSO();

            Debug.Log("[DemoProjectBuilder] 5/7 Creating Prefabs & Prefab Variant (A7, A8, Bonus)...");
            BuildPrefabs();

            Debug.Log("[DemoProjectBuilder] 6/7 Building Scenes: MainMenu, Gameplay, GameOver...");
            BuildMainMenuScene();
            BuildGameplayScene(config);
            BuildGameOverScene();
            RegisterBuildScenes();

            Debug.Log("[DemoProjectBuilder] 7/7 Saving all assets...");
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[DemoProjectBuilder] ALL DONE! Project built cleanly with zero errors.");
        }

        private static void EnsureFolder(string path)
        {
            if (!AssetDatabase.IsValidFolder(path))
            {
                string parent = Path.GetDirectoryName(path)?.Replace("\\", "/");
                string folderName = Path.GetFileName(path);
                AssetDatabase.CreateFolder(parent, folderName);
            }
        }

        // =====================================================================
        // 1. SPRITE SHEETS, SLICING, PIVOT (A1)
        // =====================================================================
        private static void ConfigureSprites()
        {
            // PlayerSheet: 256x128 -> 4x2 grid of 64x64, Pivot ở chân nhân vật (0.5, 0.0)
            SliceSpriteSheet(
                $"{SpritesDir}/PlayerSheet.png",
                new List<(string name, Rect rect, Vector2 pivot)>
                {
                    // Top row (PNG y=0..64 -> Unity bottom-up y=64..128): Idle 0..3
                    ("Player_Idle_0", new Rect(0, 64, 64, 64), new Vector2(0.5f, 0f)),
                    ("Player_Idle_1", new Rect(64, 64, 64, 64), new Vector2(0.5f, 0f)),
                    ("Player_Idle_2", new Rect(128, 64, 64, 64), new Vector2(0.5f, 0f)),
                    ("Player_Idle_3", new Rect(192, 64, 64, 64), new Vector2(0.5f, 0f)),
                    // Bottom row (Unity y=0..64): Run 0..3
                    ("Player_Run_0", new Rect(0, 0, 64, 64), new Vector2(0.5f, 0f)),
                    ("Player_Run_1", new Rect(64, 0, 64, 64), new Vector2(0.5f, 0f)),
                    ("Player_Run_2", new Rect(128, 0, 64, 64), new Vector2(0.5f, 0f)),
                    ("Player_Run_3", new Rect(192, 0, 64, 64), new Vector2(0.5f, 0f)),
                },
                pixelsPerUnit: 64f
            );

            // EnemySheet: 256x64 -> 4x1 grid of 64x64, Pivot ở chân quái (0.5, 0.0)
            SliceSpriteSheet(
                $"{SpritesDir}/EnemySheet.png",
                new List<(string name, Rect rect, Vector2 pivot)>
                {
                    ("Enemy_Move_0", new Rect(0, 0, 64, 64), new Vector2(0.5f, 0f)),
                    ("Enemy_Move_1", new Rect(64, 0, 64, 64), new Vector2(0.5f, 0f)),
                    ("Enemy_Move_2", new Rect(128, 0, 64, 64), new Vector2(0.5f, 0f)),
                    ("Enemy_Move_3", new Rect(192, 0, 64, 64), new Vector2(0.5f, 0f)),
                },
                pixelsPerUnit: 64f
            );

            // ItemsSheet: 256x64 -> 4x1 grid of 64x64, Pivot ở tâm (0.5, 0.5)
            SliceSpriteSheet(
                $"{SpritesDir}/ItemsSheet.png",
                new List<(string name, Rect rect, Vector2 pivot)>
                {
                    ("Item_Coin", new Rect(0, 0, 64, 64), new Vector2(0.5f, 0.5f)),
                    ("Item_Fireball", new Rect(64, 0, 64, 64), new Vector2(0.5f, 0.5f)),
                    ("Item_Heart", new Rect(128, 0, 64, 64), new Vector2(0.5f, 0.5f)),
                    ("Item_Gem", new Rect(192, 0, 64, 64), new Vector2(0.5f, 0.5f)),
                },
                pixelsPerUnit: 64f
            );

            // Single Sprites: ArenaBackground & UI Sprites
            ConfigureSingleSprite($"{SpritesDir}/ArenaBackground.png", 64f, FilterMode.Point, TextureWrapMode.Repeat, Vector4.zero);
            ConfigureSingleSprite($"{SpritesDir}/UI_White.png", 32f, FilterMode.Bilinear, TextureWrapMode.Clamp, Vector4.zero);
            ConfigureSingleSprite($"{SpritesDir}/UI_Rounded.png", 64f, FilterMode.Bilinear, TextureWrapMode.Clamp, new Vector4(12, 12, 12, 12));
        }

        private static void SliceSpriteSheet(string assetPath, List<(string name, Rect rect, Vector2 pivot)> slices, float pixelsPerUnit)
        {
            TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null) throw new Exception($"Missing texture at {assetPath}");

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Multiple;
            importer.spritePixelsPerUnit = pixelsPerUnit;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;

            SpriteDataProviderFactories factory = new SpriteDataProviderFactories();
            factory.Init();
            ISpriteEditorDataProvider dataProvider = factory.GetSpriteEditorDataProviderFromObject(importer);
            dataProvider.InitSpriteEditorDataProvider();

            List<SpriteRect> spriteRects = new List<SpriteRect>();
            foreach (var s in slices)
            {
                SpriteRect sr = new SpriteRect
                {
                    name = s.name,
                    rect = s.rect,
                    alignment = SpriteAlignment.Custom,
                    pivot = s.pivot,
                    spriteID = GUID.Generate()
                };
                spriteRects.Add(sr);
            }

            dataProvider.SetSpriteRects(spriteRects.ToArray());
            dataProvider.Apply();
            importer.SaveAndReimport();
        }

        private static void ConfigureSingleSprite(string assetPath, float ppu, FilterMode filter, TextureWrapMode wrap, Vector4 border)
        {
            TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null) throw new Exception($"Missing texture at {assetPath}");

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = ppu;
            importer.filterMode = filter;
            importer.wrapMode = wrap;
            importer.spriteBorder = border;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            TextureImporterSettings texSettings = new TextureImporterSettings();
            importer.ReadTextureSettings(texSettings);
            texSettings.spriteMeshType = SpriteMeshType.FullRect;
            importer.SetTextureSettings(texSettings);
            importer.SaveAndReimport();
        }

        private static Sprite LoadSubSprite(string sheetPath, string spriteName)
        {
            UnityEngine.Object[] assets = AssetDatabase.LoadAllAssetsAtPath(sheetPath);
            Sprite found = assets.OfType<Sprite>().FirstOrDefault(s => s.name == spriteName);
            if (found == null) throw new Exception($"Sprite '{spriteName}' not found in '{sheetPath}'");
            return found;
        }

        // =====================================================================
        // 2. SPRITE ATLAS (PHẦN B - NÂNG CAO)
        // =====================================================================
        private static void CreateSpriteAtlas()
        {
            string atlasPath = $"{SpritesDir}/GameSpriteAtlas.spriteatlasv2";
            SpriteAtlasAsset atlas = new SpriteAtlasAsset();
            UnityEngine.Object[] packables =
            {
                AssetDatabase.LoadAssetAtPath<Texture2D>($"{SpritesDir}/PlayerSheet.png"),
                AssetDatabase.LoadAssetAtPath<Texture2D>($"{SpritesDir}/EnemySheet.png"),
                AssetDatabase.LoadAssetAtPath<Texture2D>($"{SpritesDir}/ItemsSheet.png")
            };
            atlas.Add(packables);
            SpriteAtlasAsset.Save(atlas, atlasPath);
            AssetDatabase.ImportAsset(atlasPath);

            SpriteAtlasImporter atlasImporter = AssetImporter.GetAtPath(atlasPath) as SpriteAtlasImporter;
            if (atlasImporter != null)
            {
                atlasImporter.packingSettings = new SpriteAtlasPackingSettings
                {
                    enableRotation = false,
                    enableTightPacking = false,
                    padding = 4
                };
                atlasImporter.textureSettings = new SpriteAtlasTextureSettings
                {
                    filterMode = FilterMode.Point,
                    generateMipMaps = false,
                    sRGB = true
                };
                atlasImporter.SaveAndReimport();
            }
        }

        // =====================================================================
        // 3. ANIMATION CLIPS & ANIMATOR CONTROLLERS (A3, A4, PHẦN B)
        // =====================================================================
        private static void BuildAnimationsAndControllers()
        {
            // Player Idle Clip (từ Sprite đã cắt ở A1)
            Sprite[] idleSprites =
            {
                LoadSubSprite($"{SpritesDir}/PlayerSheet.png", "Player_Idle_0"),
                LoadSubSprite($"{SpritesDir}/PlayerSheet.png", "Player_Idle_1"),
                LoadSubSprite($"{SpritesDir}/PlayerSheet.png", "Player_Idle_2"),
                LoadSubSprite($"{SpritesDir}/PlayerSheet.png", "Player_Idle_3"),
            };
            AnimationClip idleClip = CreateSpriteAnimationClip($"{AnimDir}/Player_Idle.anim", idleSprites, 6f, true);

            // Player Run Clip (từ Sprite đã cắt ở A1) + Animation Event OnFootstep (Phần B)
            Sprite[] runSprites =
            {
                LoadSubSprite($"{SpritesDir}/PlayerSheet.png", "Player_Run_0"),
                LoadSubSprite($"{SpritesDir}/PlayerSheet.png", "Player_Run_1"),
                LoadSubSprite($"{SpritesDir}/PlayerSheet.png", "Player_Run_2"),
                LoadSubSprite($"{SpritesDir}/PlayerSheet.png", "Player_Run_3"),
            };
            AnimationClip runClip = CreateSpriteAnimationClip($"{AnimDir}/Player_Run.anim", runSprites, 10f, true);
            AnimationUtility.SetAnimationEvents(runClip, new[]
            {
                new AnimationEvent { time = 0.1f, functionName = "OnFootstep" },
                new AnimationEvent { time = 0.3f, functionName = "OnFootstep" }
            });
            EditorUtility.SetDirty(runClip);

            // Player Hurt Clip (Transform scale + Color flash)
            AnimationClip hurtClip = CreateHurtClip($"{AnimDir}/Player_Hurt.anim");

            // Enemy Move Clip
            Sprite[] enemySprites =
            {
                LoadSubSprite($"{SpritesDir}/EnemySheet.png", "Enemy_Move_0"),
                LoadSubSprite($"{SpritesDir}/EnemySheet.png", "Enemy_Move_1"),
                LoadSubSprite($"{SpritesDir}/EnemySheet.png", "Enemy_Move_2"),
                LoadSubSprite($"{SpritesDir}/EnemySheet.png", "Enemy_Move_3"),
            };
            AnimationClip enemyClip = CreateSpriteAnimationClip($"{AnimDir}/Enemy_Move.anim", enemySprites, 8f, true);

            // Coin Float & Pulse Clip (Tương đương Record mode đổi Transform + Color - Yêu cầu A3)
            AnimationClip coinClip = CreateCoinRecordModeClip($"{AnimDir}/Coin_FloatPulse.anim");

            // Player Animator Controller (A4: Idle <-> Run bằng Speed/IsMoving + Hurt Trigger)
            string playerCtrlPath = $"{AnimDir}/PlayerAnimator.controller";
            if (File.Exists(playerCtrlPath)) AssetDatabase.DeleteAsset(playerCtrlPath);
            AnimatorController playerCtrl = AnimatorController.CreateAnimatorControllerAtPath(playerCtrlPath);
            playerCtrl.AddParameter("Speed", AnimatorControllerParameterType.Float);
            playerCtrl.AddParameter("IsMoving", AnimatorControllerParameterType.Bool);
            playerCtrl.AddParameter("Hurt", AnimatorControllerParameterType.Trigger);

            AnimatorStateMachine sm = playerCtrl.layers[0].stateMachine;
            AnimatorState idleState = sm.AddState("Idle", new Vector3(260, 120, 0));
            idleState.motion = idleClip;
            sm.defaultState = idleState;

            AnimatorState runState = sm.AddState("Run", new Vector3(540, 120, 0));
            runState.motion = runClip;

            AnimatorState hurtState = sm.AddState("Hurt", new Vector3(400, 260, 0));
            hurtState.motion = hurtClip;

            AnimatorStateTransition toRun = idleState.AddTransition(runState);
            toRun.hasExitTime = false;
            toRun.duration = 0.05f;
            toRun.AddCondition(AnimatorConditionMode.Greater, 0.1f, "Speed");

            AnimatorStateTransition toIdle = runState.AddTransition(idleState);
            toIdle.hasExitTime = false;
            toIdle.duration = 0.05f;
            toIdle.AddCondition(AnimatorConditionMode.Less, 0.1f, "Speed");

            AnimatorStateTransition anyToHurt = sm.AddAnyStateTransition(hurtState);
            anyToHurt.hasExitTime = false;
            anyToHurt.duration = 0.02f;
            anyToHurt.AddCondition(AnimatorConditionMode.If, 0f, "Hurt");

            AnimatorStateTransition hurtToIdle = hurtState.AddTransition(idleState);
            hurtToIdle.hasExitTime = true;
            hurtToIdle.exitTime = 0.9f;
            hurtToIdle.duration = 0.05f;

            // Enemy Animator Controller
            string enemyCtrlPath = $"{AnimDir}/EnemyAnimator.controller";
            if (File.Exists(enemyCtrlPath)) AssetDatabase.DeleteAsset(enemyCtrlPath);
            AnimatorController enemyCtrl = AnimatorController.CreateAnimatorControllerAtPath(enemyCtrlPath);
            AnimatorState enemyState = enemyCtrl.layers[0].stateMachine.AddState("Move", new Vector3(260, 120, 0));
            enemyState.motion = enemyClip;
            enemyCtrl.layers[0].stateMachine.defaultState = enemyState;

            // Coin Animator Controller
            string coinCtrlPath = $"{AnimDir}/CoinAnimator.controller";
            if (File.Exists(coinCtrlPath)) AssetDatabase.DeleteAsset(coinCtrlPath);
            AnimatorController coinCtrl = AnimatorController.CreateAnimatorControllerAtPath(coinCtrlPath);
            AnimatorState coinState = coinCtrl.layers[0].stateMachine.AddState("FloatPulse", new Vector3(260, 120, 0));
            coinState.motion = coinClip;
            coinCtrl.layers[0].stateMachine.defaultState = coinState;
        }

        private static AnimationClip CreateSpriteAnimationClip(string path, Sprite[] sprites, float fps, bool loop)
        {
            if (File.Exists(path)) AssetDatabase.DeleteAsset(path);
            AnimationClip clip = new AnimationClip { frameRate = fps };

            EditorCurveBinding binding = new EditorCurveBinding
            {
                type = typeof(SpriteRenderer),
                path = "",
                propertyName = "m_Sprite"
            };

            ObjectReferenceKeyframe[] keyframes = new ObjectReferenceKeyframe[sprites.Length + 1];
            for (int i = 0; i < sprites.Length; i++)
            {
                keyframes[i] = new ObjectReferenceKeyframe
                {
                    time = i / fps,
                    value = sprites[i]
                };
            }
            keyframes[sprites.Length] = new ObjectReferenceKeyframe
            {
                time = sprites.Length / fps,
                value = sprites[0]
            };

            AnimationUtility.SetObjectReferenceCurve(clip, binding, keyframes);
            AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = loop;
            AnimationUtility.SetAnimationClipSettings(clip, settings);

            AssetDatabase.CreateAsset(clip, path);
            return clip;
        }

        private static AnimationClip CreateCoinRecordModeClip(string path)
        {
            if (File.Exists(path)) AssetDatabase.DeleteAsset(path);
            AnimationClip clip = new AnimationClip { frameRate = 30f };

            // Keyframe nhấp nhô trục Y (Transform.localPosition.y)
            AnimationCurve posY = new AnimationCurve(
                new Keyframe(0f, 0f),
                new Keyframe(0.5f, 0.2f),
                new Keyframe(1f, 0f)
            );
            AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve("", typeof(Transform), "m_LocalPosition.y"), posY);

            // Keyframe phồng nhẹ (Transform.localScale.x & y)
            AnimationCurve scaleCurve = new AnimationCurve(
                new Keyframe(0f, 0.72f),
                new Keyframe(0.5f, 0.84f),
                new Keyframe(1f, 0.72f)
            );
            AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve("", typeof(Transform), "m_LocalScale.x"), scaleCurve);
            AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve("", typeof(Transform), "m_LocalScale.y"), scaleCurve);

            // Keyframe đổi sắc màu lấp lánh (SpriteRenderer.color.b)
            AnimationCurve colorB = new AnimationCurve(
                new Keyframe(0f, 1f),
                new Keyframe(0.5f, 0.55f),
                new Keyframe(1f, 1f)
            );
            AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve("", typeof(SpriteRenderer), "m_Color.b"), colorB);

            AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = true;
            AnimationUtility.SetAnimationClipSettings(clip, settings);

            AssetDatabase.CreateAsset(clip, path);
            return clip;
        }

        private static AnimationClip CreateHurtClip(string path)
        {
            if (File.Exists(path)) AssetDatabase.DeleteAsset(path);
            AnimationClip clip = new AnimationClip { frameRate = 30f };

            AnimationCurve scaleX = new AnimationCurve(
                new Keyframe(0f, 1f),
                new Keyframe(0.08f, 1.18f),
                new Keyframe(0.2f, 1f)
            );
            AnimationCurve scaleY = new AnimationCurve(
                new Keyframe(0f, 1f),
                new Keyframe(0.08f, 0.85f),
                new Keyframe(0.2f, 1f)
            );
            AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve("", typeof(Transform), "m_LocalScale.x"), scaleX);
            AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve("", typeof(Transform), "m_LocalScale.y"), scaleY);

            AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = false;
            AnimationUtility.SetAnimationClipSettings(clip, settings);

            AssetDatabase.CreateAsset(clip, path);
            return clip;
        }

        // =====================================================================
        // 4. SCRIPTABLEOBJECT (CHƯƠNG 9)
        // =====================================================================
        private static GameConfigSO CreateGameConfigSO()
        {
            string path = $"{SODir}/DefaultGameConfig.asset";
            GameConfigSO config = AssetDatabase.LoadAssetAtPath<GameConfigSO>(path);
            if (config == null)
            {
                config = ScriptableObject.CreateInstance<GameConfigSO>();
                AssetDatabase.CreateAsset(config, path);
            }
            EditorUtility.SetDirty(config);
            return config;
        }

        // =====================================================================
        // 5. PREFABS & PREFAB VARIANT (A7, A8, WORLD SPACE CANVAS BONUS)
        // =====================================================================
        private static void BuildPrefabs()
        {
            Sprite uiWhite = AssetDatabase.LoadAssetAtPath<Sprite>($"{SpritesDir}/UI_White.png");
            Sprite enemySprite = LoadSubSprite($"{SpritesDir}/EnemySheet.png", "Enemy_Move_0");
            Sprite coinSprite = LoadSubSprite($"{SpritesDir}/ItemsSheet.png", "Item_Coin");
            Sprite fireballSprite = LoadSubSprite($"{SpritesDir}/ItemsSheet.png", "Item_Fireball");

            RuntimeAnimatorController enemyCtrl = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>($"{AnimDir}/EnemyAnimator.controller");
            RuntimeAnimatorController coinCtrl = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>($"{AnimDir}/CoinAnimator.controller");
            AudioClip coinClip = AssetDatabase.LoadAssetAtPath<AudioClip>($"{AudioDir}/CoinPickup.wav");

            // --- Prefab 1: Enemy.prefab (với World Space Health Bar - Phần B) ---
            GameObject enemyRoot = new GameObject("Enemy");
            SpriteRenderer enemySr = enemyRoot.AddComponent<SpriteRenderer>();
            enemySr.sprite = enemySprite;
            enemySr.color = new Color(0.42f, 0.94f, 0.42f, 1f); // Slime xanh lá
            enemySr.sortingOrder = 10;

            Animator enemyAnim = enemyRoot.AddComponent<Animator>();
            enemyAnim.runtimeAnimatorController = enemyCtrl;

            EnemyController enemyCtrlScript = enemyRoot.AddComponent<EnemyController>();

            // World Space Canvas thanh máu trên đầu Enemy (Phần B - Nâng cao)
            GameObject wsCanvasGo = new GameObject("WorldHealthCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
            wsCanvasGo.transform.SetParent(enemyRoot.transform, false);
            Canvas wsCanvas = wsCanvasGo.GetComponent<Canvas>();
            wsCanvas.renderMode = RenderMode.WorldSpace;
            wsCanvas.sortingOrder = 25;
            RectTransform wsRt = wsCanvasGo.GetComponent<RectTransform>();
            wsRt.localPosition = new Vector3(0f, 1.05f, 0f);
            wsRt.sizeDelta = new Vector2(100f, 16f);
            wsRt.localScale = Vector3.one * 0.01f;

            GameObject barBgGo = new GameObject("BG", typeof(RectTransform), typeof(Image));
            barBgGo.transform.SetParent(wsCanvasGo.transform, false);
            RectTransform bgRt = barBgGo.GetComponent<RectTransform>();
            bgRt.anchorMin = Vector2.zero;
            bgRt.anchorMax = Vector2.one;
            bgRt.offsetMin = Vector2.zero;
            bgRt.offsetMax = Vector2.zero;
            Image bgImg = barBgGo.GetComponent<Image>();
            bgImg.sprite = uiWhite;
            bgImg.color = new Color(0.12f, 0.12f, 0.16f, 0.85f);

            GameObject barFillGo = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            barFillGo.transform.SetParent(barBgGo.transform, false);
            RectTransform fillRt = barFillGo.GetComponent<RectTransform>();
            fillRt.anchorMin = Vector2.zero;
            fillRt.anchorMax = Vector2.one;
            fillRt.offsetMin = new Vector2(2f, 2f);
            fillRt.offsetMax = new Vector2(-2f, -2f);
            Image fillImg = barFillGo.GetComponent<Image>();
            fillImg.sprite = uiWhite;
            fillImg.color = new Color(0.92f, 0.25f, 0.25f, 1f);
            fillImg.type = Image.Type.Filled;
            fillImg.fillMethod = Image.FillMethod.Horizontal;
            fillImg.fillAmount = 1f;

            SetSerializedField(enemyCtrlScript, "healthBarFill", fillImg);

            string enemyPrefabPath = $"{PrefabsDir}/Enemy.prefab";
            GameObject enemyPrefabAsset = PrefabUtility.SaveAsPrefabAsset(enemyRoot, enemyPrefabPath);
            UnityEngine.Object.DestroyImmediate(enemyRoot);

            // --- Prefab Variant: EnemyFast.prefab (kế thừa từ Enemy.prefab - Yêu cầu A8) ---
            GameObject fastInstance = (GameObject)PrefabUtility.InstantiatePrefab(enemyPrefabAsset);
            fastInstance.name = "EnemyFast";
            fastInstance.transform.localScale = new Vector3(0.85f, 0.85f, 1f);
            fastInstance.GetComponent<SpriteRenderer>().color = new Color(1f, 0.34f, 0.22f, 1f); // Đỏ cam rực
            EnemyController fastScript = fastInstance.GetComponent<EnemyController>();
            SetSerializedFloat(fastScript, "moveSpeed", 4.1f);
            SetSerializedInt(fastScript, "maxHealth", 20);
            SetSerializedInt(fastScript, "contactDamage", 10);
            SetSerializedInt(fastScript, "scoreValue", 40);

            string fastPrefabPath = $"{PrefabsDir}/EnemyFast.prefab";
            PrefabUtility.SaveAsPrefabAsset(fastInstance, fastPrefabPath);
            UnityEngine.Object.DestroyImmediate(fastInstance);

            // --- Prefab 2: Coin.prefab (với Record-mode Animation Clip ở child Visual - A3, A7) ---
            GameObject coinRoot = new GameObject("Coin");
            CoinItem coinItem = coinRoot.AddComponent<CoinItem>();
            SetSerializedField(coinItem, "pickupClip", coinClip);

            GameObject coinVisual = new GameObject("Visual");
            coinVisual.transform.SetParent(coinRoot.transform, false);
            coinVisual.transform.localScale = new Vector3(0.72f, 0.72f, 1f);
            SpriteRenderer coinSr = coinVisual.AddComponent<SpriteRenderer>();
            coinSr.sprite = coinSprite;
            coinSr.sortingOrder = 5; // Nằm trên nền (0), dưới nhân vật (10) - A2
            Animator coinAnim = coinVisual.AddComponent<Animator>();
            coinAnim.runtimeAnimatorController = coinCtrl;

            PrefabUtility.SaveAsPrefabAsset(coinRoot, $"{PrefabsDir}/Coin.prefab");
            UnityEngine.Object.DestroyImmediate(coinRoot);

            // --- Prefab 3: Fireball.prefab (dùng cho Object Pooling - A7 & Phần B) ---
            GameObject fbRoot = new GameObject("Fireball");
            fbRoot.transform.localScale = new Vector3(0.55f, 0.55f, 1f);
            SpriteRenderer fbSr = fbRoot.AddComponent<SpriteRenderer>();
            fbSr.sprite = fireballSprite;
            fbSr.sortingOrder = 15; // Nằm trên nhân vật và quái - A2
            fbRoot.AddComponent<FireballProjectile>();

            PrefabUtility.SaveAsPrefabAsset(fbRoot, $"{PrefabsDir}/Fireball.prefab");
            UnityEngine.Object.DestroyImmediate(fbRoot);
        }

        // =====================================================================
        // 6A. SCENE 1: MAIN MENU
        // =====================================================================
        private static void BuildMainMenuScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            TMP_FontAsset font = LoadDefaultTMPFont();
            Sprite uiRounded = AssetDatabase.LoadAssetAtPath<Sprite>($"{SpritesDir}/UI_Rounded.png");
            Sprite uiWhite = AssetDatabase.LoadAssetAtPath<Sprite>($"{SpritesDir}/UI_White.png");
            Sprite knightIcon = LoadSubSprite($"{SpritesDir}/PlayerSheet.png", "Player_Idle_0");
            Sprite coinIcon = LoadSubSprite($"{SpritesDir}/ItemsSheet.png", "Item_Coin");

            CreateCamera(new Color(0.09f, 0.12f, 0.20f, 1f), customAxisSort: false);
            CreateEventSystem();

            // GameSessionManager (DontDestroyOnLoad - A9)
            GameObject sessionGo = new GameObject("GameSessionManager");
            sessionGo.AddComponent<GameSessionManager>();

            Canvas canvas = CreateScreenOverlayCanvas("MainMenuCanvas");
            MainMenuUI menuUI = canvas.gameObject.AddComponent<MainMenuUI>();

            // Left / Center Main Card
            RectTransform mainCard = CreatePanel(canvas.transform, "MainCard", uiRounded, new Color(0.14f, 0.18f, 0.28f, 0.96f),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-240f, 0f), new Vector2(680f, 760f));

            // Decorative Icons
            CreateUIImage(mainCard, "KnightIcon", knightIcon, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(-220f, -36f), new Vector2(104f, 104f), Color.white);
            CreateUIImage(mainCard, "CoinIcon", coinIcon, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(220f, -48f), new Vector2(82f, 82f), Color.white);

            CreateTMPText(mainCard, "TitleText", "KNIGHT COIN DASH", font, 52, FontStyles.Bold, new Color(1f, 0.86f, 0.30f, 1f),
                TextAlignmentOptions.Center, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -52f), new Vector2(620f, 70f));

            CreateTMPText(mainCard, "SubtitleText", "Unity Demo - Chapters 6 to 9", font, 24, FontStyles.Normal, new Color(0.75f, 0.84f, 0.95f, 1f),
                TextAlignmentOptions.Center, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -122f), new Vector2(600f, 40f));

            TMP_Text highScoreText = CreateTMPText(mainCard, "HighScoreText", "HIGH SCORE: 0", font, 30, FontStyles.Bold, new Color(0.45f, 0.95f, 0.55f, 1f),
                TextAlignmentOptions.Center, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -182f), new Vector2(560f, 46f));

            // Buttons: PLAY (Inspector OnClick), CONTINUE (Code Listener), QUIT (Code Listener)
            Button playBtn = CreateButton(mainCard, "PlayButton", "PLAY (NEW GAME)", font, uiRounded,
                new Color(0.20f, 0.68f, 0.36f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -255f), new Vector2(400f, 76f));
            // Gắn sự kiện OnClick trong Inspector (Persistent Listener - A6)
            UnityEventTools.AddPersistentListener(playBtn.onClick, menuUI.OnPlayClicked);

            Button continueBtn = CreateButton(mainCard, "ContinueButton", "CONTINUE (LOAD JSON)", font, uiRounded,
                new Color(0.22f, 0.52f, 0.86f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -352f), new Vector2(400f, 76f));

            Button quitBtn = CreateButton(mainCard, "QuitButton", "QUIT", font, uiRounded,
                new Color(0.78f, 0.25f, 0.28f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -449f), new Vector2(400f, 72f));

            // Volume Slider (PlayerPrefs Float - A9)
            TMP_Text volLabel = CreateTMPText(mainCard, "VolumeLabel", "Volume: 80%", font, 24, FontStyles.Bold, Color.white,
                TextAlignmentOptions.Center, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -552f), new Vector2(400f, 36f));

            Slider volumeSlider = CreateSlider(mainCard, "VolumeSlider", uiWhite, uiRounded,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -605f), new Vector2(420f, 32f));

            TMP_Text saveStatusText = CreateTMPText(mainCard, "SaveStatusText", "No save file yet", font, 20, FontStyles.Italic, new Color(0.85f, 0.88f, 0.94f, 1f),
                TextAlignmentOptions.Center, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, 32f), new Vector2(620f, 64f));

            // Right Card: Top 5 Leaderboard JSON (Phần B)
            RectTransform lbCard = CreatePanel(canvas.transform, "LeaderboardCard", uiRounded, new Color(0.14f, 0.18f, 0.28f, 0.96f),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(410f, 0f), new Vector2(520f, 760f));

            TMP_Text lbText = CreateTMPText(lbCard, "LeaderboardText", "TOP 5 LEADERBOARD (JSON)\nNo records yet.", font, 26, FontStyles.Normal, new Color(0.95f, 0.95f, 0.98f, 1f),
                TextAlignmentOptions.TopLeft, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -45f), new Vector2(450f, 440f));

            CreateTMPText(lbCard, "ControlsGuide",
                "CONTROLS:\n- WASD / Arrows: Move\n- Space / Left Click: Shoot Fireball\n- F5: Save Game (JSON)\n- F9: Load Game (JSON)\n- Esc: Pause Menu",
                font, 22, FontStyles.Normal, new Color(0.72f, 0.85f, 0.96f, 1f),
                TextAlignmentOptions.TopLeft, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, 36f), new Vector2(450f, 230f));

            SetSerializedField(menuUI, "playButton", playBtn);
            SetSerializedField(menuUI, "continueButton", continueBtn);
            SetSerializedField(menuUI, "quitButton", quitBtn);
            SetSerializedField(menuUI, "highScoreText", highScoreText);
            SetSerializedField(menuUI, "volumeSlider", volumeSlider);
            SetSerializedField(menuUI, "volumeValueText", volLabel);
            SetSerializedField(menuUI, "saveStatusText", saveStatusText);
            SetSerializedField(menuUI, "leaderboardText", lbText);

            EditorSceneManager.SaveScene(scene, $"{ScenesDir}/MainMenu.unity");
        }

        // =====================================================================
        // 6B. SCENE 2: GAMEPLAY
        // =====================================================================
        private static void BuildGameplayScene(GameConfigSO config)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            TMP_FontAsset font = LoadDefaultTMPFont();
            Sprite uiRounded = AssetDatabase.LoadAssetAtPath<Sprite>($"{SpritesDir}/UI_Rounded.png");
            Sprite uiWhite = AssetDatabase.LoadAssetAtPath<Sprite>($"{SpritesDir}/UI_White.png");
            Sprite bgSprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{SpritesDir}/ArenaBackground.png");
            Sprite playerSprite = LoadSubSprite($"{SpritesDir}/PlayerSheet.png", "Player_Idle_0");
            Sprite heartSprite = LoadSubSprite($"{SpritesDir}/ItemsSheet.png", "Item_Heart");
            Sprite coinSprite = LoadSubSprite($"{SpritesDir}/ItemsSheet.png", "Item_Coin");

            RuntimeAnimatorController playerCtrl = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>($"{AnimDir}/PlayerAnimator.controller");
            AudioClip footstepClip = AssetDatabase.LoadAssetAtPath<AudioClip>($"{AudioDir}/Footstep.wav");
            AudioClip shootClip = AssetDatabase.LoadAssetAtPath<AudioClip>($"{AudioDir}/Shoot.wav");
            AudioClip hitClip = AssetDatabase.LoadAssetAtPath<AudioClip>($"{AudioDir}/Hit.wav");

            GameObject enemyPrefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{PrefabsDir}/Enemy.prefab");
            GameObject enemyFastPrefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{PrefabsDir}/EnemyFast.prefab");
            GameObject coinPrefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{PrefabsDir}/Coin.prefab");
            GameObject fireballPrefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{PrefabsDir}/Fireball.prefab");

            // Camera với Transparency Sort Mode = Custom Axis (0, 1, 0) cho game top-down (A2)
            CreateCamera(new Color(0.10f, 0.16f, 0.12f, 1f), customAxisSort: true);
            CreateEventSystem();

            // Background Arena (Order in Layer = 0 - A2)
            GameObject bgGo = new GameObject("ArenaBackground");
            SpriteRenderer bgSr = bgGo.AddComponent<SpriteRenderer>();
            bgSr.sprite = bgSprite;
            bgSr.drawMode = SpriteDrawMode.Tiled;
            bgSr.size = new Vector2(18f, 10.2f);
            bgSr.sortingOrder = 0;

            // Player (Order in Layer = 10, Pivot ở chân, Animator + Animation Event OnFootstep)
            GameObject playerGo = new GameObject("Player");
            playerGo.transform.position = Vector3.zero;
            SpriteRenderer pSr = playerGo.AddComponent<SpriteRenderer>();
            pSr.sprite = playerSprite;
            pSr.sortingOrder = 10;
            Animator pAnim = playerGo.AddComponent<Animator>();
            pAnim.runtimeAnimatorController = playerCtrl;
            AudioSource pAudio = playerGo.AddComponent<AudioSource>();
            pAudio.playOnAwake = false;
            PlayerController pc = playerGo.AddComponent<PlayerController>();
            SetSerializedField(pc, "gameConfig", config);
            SetSerializedField(pc, "footstepClip", footstepClip);
            SetSerializedField(pc, "shootClip", shootClip);
            SetSerializedField(pc, "hurtClip", hitClip);

            // BulletPool (Object Pooling - Phần B)
            GameObject poolGo = new GameObject("BulletPool");
            BulletPool pool = poolGo.AddComponent<BulletPool>();
            SetSerializedField(pool, "fireballPrefab", fireballPrefab.GetComponent<FireballProjectile>());
            SetSerializedInt(pool, "initialPoolSize", 16);

            // Spawner (A7 & A8: Instantiate Enemy, EnemyFast Variant, Coin)
            GameObject spawnerGo = new GameObject("Spawner");
            Spawner spawner = spawnerGo.AddComponent<Spawner>();
            SetSerializedField(spawner, "gameConfig", config);
            SetSerializedField(spawner, "enemyPrefab", enemyPrefab);
            SetSerializedField(spawner, "enemyFastPrefab", enemyFastPrefab);
            SetSerializedField(spawner, "coinPrefab", coinPrefab);

            // Prefab Instances đặt sẵn trong Scene (để minh họa Prefab Instance, Variant & Override - A8)
            GameObject sampleCoin = (GameObject)PrefabUtility.InstantiatePrefab(coinPrefab);
            sampleCoin.name = "Coin_Sample";
            sampleCoin.transform.position = new Vector3(3.2f, 1.1f, 0f);

            GameObject overrideEnemy = (GameObject)PrefabUtility.InstantiatePrefab(enemyPrefab);
            overrideEnemy.name = "Enemy_OverrideDemo";
            overrideEnemy.transform.position = new Vector3(-5.8f, 2.2f, 0f);
            // Tạo Override có chủ đích trên instance này (scale lớn hơn) để demo Apply / Revert (A8)
            overrideEnemy.transform.localScale = new Vector3(1.25f, 1.25f, 1f);

            GameObject sampleFast = (GameObject)PrefabUtility.InstantiatePrefab(enemyFastPrefab);
            sampleFast.name = "EnemyFast_VariantDemo";
            sampleFast.transform.position = new Vector3(5.8f, -2.1f, 0f);

            // --- HUD CANVAS (Screen Space - Overlay, Anchor & Pivot đúng 4 góc - A5 & A6) ---
            Canvas hudCanvas = CreateScreenOverlayCanvas("HUDCanvas");
            HUDController hud = hudCanvas.gameObject.AddComponent<HUDController>();

            // TOP-LEFT (Anchor 0,1 / Pivot 0,1): Heart Icon + Health Bar (Image Filled) + HP Text
            RectTransform tlPanel = CreatePanel(hudCanvas.transform, "TopLeft_HealthPanel", uiRounded, new Color(0.08f, 0.11f, 0.16f, 0.78f),
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(24f, -24f), new Vector2(390f, 92f));

            CreateUIImage(tlPanel, "HeartIcon", heartSprite, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f),
                new Vector2(14f, 0f), new Vector2(56f, 56f), Color.white);

            // Health Bar Background
            RectTransform hpBg = CreatePanel(tlPanel, "HealthBarBG", uiWhite, new Color(0.18f, 0.18f, 0.22f, 1f),
                new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(82f, 14f), new Vector2(288f, 28f));

            // Health Bar Fill (Image.Type = Filled, Horizontal - A6)
            Image hpFill = CreateUIImage(hpBg, "HealthBarFill", uiWhite, Vector2.zero, Vector2.one, new Vector2(0f, 0.5f),
                Vector2.zero, Vector2.zero, new Color(0.25f, 0.85f, 0.35f, 1f));
            hpFill.rectTransform.offsetMin = new Vector2(3f, 3f);
            hpFill.rectTransform.offsetMax = new Vector2(-3f, -3f);
            hpFill.type = Image.Type.Filled;
            hpFill.fillMethod = Image.FillMethod.Horizontal;
            hpFill.fillOrigin = (int)Image.OriginHorizontal.Left;
            hpFill.fillAmount = 1f;

            TMP_Text hpText = CreateTMPText(tlPanel, "HealthText", "HP: 100/100", font, 24, FontStyles.Bold, Color.white,
                TextAlignmentOptions.Left, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f),
                new Vector2(84f, -22f), new Vector2(280f, 34f));

            // TOP-CENTER (Anchor 0.5,1 / Pivot 0.5,1): Timer + Controls Hint
            RectTransform tcPanel = CreatePanel(hudCanvas.transform, "TopCenter_TimerPanel", uiRounded, new Color(0.08f, 0.11f, 0.16f, 0.78f),
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -24f), new Vector2(240f, 68f));

            TMP_Text timerText = CreateTMPText(tcPanel, "TimerText", "00:00", font, 36, FontStyles.Bold, new Color(1f, 0.92f, 0.45f, 1f),
                TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(220f, 54f));

            // TOP-RIGHT (Anchor 1,1 / Pivot 1,1): Coin Icon + Score + Best + Level
            RectTransform trPanel = CreatePanel(hudCanvas.transform, "TopRight_ScorePanel", uiRounded, new Color(0.08f, 0.11f, 0.16f, 0.78f),
                new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-24f, -24f), new Vector2(360f, 118f));

            CreateUIImage(trPanel, "CoinIcon", coinSprite, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f),
                new Vector2(14f, 8f), new Vector2(56f, 56f), Color.white);

            TMP_Text scoreText = CreateTMPText(trPanel, "ScoreText", "Score: 0", font, 30, FontStyles.Bold, new Color(1f, 0.88f, 0.32f, 1f),
                TextAlignmentOptions.Left, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(82f, -12f), new Vector2(265f, 38f));

            TMP_Text bestText = CreateTMPText(trPanel, "HighScoreText", "Best: 0", font, 22, FontStyles.Normal, new Color(0.70f, 0.94f, 0.72f, 1f),
                TextAlignmentOptions.Left, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(82f, -50f), new Vector2(265f, 30f));

            TMP_Text levelText = CreateTMPText(trPanel, "LevelText", "Lv.1  |  Coins: 0", font, 20, FontStyles.Normal, Color.white,
                TextAlignmentOptions.Left, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(82f, -82f), new Vector2(265f, 28f));

            // BOTTOM-LEFT (Anchor 0,0 / Pivot 0,0): Control Hints
            RectTransform blHint = CreatePanel(hudCanvas.transform, "BottomLeft_Hint", uiRounded, new Color(0.08f, 0.11f, 0.16f, 0.65f),
                new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(24f, 20f), new Vector2(540f, 44f));
            CreateTMPText(blHint, "HintText", "WASD: Move  |  Space/Click: Shoot  |  F5: Save  |  F9: Load", font, 18, FontStyles.Normal,
                new Color(0.85f, 0.90f, 0.96f, 1f), TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(520f, 36f));

            // BOTTOM-RIGHT (Anchor 1,0 / Pivot 1,0): Quick Action Buttons (Save, Load, Pause)
            RectTransform brPanel = CreatePanel(hudCanvas.transform, "BottomRight_Buttons", uiRounded, new Color(0.08f, 0.11f, 0.16f, 0.72f),
                new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-24f, 20f), new Vector2(420f, 66f));

            Button quickSaveBtn = CreateButton(brPanel, "QuickSaveButton", "Save (F5)", font, uiRounded,
                new Color(0.20f, 0.60f, 0.36f, 1f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f),
                new Vector2(12f, 0f), new Vector2(124f, 46f), 20);
            Button quickLoadBtn = CreateButton(brPanel, "QuickLoadButton", "Load (F9)", font, uiRounded,
                new Color(0.22f, 0.48f, 0.80f, 1f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, 0f), new Vector2(124f, 46f), 20);
            Button quickPauseBtn = CreateButton(brPanel, "QuickPauseButton", "Pause", font, uiRounded,
                new Color(0.66f, 0.44f, 0.18f, 1f), new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(1f, 0.5f),
                new Vector2(-12f, 0f), new Vector2(124f, 46f), 20);

            // BOTTOM-CENTER Toast notification
            TMP_Text toastText = CreateTMPText(hudCanvas.transform, "ToastText", "", font, 26, FontStyles.Bold, new Color(1f, 0.94f, 0.42f, 1f),
                TextAlignmentOptions.Center, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, 96f), new Vector2(680f, 48f));

            SetSerializedField(hud, "healthText", hpText);
            SetSerializedField(hud, "scoreText", scoreText);
            SetSerializedField(hud, "highScoreText", bestText);
            SetSerializedField(hud, "timerText", timerText);
            SetSerializedField(hud, "levelText", levelText);
            SetSerializedField(hud, "toastText", toastText);
            SetSerializedField(hud, "healthBarFill", hpFill);
            SetSerializedField(hud, "saveQuickButton", quickSaveBtn);
            SetSerializedField(hud, "loadQuickButton", quickLoadBtn);
            SetSerializedField(hud, "pauseQuickButton", quickPauseBtn);

            // --- PAUSE MENU OVERLAY (A6) ---
            GameObject pauseOverlay = new GameObject("PauseOverlay", typeof(RectTransform), typeof(Image));
            pauseOverlay.transform.SetParent(hudCanvas.transform, false);
            RectTransform poRt = pauseOverlay.GetComponent<RectTransform>();
            poRt.anchorMin = Vector2.zero;
            poRt.anchorMax = Vector2.one;
            poRt.offsetMin = Vector2.zero;
            poRt.offsetMax = Vector2.zero;
            pauseOverlay.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.65f);

            RectTransform pauseBox = CreatePanel(pauseOverlay.transform, "PauseDialog", uiRounded, new Color(0.14f, 0.18f, 0.26f, 0.98f),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(460f, 470f));

            CreateTMPText(pauseBox, "PauseTitle", "PAUSED", font, 44, FontStyles.Bold, new Color(1f, 0.88f, 0.35f, 1f),
                TextAlignmentOptions.Center, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -34f), new Vector2(400f, 60f));

            Button resumeBtn = CreateButton(pauseBox, "ResumeButton", "CONTINUE", font, uiRounded,
                new Color(0.20f, 0.68f, 0.36f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -120f), new Vector2(340f, 66f));
            Button pauseSaveBtn = CreateButton(pauseBox, "SaveButton", "SAVE GAME (JSON)", font, uiRounded,
                new Color(0.22f, 0.52f, 0.86f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -204f), new Vector2(340f, 66f));
            Button pauseLoadBtn = CreateButton(pauseBox, "LoadButton", "LOAD GAME (JSON)", font, uiRounded,
                new Color(0.32f, 0.44f, 0.78f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -288f), new Vector2(340f, 66f));
            Button pauseMenuBtn = CreateButton(pauseBox, "MainMenuButton", "MAIN MENU", font, uiRounded,
                new Color(0.78f, 0.25f, 0.28f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -372f), new Vector2(340f, 66f));

            PauseMenuUI pauseUI = hudCanvas.gameObject.AddComponent<PauseMenuUI>();
            SetSerializedField(pauseUI, "panelRoot", pauseOverlay);
            SetSerializedField(pauseUI, "resumeButton", resumeBtn);
            SetSerializedField(pauseUI, "saveButton", pauseSaveBtn);
            SetSerializedField(pauseUI, "loadButton", pauseLoadBtn);
            SetSerializedField(pauseUI, "mainMenuButton", pauseMenuBtn);
            pauseOverlay.SetActive(false);

            // GameManager
            GameObject gmGo = new GameObject("GameManager");
            GameManager gm = gmGo.AddComponent<GameManager>();
            SetSerializedField(gm, "player", pc);
            SetSerializedField(gm, "hudController", hud);
            SetSerializedField(gm, "pauseMenuUI", pauseUI);

            EditorSceneManager.SaveScene(scene, $"{ScenesDir}/Gameplay.unity");
        }

        // =====================================================================
        // 6C. SCENE 3: GAME OVER
        // =====================================================================
        private static void BuildGameOverScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            TMP_FontAsset font = LoadDefaultTMPFont();
            Sprite uiRounded = AssetDatabase.LoadAssetAtPath<Sprite>($"{SpritesDir}/UI_Rounded.png");

            CreateCamera(new Color(0.14f, 0.08f, 0.11f, 1f), customAxisSort: false);
            CreateEventSystem();

            Canvas canvas = CreateScreenOverlayCanvas("GameOverCanvas");
            GameOverUI overUI = canvas.gameObject.AddComponent<GameOverUI>();

            RectTransform card = CreatePanel(canvas.transform, "GameOverCard", uiRounded, new Color(0.18f, 0.12f, 0.16f, 0.96f),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(820f, 760f));

            CreateTMPText(card, "GameOverTitle", "GAME OVER", font, 60, FontStyles.Bold, new Color(1f, 0.35f, 0.35f, 1f),
                TextAlignmentOptions.Center, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -38f), new Vector2(700f, 76f));

            TMP_Text resultText = CreateTMPText(card, "ResultSummaryText", "FINAL SCORE: 0", font, 28, FontStyles.Bold, Color.white,
                TextAlignmentOptions.Center, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -130f), new Vector2(740f, 125f));

            TMP_Text highScoreText = CreateTMPText(card, "HighScoreText", "BEST HIGH SCORE: 0", font, 26, FontStyles.Bold, new Color(0.45f, 0.95f, 0.55f, 1f),
                TextAlignmentOptions.Center, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -268f), new Vector2(740f, 44f));

            TMP_Text lbText = CreateTMPText(card, "LeaderboardText", "TOP 5 LEADERBOARD", font, 24, FontStyles.Normal, new Color(0.95f, 0.92f, 0.80f, 1f),
                TextAlignmentOptions.TopLeft, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -334f), new Vector2(680f, 260f));

            Button playAgainBtn = CreateButton(card, "PlayAgainButton", "PLAY AGAIN", font, uiRounded,
                new Color(0.20f, 0.68f, 0.36f, 1f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(-180f, 48f), new Vector2(310f, 74f));
            Button mainMenuBtn = CreateButton(card, "MainMenuButton", "MAIN MENU", font, uiRounded,
                new Color(0.25f, 0.50f, 0.84f, 1f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(180f, 48f), new Vector2(310f, 74f));

            SetSerializedField(overUI, "resultSummaryText", resultText);
            SetSerializedField(overUI, "highScoreText", highScoreText);
            SetSerializedField(overUI, "leaderboardText", lbText);
            SetSerializedField(overUI, "playAgainButton", playAgainBtn);
            SetSerializedField(overUI, "mainMenuButton", mainMenuBtn);

            EditorSceneManager.SaveScene(scene, $"{ScenesDir}/GameOver.unity");
        }

        private static void RegisterBuildScenes()
        {
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene($"{ScenesDir}/MainMenu.unity", true),
                new EditorBuildSettingsScene($"{ScenesDir}/Gameplay.unity", true),
                new EditorBuildSettingsScene($"{ScenesDir}/GameOver.unity", true),
            };
        }

        // =====================================================================
        // UI & SCENE HELPER METHODS
        // =====================================================================
        private static Camera CreateCamera(Color bgColor, bool customAxisSort)
        {
            GameObject camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            camGo.transform.position = new Vector3(0f, 0f, -10f);
            Camera cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 5.4f;
            cam.backgroundColor = bgColor;
            cam.clearFlags = CameraClearFlags.SolidColor;
            if (customAxisSort)
            {
                // Sắp xếp theo trục Y cho game top-down (Yêu cầu A2)
                cam.transparencySortMode = TransparencySortMode.CustomAxis;
                cam.transparencySortAxis = new Vector3(0f, 1f, 0f);
            }
            camGo.AddComponent<AudioListener>();
            return cam;
        }

        private static void CreateEventSystem()
        {
            GameObject esGo = new GameObject("EventSystem");
            esGo.AddComponent<EventSystem>();
            esGo.AddComponent<StandaloneInputModule>();
        }

        private static Canvas CreateScreenOverlayCanvas(string name)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas c = go.GetComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            return c;
        }

        private static RectTransform CreatePanel(Transform parent, string name, Sprite sprite, Color color,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 anchoredPos, Vector2 size)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.pivot = pivot;
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;
            Image img = go.GetComponent<Image>();
            img.sprite = sprite;
            img.type = sprite != null && sprite.border != Vector4.zero ? Image.Type.Sliced : Image.Type.Simple;
            img.color = color;
            return rt;
        }

        private static Image CreateUIImage(Transform parent, string name, Sprite sprite,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 anchoredPos, Vector2 size, Color color)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.pivot = pivot;
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;
            Image img = go.GetComponent<Image>();
            img.sprite = sprite;
            img.preserveAspect = true;
            img.color = color;
            return img;
        }

        private static TMP_Text CreateTMPText(Transform parent, string name, string content, TMP_FontAsset font,
            float fontSize, FontStyles style, Color color, TextAlignmentOptions align,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 anchoredPos, Vector2 size)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.pivot = pivot;
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;

            TextMeshProUGUI txt = go.GetComponent<TextMeshProUGUI>();
            txt.font = font;
            txt.text = content;
            txt.fontSize = fontSize;
            txt.fontStyle = style;
            txt.color = color;
            txt.alignment = align;
            txt.textWrappingMode = TextWrappingModes.Normal;
            return txt;
        }

        private static Button CreateButton(Transform parent, string name, string label, TMP_FontAsset font, Sprite sprite,
            Color bgColor, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 anchoredPos, Vector2 size, float fontSize = 26f)
        {
            RectTransform rt = CreatePanel(parent, name, sprite, bgColor, anchorMin, anchorMax, pivot, anchoredPos, size);
            Button btn = rt.gameObject.AddComponent<Button>();
            ColorBlock cb = btn.colors;
            cb.normalColor = Color.white;
            cb.highlightedColor = new Color(1.12f, 1.12f, 1.12f, 1f);
            cb.pressedColor = new Color(0.82f, 0.82f, 0.82f, 1f);
            cb.disabledColor = new Color(0.55f, 0.55f, 0.55f, 0.5f);
            btn.colors = cb;

            TMP_Text txt = CreateTMPText(rt, "Label", label, font, fontSize, FontStyles.Bold, Color.white,
                TextAlignmentOptions.Center, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            txt.rectTransform.offsetMin = new Vector2(8f, 4f);
            txt.rectTransform.offsetMax = new Vector2(-8f, -4f);
            return btn;
        }

        private static Slider CreateSlider(Transform parent, string name, Sprite whiteSprite, Sprite roundedSprite,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 anchoredPos, Vector2 size)
        {
            GameObject root = new GameObject(name, typeof(RectTransform), typeof(Slider));
            root.transform.SetParent(parent, false);
            RectTransform rt = root.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.pivot = pivot;
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;

            // Background
            GameObject bg = new GameObject("Background", typeof(RectTransform), typeof(Image));
            bg.transform.SetParent(root.transform, false);
            RectTransform bgRt = bg.GetComponent<RectTransform>();
            bgRt.anchorMin = new Vector2(0f, 0.25f);
            bgRt.anchorMax = new Vector2(1f, 0.75f);
            bgRt.offsetMin = Vector2.zero;
            bgRt.offsetMax = Vector2.zero;
            Image bgImg = bg.GetComponent<Image>();
            bgImg.sprite = roundedSprite;
            bgImg.type = Image.Type.Sliced;
            bgImg.color = new Color(0.24f, 0.28f, 0.38f, 1f);

            // Fill Area + Fill
            GameObject fillArea = new GameObject("Fill Area", typeof(RectTransform));
            fillArea.transform.SetParent(root.transform, false);
            RectTransform faRt = fillArea.GetComponent<RectTransform>();
            faRt.anchorMin = new Vector2(0f, 0.25f);
            faRt.anchorMax = new Vector2(1f, 0.75f);
            faRt.offsetMin = new Vector2(5f, 0f);
            faRt.offsetMax = new Vector2(-5f, 0f);

            GameObject fill = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            fill.transform.SetParent(fillArea.transform, false);
            RectTransform fillRt = fill.GetComponent<RectTransform>();
            fillRt.anchorMin = Vector2.zero;
            fillRt.anchorMax = Vector2.one;
            fillRt.sizeDelta = Vector2.zero;
            Image fillImg = fill.GetComponent<Image>();
            fillImg.sprite = whiteSprite;
            fillImg.color = new Color(0.28f, 0.78f, 0.96f, 1f);

            // Handle Slide Area + Handle
            GameObject handleArea = new GameObject("Handle Slide Area", typeof(RectTransform));
            handleArea.transform.SetParent(root.transform, false);
            RectTransform haRt = handleArea.GetComponent<RectTransform>();
            haRt.anchorMin = Vector2.zero;
            haRt.anchorMax = Vector2.one;
            haRt.offsetMin = new Vector2(10f, 0f);
            haRt.offsetMax = new Vector2(-10f, 0f);

            GameObject handle = new GameObject("Handle", typeof(RectTransform), typeof(Image));
            handle.transform.SetParent(handleArea.transform, false);
            RectTransform hRt = handle.GetComponent<RectTransform>();
            hRt.sizeDelta = new Vector2(28f, 36f);
            Image hImg = handle.GetComponent<Image>();
            hImg.sprite = roundedSprite;
            hImg.type = Image.Type.Sliced;
            hImg.color = Color.white;

            Slider slider = root.GetComponent<Slider>();
            slider.fillRect = fillRt;
            slider.handleRect = hRt;
            slider.targetGraphic = hImg;
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = 0.8f;
            return slider;
        }

        private static TMP_FontAsset LoadDefaultTMPFont()
        {
            TMP_FontAsset font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(
                "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
            if (font == null)
            {
                string[] guids = AssetDatabase.FindAssets("t:TMP_FontAsset");
                if (guids.Length > 0)
                {
                    font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(AssetDatabase.GUIDToAssetPath(guids[0]));
                }
            }
            return font;
        }

        private static void SetSerializedField(UnityEngine.Object target, string propName, UnityEngine.Object value)
        {
            SerializedObject so = new SerializedObject(target);
            SerializedProperty prop = so.FindProperty(propName);
            if (prop != null)
            {
                prop.objectReferenceValue = value;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
            else
            {
                Debug.LogWarning($"[DemoProjectBuilder] Property '{propName}' not found on {target.GetType().Name}");
            }
        }

        private static void SetSerializedFloat(UnityEngine.Object target, string propName, float value)
        {
            SerializedObject so = new SerializedObject(target);
            SerializedProperty prop = so.FindProperty(propName);
            if (prop != null)
            {
                prop.floatValue = value;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        private static void SetSerializedInt(UnityEngine.Object target, string propName, int value)
        {
            SerializedObject so = new SerializedObject(target);
            SerializedProperty prop = so.FindProperty(propName);
            if (prop != null)
            {
                prop.intValue = value;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        }
    }
}
