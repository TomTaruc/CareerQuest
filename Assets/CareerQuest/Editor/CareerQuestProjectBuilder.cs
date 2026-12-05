using System.Collections.Generic;
using System.IO;
using CareerQuest.Core;
using CareerQuest.Interaction;
using CareerQuest.Player;
using CareerQuest.UI;
using TMPro;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using UnityEngine.U2D;

namespace CareerQuest.Editor
{
    /// <summary>
    /// Deterministic Unity Editor builder for CareerQuest.
    /// Configures pixel-art texture/audio importers, populates asset catalogs,
    /// assembles all 7 scenes & prefabs, configures Build Settings, and supports
    /// batch-mode WebGL builds and QA screenshot capture.
    /// </summary>
    public static class CareerQuestProjectBuilder
    {
        private const string Root = "Assets/CareerQuest";
        private const string ScenesDir = Root + "/Scenes";
        private const string PrefabsDir = Root + "/Prefabs";
        private const string ResourcesDir = Root + "/Resources";

        [MenuItem("CareerQuest/1. Build Entire Project (Assets + Scenes + Build Settings)")]
        public static void BuildAll()
        {
            EnsureDirectories();
            EnsureTmpEssentialResources();
            EnsureInputSystemEnabled();
            CopyAudioIntoResources();
            ConfigureAllArtImporters();
            ConfigureAudioImporters();
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

            var catalog = BuildAssetCatalog();
            BuildConfigAsset();

            BuildMainMenuScene();
            BuildOfficeEntranceScene(catalog);
            BuildCareerLobbyScene(catalog);
            BuildSimpleUiScene(SceneNames.InterviewRoom, typeof(InterviewRoomController));
            BuildSimpleUiScene(SceneNames.ResultsView, typeof(ResultsViewController));
            BuildSimpleUiScene(SceneNames.TrialMission, typeof(TrialMissionController));
            BuildSimpleUiScene(SceneNames.CareerRoadmap, typeof(RoadmapViewController));

            ConfigureBuildSettings();
            ConfigurePlayerSettings();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[CareerQuest] BuildAll completed cleanly: 7 scenes, prefabs, catalog, and build settings ready.");
        }

        [MenuItem("CareerQuest/2. Build WebGL Release")]
        public static void BuildWebGL()
        {
            BuildAll();
            string outDir = Path.GetFullPath("Builds/WebGL");
            Directory.CreateDirectory(outDir);

            PlayerSettings.WebGL.template = "PROJECT:CareerQuest";
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled; // Works cleanly on any static HTTP server
            PlayerSettings.WebGL.decompressionFallback = true;
            PlayerSettings.WebGL.dataCaching = true;

            var scenes = new List<string>();
            foreach (var s in EditorBuildSettings.scenes)
            {
                if (s.enabled) scenes.Add(s.path);
            }

            var opts = new BuildPlayerOptions
            {
                scenes = scenes.ToArray(),
                locationPathName = outDir,
                target = BuildTarget.WebGL,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(opts);
            if (report.summary.result != BuildResult.Succeeded)
            {
                Debug.LogError($"[CareerQuest] WebGL build failed: {report.summary.result} ({report.summary.totalErrors} errors)");
                if (Application.isBatchMode) EditorApplication.Exit(1);
                return;
            }

            Debug.Log($"[CareerQuest] WebGL build SUCCEEDED -> {outDir} (totalSize={report.summary.totalSize} bytes, time={report.summary.totalTime})");
        }

        private static void EnsureDirectories()
        {
            string[] dirs =
            {
                ScenesDir,
                PrefabsDir,
                ResourcesDir,
                ResourcesDir + "/Audio",
                Root + "/Animations",
                Root + "/Art/Tilesets/Tiles"
            };
            foreach (string d in dirs)
            {
                if (!Directory.Exists(d)) Directory.CreateDirectory(d);
            }
        }

        private static void EnsureTmpEssentialResources()
        {
            if (AssetDatabase.LoadAssetAtPath<Object>("Assets/TextMesh Pro/Resources/TMP Settings.asset") != null)
            {
                return;
            }

            string[] candidates =
            {
                "Packages/com.unity.ugui/Package Resources/TMP Essential Resources.unitypackage",
                "Packages/com.unity.textmeshpro/Package Resources/TMP Essential Resources.unitypackage"
            };

            foreach (string pkg in candidates)
            {
                string full = Path.GetFullPath(pkg);
                if (File.Exists(full))
                {
                    Debug.Log("[CareerQuest] Importing TMP Essential Resources from " + pkg);
                    AssetDatabase.ImportPackage(full, interactive: false);
                    AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
                    return;
                }
            }
            Debug.LogWarning("[CareerQuest] Could not locate TMP Essential Resources package automatically.");
        }

        private static void EnsureInputSystemEnabled()
        {
            Object[] assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset");
            if (assets == null || assets.Length == 0) return;
            var so = new SerializedObject(assets[0]);
            var prop = so.FindProperty("activeInputHandler");
            if (prop != null && prop.intValue != 2)
            {
                prop.intValue = 2; // Both Input System & Legacy
                so.ApplyModifiedPropertiesWithoutUndo();
                AssetDatabase.SaveAssets();
            }
        }

        private static void CopyAudioIntoResources()
        {
            string srcDir = Root + "/Audio";
            string dstDir = ResourcesDir + "/Audio";
            if (!Directory.Exists(srcDir)) return;
            foreach (string file in Directory.GetFiles(srcDir, "*.wav"))
            {
                string target = Path.Combine(dstDir, Path.GetFileName(file));
                if (!File.Exists(target))
                {
                    File.Copy(file, target, overwrite: true);
                }
            }
        }

        private static void ConfigureAllArtImporters()
        {
            string[] pngs = Directory.GetFiles(Root + "/Art", "*.png", SearchOption.AllDirectories);
            foreach (string rawPath in pngs)
            {
                string assetPath = rawPath.Replace("\\", "/");
                var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
                if (importer == null) continue;

                importer.textureType = TextureImporterType.Sprite;
                importer.spritePixelsPerUnit = 32f;
                importer.filterMode = FilterMode.Point;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.mipmapEnabled = false;
                importer.alphaIsTransparency = true;
                importer.npotScale = TextureImporterNPOTScale.None;

                string fileName = Path.GetFileNameWithoutExtension(assetPath);

                // Multi-frame sprite sheets
                if (fileName == "player_sheet")
                {
                    SliceGrid(importer, 32, 32, 4, 4, "player");
                }
                else if (fileName == "player_sideview_sheet")
                {
                    SliceGrid(importer, 32, 40, 4, 1, "sideview");
                }
                else if (fileName.StartsWith("npc_") && fileName.EndsWith("_sheet"))
                {
                    SliceGrid(importer, 32, 32, 2, 1, fileName);
                }
                else if (fileName == "lobby_tileset")
                {
                    SliceGrid(importer, 32, 32, 8, 2, "lobby_tile");
                }
                else if (fileName.StartsWith("ui_panel_") || fileName.StartsWith("ui_button_") || fileName == "ui_prompt_bubble")
                {
                    importer.spriteImportMode = SpriteImportMode.Single;
                    importer.spriteBorder = new Vector4(6, 6, 6, 6);
                }
                else
                {
                    importer.spriteImportMode = SpriteImportMode.Single;
                }

                var texSettings = new TextureImporterSettings();
                importer.ReadTextureSettings(texSettings);
                texSettings.spriteMeshType = SpriteMeshType.FullRect;
                importer.SetTextureSettings(texSettings);

                importer.SaveAndReimport();
            }
        }

        private static void SliceGrid(TextureImporter importer, int cellW, int cellH, int cols, int rows, string prefix)
        {
            importer.spriteImportMode = SpriteImportMode.Multiple;
            int texH = cellH * rows;
            var metas = new List<SpriteMetaData>();
            int idx = 0;
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    // Row 0 = top row of image in Unity sprite coords
                    int y = texH - (r + 1) * cellH;
                    metas.Add(new SpriteMetaData
                    {
                        name = $"{prefix}_{r}_{c}_{idx}",
                        rect = new Rect(c * cellW, y, cellW, cellH),
                        alignment = (int)SpriteAlignment.Center,
                        pivot = new Vector2(0.5f, 0.5f)
                    });
                    idx++;
                }
            }
#pragma warning disable CS0618
            importer.spritesheet = metas.ToArray();
#pragma warning restore CS0618
        }

        private static void ConfigureAudioImporters()
        {
            string[] wavs = Directory.GetFiles(ResourcesDir + "/Audio", "*.wav", SearchOption.AllDirectories);
            foreach (string rawPath in wavs)
            {
                string assetPath = rawPath.Replace("\\", "/");
                var importer = AssetImporter.GetAtPath(assetPath) as AudioImporter;
                if (importer == null) continue;
                importer.forceToMono = true;
                var settings = importer.defaultSampleSettings;
                settings.loadType = Path.GetFileName(assetPath).StartsWith("bgm_")
                    ? AudioClipLoadType.Streaming
                    : AudioClipLoadType.DecompressOnLoad;
                settings.compressionFormat = AudioCompressionFormat.Vorbis;
                settings.quality = 0.65f;
                importer.defaultSampleSettings = settings;
                importer.SaveAndReimport();
            }
        }

        private static CareerQuestAssetCatalog BuildAssetCatalog()
        {
            string path = ResourcesDir + "/CareerQuestAssetCatalog.asset";
            var catalog = AssetDatabase.LoadAssetAtPath<CareerQuestAssetCatalog>(path);
            if (catalog == null)
            {
                catalog = ScriptableObject.CreateInstance<CareerQuestAssetCatalog>();
                AssetDatabase.CreateAsset(catalog, path);
            }

            catalog.panelCream = LoadSprite("UI/ui_panel_cream.png");
            catalog.panelDark = LoadSprite("UI/ui_panel_dark.png");
            catalog.buttonTeal = LoadSprite("UI/ui_button_teal.png");
            catalog.buttonCream = LoadSprite("UI/ui_button_cream.png");
            catalog.buttonDark = LoadSprite("UI/ui_button_dark.png");
            catalog.promptBubble = LoadSprite("UI/ui_prompt_bubble.png");

            catalog.iconXpStar = LoadSprite("UI/icon_xp_star.png");
            catalog.iconJournal = LoadSprite("UI/icon_journal.png");
            catalog.iconSettings = LoadSprite("UI/icon_settings.png");
            catalog.badgeFirstInterview = LoadSprite("UI/badge_first_interview.png");
            catalog.badgeCareerExplorer = LoadSprite("UI/badge_career_explorer.png");
            catalog.badgeProblemSolver = LoadSprite("UI/badge_problem_solver.png");

            // V1.1 Role & Skill Icons + Office Doors + Large Interview Portraits
            catalog.iconRoleSoftware = LoadSprite("UI/icon_role_software.png");
            catalog.iconRoleCyber = LoadSprite("UI/icon_role_cyber.png");
            catalog.iconRoleData = LoadSprite("UI/icon_role_data.png");
            catalog.iconRoleCloud = LoadSprite("UI/icon_role_cloud.png");
            catalog.iconRoleProject = LoadSprite("UI/icon_role_project.png");
            catalog.iconSkillCommunication = LoadSprite("UI/icon_skill_communication.png");
            catalog.iconSkillTeamwork = LoadSprite("UI/icon_skill_teamwork.png");
            catalog.iconSkillLeadership = LoadSprite("UI/icon_skill_leadership.png");
            catalog.iconSkillProblemSolving = LoadSprite("UI/icon_skill_problem_solving.png");
            catalog.iconSkillTechnical = LoadSprite("UI/icon_skill_technical.png");
            catalog.iconSkillSupporting = LoadSprite("UI/icon_skill_supporting.png");

            catalog.officeDoorClosed = LoadSprite("Props/office_door_closed.png");
            catalog.officeDoorOpen = LoadSprite("Props/office_door_open.png");

            catalog.portraitPlayer = LoadSprite("Characters/portrait_player.png");
            catalog.portraitMarco = LoadSprite("NPCs/portrait_marco.png");
            catalog.portraitAna = LoadSprite("NPCs/portrait_ana.png");
            catalog.portraitPaolo = LoadSprite("NPCs/portrait_paolo.png");
            catalog.portraitBea = LoadSprite("NPCs/portrait_bea.png");
            catalog.portraitJoy = LoadSprite("NPCs/portrait_joy.png");
            catalog.portraitWelcome = LoadSprite("NPCs/portrait_welcome.png");

            catalog.interviewPlayerRight = LoadSprite("Characters/interview_player_right.png");
            catalog.interviewNpcMarco = LoadSprite("NPCs/interview_npc_marco.png");
            catalog.interviewNpcAna = LoadSprite("NPCs/interview_npc_ana.png");
            catalog.interviewNpcPaolo = LoadSprite("NPCs/interview_npc_paolo.png");
            catalog.interviewNpcBea = LoadSprite("NPCs/interview_npc_bea.png");
            catalog.interviewNpcJoy = LoadSprite("NPCs/interview_npc_joy.png");

            catalog.sideviewHqBackdrop = LoadSprite("Environment/sideview_hq_backdrop.png");
            catalog.doorOpenOverlay = LoadSprite("Environment/door_open_overlay.png");
            catalog.cloudSmall = LoadSprite("Environment/cloud_small.png");
            catalog.cloudLarge = LoadSprite("Environment/cloud_large.png");
            catalog.interviewRoomBg = LoadSprite("Environment/interview_room_bg.png");

            EditorUtility.SetDirty(catalog);
            return catalog;
        }

        private static void BuildConfigAsset()
        {
            string path = ResourcesDir + "/CareerQuestConfig.asset";
            if (AssetDatabase.LoadAssetAtPath<CareerQuestConfig>(path) == null)
            {
                var cfg = ScriptableObject.CreateInstance<CareerQuestConfig>();
                AssetDatabase.CreateAsset(cfg, path);
            }
        }

        private static void BuildMainMenuScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateOrthoCamera(new Color(0.078f, 0.141f, 0.188f, 1f), 4.21875f, pixelPerfect: false);
            var ctrlGo = new GameObject("MainMenuController");
            ctrlGo.AddComponent<MainMenuController>();
            EditorSceneManager.SaveScene(scene, $"{ScenesDir}/{SceneNames.MainMenu}.unity");
        }

        private static void BuildOfficeEntranceScene(CareerQuestAssetCatalog catalog)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            // V1.1 Framed side-view so CareerQuest HQ roof sign, glass doors, sidewalk, and student all fit cleanly below HUD
            var cam = CreateOrthoCamera(new Color(0.80f, 0.90f, 0.87f, 1f), 4.25f, pixelPerfect: false);
            cam.transform.position = new Vector3(0f, 0.25f, -10f);

            // Side-view CareerQuest HQ Backdrop
            var bgGo = new GameObject("CareerQuest_HQ_Backdrop");
            var bgSr = bgGo.AddComponent<SpriteRenderer>();
            bgSr.sprite = catalog.sideviewHqBackdrop;
            bgSr.sortingOrder = 0;

            // Drifting ambient clouds
            CreateCloud("Cloud_Left", catalog.cloudLarge, new Vector3(-5.2f, 3.1f, 0f), 0.15f);
            CreateCloud("Cloud_Right", catalog.cloudSmall, new Vector3(4.2f, 2.7f, 0f), 0.22f);

            // Crisp readable world signage on the building facade (matching Gameplay Plan p.1-2)
            CreateWorldText("Sign_HQ", "CAREERQUEST HQ", new Vector3(0f, 2.86f, 0f), 3.4f, PixelUITheme.CreamHi, 5);
            CreateWorldText("Sign_EnterAwning", "ENTER OFFICE", new Vector3(0f, 0.02f, 0f), 2.2f, PixelUITheme.CreamHi, 5);

            // Door Open overlay & Trigger
            var doorGo = new GameObject("OfficeEntranceDoor");
            doorGo.transform.position = new Vector3(0f, -1.30f, 0f);
            var doorOpenGo = new GameObject("DoorOpenVisual");
            doorOpenGo.transform.SetParent(doorGo.transform, false);
            doorOpenGo.transform.localPosition = new Vector3(0f, 0.02f, 0f);
            var doorSr = doorOpenGo.AddComponent<SpriteRenderer>();
            doorSr.sprite = catalog.doorOpenOverlay;
            doorSr.sortingOrder = 4;
            doorOpenGo.SetActive(false);

            var doorTrigger = doorGo.AddComponent<OfficeDoorTrigger>();
            doorTrigger.doorOpenVisual = doorOpenGo;

            // Playable side-view student character
            Sprite[] svFrames = LoadAllSprites("Characters/player_sideview_sheet.png");
            var playerGo = new GameObject("Player_SideView");
            playerGo.transform.position = new Vector3(-5.0f, -2.35f, 0f);
            var psr = playerGo.AddComponent<SpriteRenderer>();
            if (svFrames.Length > 0) psr.sprite = svFrames[0];
            psr.sortingOrder = 10;

            var inputRouter = playerGo.AddComponent<PlayerInputRouter>();
            var svCtrl = playerGo.AddComponent<SideViewPlayerController>();
            svCtrl.inputRouter = inputRouter;
            svCtrl.walkFrames = svFrames;
            svCtrl.minX = -6.5f;
            svCtrl.maxX = 6.5f;

            var interactCtrl = playerGo.AddComponent<InteractionController>();
            interactCtrl.inputRouter = inputRouter;
            interactCtrl.interactionRadius = 2.0f;

            // Playful "LET'S GO!" pixel speech bubble above student (matching mockup p.1-2)
            var bubbleGo = new GameObject("LetsGoBubble");
            bubbleGo.transform.SetParent(playerGo.transform, false);
            bubbleGo.transform.localPosition = new Vector3(0.2f, 1.05f, 0f);
            var bSr = bubbleGo.AddComponent<SpriteRenderer>();
            bSr.sprite = catalog.promptBubble;
            bSr.drawMode = SpriteDrawMode.Sliced;
            bSr.size = new Vector2(2.3f, 0.72f);
            bSr.sortingOrder = 12;
            CreateWorldText("LetsGoText", "LET'S GO!", new Vector3(0f, 0f, 0f), 1.9f, PixelUITheme.Navy, 13, bubbleGo.transform);

            PrefabUtility.SaveAsPrefabAsset(playerGo, PrefabsDir + "/PlayerSideView.prefab");

            var sceneCtrlGo = new GameObject("OfficeEntranceController");
            var sceneCtrl = sceneCtrlGo.AddComponent<OfficeEntranceController>();
            sceneCtrl.inputRouter = inputRouter;
            sceneCtrl.playerController = svCtrl;
            sceneCtrl.interactionController = interactCtrl;
            sceneCtrl.doorTrigger = doorTrigger;
            sceneCtrl.letsGoBubble = bubbleGo;

            EditorSceneManager.SaveScene(scene, $"{ScenesDir}/{SceneNames.OfficeEntrance}.unity");
        }

        private static void BuildCareerLobbyScene(CareerQuestAssetCatalog catalog)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            // 16x10 tile top-down lobby -> orthoSize = 4.55 fills 16:9 cleanly + ResponsiveLobbyCamera handles mobile portrait!
            var lobbyCam = CreateOrthoCamera(PixelUITheme.Navy, 4.55f, pixelPerfect: false);
            lobbyCam.transform.position = new Vector3(0f, -0.25f, -10f);
            lobbyCam.gameObject.AddComponent<ResponsiveLobbyCamera>();

            // 1. Tilemap Floor & Walls (16 cols x 9 rows centered around (0,0): x=-8..7, y=-5..3)
            Sprite[] tiles = LoadAllSprites("Tilesets/lobby_tileset.png");
            var gridGo = new GameObject("LobbyGrid");
            gridGo.AddComponent<Grid>();

            var floorGo = new GameObject("FloorTilemap");
            floorGo.transform.SetParent(gridGo.transform, false);
            var floorTm = floorGo.AddComponent<Tilemap>();
            var floorRend = floorGo.AddComponent<TilemapRenderer>();
            floorRend.sortingOrder = 0;

            var tileAssets = new Tile[tiles.Length];
            for (int i = 0; i < tiles.Length; i++)
            {
                string tilePath = $"{Root}/Art/Tilesets/Tiles/LobbyTile_{i:00}.asset";
                var t = AssetDatabase.LoadAssetAtPath<Tile>(tilePath);
                if (t == null)
                {
                    t = ScriptableObject.CreateInstance<Tile>();
                    t.sprite = tiles[i];
                    AssetDatabase.CreateAsset(t, tilePath);
                }
                else
                {
                    t.sprite = tiles[i];
                    EditorUtility.SetDirty(t);
                }
                tileAssets[i] = t;
            }

            // Fill warm cream checkerboard lobby floor (x = -7..6, y = -4..2; top wall y = 3)
            for (int y = -4; y <= 3; y++)
            {
                for (int x = -7; x <= 6; x++)
                {
                    int tileIdx = (x + y) % 2 == 0 ? 0 : 1;
                    if (y == 3) tileIdx = 4; // Top office wainscoting wall
                    if (tileIdx < tileAssets.Length)
                    {
                        floorTm.SetTile(new Vector3Int(x, y, 0), tileAssets[tileIdx]);
                    }
                }
            }
            // Crisp dark-navy room border frame around the warm cream floor (matching mockup)
            CreateSolidSpriteObject("Border_Left",   new Vector3(-7.22f, -0.25f, 0f), new Vector2(0.45f, 8.5f),  PixelUITheme.Navy, 6);
            CreateSolidSpriteObject("Border_Right",  new Vector3(7.22f,  -0.25f, 0f), new Vector2(0.45f, 8.5f),  PixelUITheme.Navy, 6);
            CreateSolidSpriteObject("Border_Top",    new Vector3(0f,     4.12f, 0f),  new Vector2(14.9f, 0.35f), PixelUITheme.Navy, 6);
            CreateSolidSpriteObject("Border_Bottom", new Vector3(0f,    -4.18f, 0f),  new Vector2(14.9f, 0.45f), PixelUITheme.Navy, 6);

            // Subtle booth tinted floors matching each booth's identity
            PaintBoothFloor(floorTm, tileAssets, -7, 1, -3, 2, 8);   // Software (top-left)
            PaintBoothFloor(floorTm, tileAssets, 2, 1, 6, 2, 9);     // Cybersecurity (top-right)
            PaintBoothFloor(floorTm, tileAssets, -7, -3, -3, -2, 10);// Data Analytics (bottom-left)
            PaintBoothFloor(floorTm, tileAssets, -2, -3, 1, -2, 11); // Cloud Support (bottom-center)
            PaintBoothFloor(floorTm, tileAssets, 2, -3, 6, -2, 12);  // Project Mgmt (bottom-right)

            // Outer room solid boundary colliders (player can NEVER clip outside the lobby!)
            var wallsRoot = new GameObject("LobbyBoundaryColliders");
            CreateBoxWall(wallsRoot.transform, "Wall_Top",    new Vector2(0f, 3.65f),  new Vector2(16f, 0.9f));
            CreateBoxWall(wallsRoot.transform, "Wall_Bottom", new Vector2(0f, -4.55f), new Vector2(16f, 0.9f));
            CreateBoxWall(wallsRoot.transform, "Wall_Left",   new Vector2(-7.55f, 0f), new Vector2(0.9f, 10f));
            CreateBoxWall(wallsRoot.transform, "Wall_Right",  new Vector2(7.55f, 0f),  new Vector2(0.9f, 10f));

            // Top Banner: CAREER FAIR LOBBY (matching Gameplay Plan p.1-2)
            var bannerGo = CreateSolidSpriteObject("LobbyHeaderBanner", new Vector3(0f, 3.55f, 0f), new Vector2(5.2f, 0.62f), PixelUITheme.Navy, 8);
            CreateWorldText("LobbyHeaderText", "CAREER FAIR LOBBY", new Vector3(0f, 0f, 0f), 2.4f, PixelUITheme.CreamHi, 9, bannerGo.transform);

            // Entrance floor mat + "ENTRANCE" sign cleanly at bottom center
            CreateProp("EntranceMat", "Props/prop_floor_mat.png", new Vector3(0f, -3.55f, 0f), 2, hasCollider: false);
            var hereBar = CreateSolidSpriteObject("YouAreHereBar", new Vector3(0f, -4.18f, 0f), new Vector2(3.6f, 0.44f), PixelUITheme.Navy, 8);
            CreateWorldText("YouAreHereTxt", "YOU ARE HERE", new Vector3(0f, 0f, 0f), 1.8f, PixelUITheme.Mint, 9, hereBar.transform);

            // 2. Central WELCOME DESK (exact center of lobby, approachable from all sides!)
            var welcomeRoot = new GameObject("WelcomeDesk");
            welcomeRoot.transform.position = new Vector3(0f, 0.25f, 0f);
            var wdSr = welcomeRoot.AddComponent<SpriteRenderer>();
            wdSr.sprite = LoadSprite("Props/welcome_desk.png");
            wdSr.sortingOrder = 5;
            var wdCol = welcomeRoot.AddComponent<BoxCollider2D>();
            wdCol.size = new Vector2(2.7f, 1.05f);
            wdCol.offset = new Vector2(0f, -0.05f);
            CreateWorldText("WelcomeLabel", "WELCOME", new Vector3(0f, -0.15f, 0f), 1.8f, PixelUITheme.CreamHi, 7, welcomeRoot.transform);

            // Friendly receptionist NPC behind Welcome Desk
            CreateNpcSprite("Npc_Welcome", "NPCs/npc_welcome_sheet.png", new Vector3(0f, 0.80f, 0f), 4, welcomeRoot.transform);

            var wdHighlight = CreateSolidSpriteObject("Highlight", new Vector3(0f, 0f, 0f), new Vector2(3.15f, 1.55f), new Color(0.659f, 0.839f, 0.784f, 0.35f), 3, welcomeRoot.transform);
            wdHighlight.GetComponent<SpriteRenderer>().enabled = false;

            var wdAnchor = new GameObject("Anchor");
            wdAnchor.transform.SetParent(welcomeRoot.transform, false);
            wdAnchor.transform.localPosition = new Vector3(0f, -0.85f, 0f);

            var welcomeInteract = welcomeRoot.AddComponent<WelcomeDeskInteractable>();
            welcomeInteract.interactionAnchor = wdAnchor.transform;
            welcomeInteract.highlightBorder = wdHighlight.GetComponent<SpriteRenderer>();
            PrefabUtility.SaveAsPrefabAsset(welcomeRoot, PrefabsDir + "/WelcomeDesk.prefab");

            // 3. FIVE CAREER OFFICES with interactive doors, role icons, and role wall equipment (V1.1 Section 7)
            var booths = new List<CareerBooth>
            {
                // Top-Left: Software Developer
                BuildCareerBooth(
                    catalog,
                    "software_developer", "Software Developer", "SOFTWARE", "#577F9C",
                    new Vector3(-4.7f, 2.0f, 0f), new Vector2(4.4f, 2.05f),
                    "Props/booth_desk_software.png", "Props/wall_bug_board.png", "NPCs/npc_marco_sheet.png",
                    anchorOffset: new Vector3(0f, -1.32f, 0f), doorOnBottom: true
                ),
                // Top-Right: Cybersecurity Analyst
                BuildCareerBooth(
                    catalog,
                    "cybersecurity_analyst", "Cybersecurity Analyst", "CYBERSECURITY", "#648F80",
                    new Vector3(4.5f, 2.0f, 0f), new Vector2(4.4f, 2.05f),
                    "Props/booth_desk_cyber.png", "Props/wall_alert_panel.png", "NPCs/npc_ana_sheet.png",
                    anchorOffset: new Vector3(0f, -1.32f, 0f), doorOnBottom: true
                ),
                // Bottom-Left: Data Analyst
                BuildCareerBooth(
                    catalog,
                    "data_analyst", "Data Analyst", "DATA ANALYTICS", "#B88B61",
                    new Vector3(-4.9f, -1.9f, 0f), new Vector2(4.0f, 2.0f),
                    "Props/booth_desk_data.png", "Props/wall_chart_screen.png", "NPCs/npc_paolo_sheet.png",
                    anchorOffset: new Vector3(0f, 1.32f, 0f), doorOnBottom: false
                ),
                // Bottom-Center: Cloud Support Associate
                BuildCareerBooth(
                    catalog,
                    "cloud_support_associate", "Cloud Support Associate", "CLOUD", "#6F7AA8",
                    new Vector3(-0.15f, -1.9f, 0f), new Vector2(3.6f, 2.0f),
                    "Props/booth_desk_cloud.png", "Props/wall_server_rack.png", "NPCs/npc_bea_sheet.png",
                    anchorOffset: new Vector3(0f, 1.32f, 0f), doorOnBottom: false
                ),
                // Bottom-Right: IT Project Coordinator
                BuildCareerBooth(
                    catalog,
                    "it_project_coordinator", "IT Project Coordinator", "PROJECT MGMT", "#91758D",
                    new Vector3(4.65f, -1.9f, 0f), new Vector2(4.1f, 2.0f),
                    "Props/booth_desk_project.png", "Props/wall_kanban_board.png", "NPCs/npc_joy_sheet.png",
                    anchorOffset: new Vector3(0f, 1.32f, 0f), doorOnBottom: false
                )
            };

            // 4. Cozy Environmental Office Props (carefully placed so wide walkways stay 100% open)
            var propsRoot = new GameObject("LobbyDecorations");
            CreateProp("Plant_TopCenterLeft",  "Props/prop_plant_tall.png",     new Vector3(-1.95f, 2.65f, 0f), 5, true, propsRoot.transform);
            CreateProp("Plant_TopCenterRight", "Props/prop_plant_tall.png",     new Vector3(1.85f, 2.65f, 0f),  5, true, propsRoot.transform);
            CreateProp("Bookshelf_TopCenter",  "Props/prop_bookshelf.png",      new Vector3(0f, 2.72f, 0f),     5, true, propsRoot.transform);
            CreateProp("WaterCooler_LeftWall", "Props/prop_water_cooler.png",   new Vector3(-6.75f, 0.2f, 0f),  5, true, propsRoot.transform);
            CreateProp("Cabinet_RightWall",    "Props/prop_filing_cabinet.png", new Vector3(6.75f, 0.25f, 0f),  5, true, propsRoot.transform);
            CreateProp("Plant_BottomLeft",     "Props/prop_plant_tall.png",     new Vector3(-6.75f, -3.55f, 0f),5, true, propsRoot.transform);
            CreateProp("Plant_BottomRight",    "Props/prop_plant_tall.png",     new Vector3(6.75f, -3.55f, 0f), 5, true, propsRoot.transform);

            // 5. Player Entrance Spawn & Top-Down Animated Player
            var spawnGo = new GameObject("PlayerSpawn_Entrance");
            spawnGo.transform.position = new Vector3(0f, -3.25f, 0f);

            Sprite[] playerFrames = LoadAllSprites("Characters/player_sheet.png");
            var playerGo = new GameObject("Player_TopDown");
            playerGo.transform.position = spawnGo.transform.position;
            var psr = playerGo.AddComponent<SpriteRenderer>();
            if (playerFrames.Length > 0) psr.sprite = playerFrames[0];
            psr.sortingOrder = 10;

            var rb = playerGo.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            var pCol = playerGo.AddComponent<BoxCollider2D>();
            pCol.size = new Vector2(0.55f, 0.45f);
            pCol.offset = new Vector2(0f, -0.22f);

            var inputRouter = playerGo.AddComponent<PlayerInputRouter>();
            var tdCtrl = playerGo.AddComponent<TopDownPlayerController>();
            tdCtrl.inputRouter = inputRouter;
            if (playerFrames.Length >= 16)
            {
                tdCtrl.downFrames  = SliceRange(playerFrames, 0, 4);
                tdCtrl.upFrames    = SliceRange(playerFrames, 4, 4);
                tdCtrl.leftFrames  = SliceRange(playerFrames, 8, 4);
                tdCtrl.rightFrames = SliceRange(playerFrames, 12, 4);
            }

            var interactCtrl = playerGo.AddComponent<InteractionController>();
            interactCtrl.inputRouter = inputRouter;
            interactCtrl.interactionRadius = 1.95f;

            PrefabUtility.SaveAsPrefabAsset(playerGo, PrefabsDir + "/PlayerTopDown.prefab");

            // 6. Lobby Scene Controller
            var lobbyCtrlGo = new GameObject("LobbySceneController");
            var lobbyCtrl = lobbyCtrlGo.AddComponent<LobbySceneController>();
            lobbyCtrl.inputRouter = inputRouter;
            lobbyCtrl.playerController = tdCtrl;
            lobbyCtrl.interactionController = interactCtrl;
            lobbyCtrl.welcomeDesk = welcomeInteract;
            lobbyCtrl.careerBooths = booths.ToArray();
            lobbyCtrl.defaultSpawnPoint = spawnGo.transform;

            EditorSceneManager.SaveScene(scene, $"{ScenesDir}/{SceneNames.CareerLobby}.unity");
        }

        private static CareerBooth BuildCareerBooth(
            CareerQuestAssetCatalog catalog,
            string careerId,
            string displayName,
            string signLabel,
            string accentHex,
            Vector3 center,
            Vector2 size,
            string deskSpritePath,
            string wallPropPath,
            string npcSheetPath,
            Vector3 anchorOffset,
            bool doorOnBottom)
        {
            var root = new GameObject("Booth_" + careerId);
            root.transform.position = center;

            // Crisp dark-navy mini-office walls
            CreateSolidSpriteObject("FrameOuter", Vector3.zero, new Vector2(size.x + 0.16f, size.y + 0.16f), PixelUITheme.Navy, 1, root.transform);
            Color softFill = Color.Lerp(PixelUITheme.CreamHi, PixelUITheme.Hex(accentHex), 0.11f);
            CreateSolidSpriteObject("FrameInner", Vector3.zero, size, softFill, 2, root.transform);

            // Colored office header fascia + role icon + readable sign
            float headerH = 0.52f;
            Vector3 headerPos = new Vector3(0f, size.y * 0.5f - headerH * 0.5f, 0f);
            CreateSolidSpriteObject("SignBar", headerPos, new Vector2(size.x, headerH), PixelUITheme.Hex(accentHex), 3, root.transform);

            Sprite roleIcon = catalog.GetRoleIcon(careerId);
            if (roleIcon != null)
            {
                var iconGo = new GameObject("RoleIcon");
                iconGo.transform.SetParent(root.transform, false);
                iconGo.transform.localPosition = new Vector3(-size.x * 0.5f + 0.34f, headerPos.y, 0f);
                iconGo.transform.localScale = new Vector3(0.55f, 0.55f, 1f);
                var isr = iconGo.AddComponent<SpriteRenderer>();
                isr.sprite = roleIcon;
                isr.sortingOrder = 7;
            }
            CreateWorldText("SignLabel", signLabel, new Vector3(doorOnBottom ? 0.14f : -0.18f, headerPos.y, 0f), 1.85f, PixelUITheme.CreamHi, 7, root.transform);

            // Proximity highlight glow around mini-office
            var hiGo = CreateSolidSpriteObject("HighlightBorder", Vector3.zero, new Vector2(size.x + 0.30f, size.y + 0.30f), new Color(0.031f, 0.498f, 0.471f, 0.55f), 0, root.transform);
            hiGo.GetComponent<SpriteRenderer>().enabled = false;

            // Decorative role-specific wall board inside office (Section 7)
            if (!string.IsNullOrEmpty(wallPropPath))
            {
                var wallGo = new GameObject("RoleWallDisplay");
                wallGo.transform.SetParent(root.transform, false);
                wallGo.transform.localPosition = new Vector3(-size.x * 0.22f, 0.24f, 0f);
                wallGo.transform.localScale = new Vector3(0.75f, 0.75f, 1f);
                var wsr = wallGo.AddComponent<SpriteRenderer>();
                wsr.sprite = LoadSprite(wallPropPath);
                wsr.sortingOrder = 4;
            }

            // Role-specific workstation desk
            var deskGo = new GameObject("BoothDesk");
            deskGo.transform.SetParent(root.transform, false);
            deskGo.transform.localPosition = new Vector3(-size.x * 0.21f, -0.34f, 0f);
            var deskSr = deskGo.AddComponent<SpriteRenderer>();
            deskSr.sprite = LoadSprite(deskSpritePath);
            deskSr.sortingOrder = 5;

            // Visible employer NPC inside office
            CreateNpcSprite("EmployerNPC", npcSheetPath, new Vector3(size.x * 0.27f, -0.22f, 0f), 6, root.transform);

            // Interactive Office Entrance Door along walkway wall (Section 7 — never overlaps sign text)
            var doorGo = new GameObject("OfficeDoor");
            doorGo.transform.SetParent(root.transform, false);
            float doorX = doorOnBottom ? 0.18f : (size.x * 0.5f - 0.62f);
            float doorY = doorOnBottom ? (-size.y * 0.5f + 0.04f) : (size.y * 0.5f - 0.04f);
            doorGo.transform.localPosition = new Vector3(doorX, doorY, 0f);
            doorGo.transform.localScale = new Vector3(0.74f, 0.68f, 1f);
            var doorSr = doorGo.AddComponent<SpriteRenderer>();
            doorSr.sprite = catalog.officeDoorClosed;
            doorSr.sortingOrder = 8;

            // Visited indicator badge (bottom-right corner so it never collides with top-wall door)
            var visitedGo = CreateSolidSpriteObject("VisitedTag", new Vector3(size.x * 0.5f - 0.30f, doorOnBottom ? headerPos.y : (-size.y * 0.5f + 0.24f), 0f), new Vector2(0.42f, 0.34f), PixelUITheme.Gold, 7, root.transform);
            CreateWorldText("Ok", "OK", Vector3.zero, 1.3f, PixelUITheme.Navy, 8, visitedGo.transform);
            visitedGo.SetActive(false);

            // Clean non-trapping room collider
            var col = root.AddComponent<BoxCollider2D>();
            col.size = new Vector2(size.x - 0.12f, size.y - 0.16f);

            var anchor = new GameObject("InteractionAnchor");
            anchor.transform.SetParent(root.transform, false);
            anchor.transform.localPosition = anchorOffset;

            var booth = root.AddComponent<CareerBooth>();
            booth.careerId = careerId;
            booth.displayName = displayName;
            booth.interactionAnchor = anchor.transform;
            booth.highlightBorder = hiGo.GetComponent<SpriteRenderer>();
            booth.doorRenderer = doorSr;
            booth.doorClosedSprite = catalog.officeDoorClosed;
            booth.doorOpenSprite = catalog.officeDoorOpen;
            booth.visitedCheckIndicator = visitedGo;

            return booth;
        }

        private static void BuildSimpleUiScene(string sceneName, System.Type controllerType)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateOrthoCamera(PixelUITheme.Navy, 5.0f, pixelPerfect: false);
            var go = new GameObject(controllerType.Name);
            go.AddComponent(controllerType);
            EditorSceneManager.SaveScene(scene, $"{ScenesDir}/{sceneName}.unity");
        }

        private static void ConfigureBuildSettings()
        {
            string[] ordered =
            {
                SceneNames.MainMenu,
                SceneNames.OfficeEntrance,
                SceneNames.CareerLobby,
                SceneNames.InterviewRoom,
                SceneNames.ResultsView,
                SceneNames.TrialMission,
                SceneNames.CareerRoadmap
            };

            var list = new List<EditorBuildSettingsScene>();
            foreach (string s in ordered)
            {
                list.Add(new EditorBuildSettingsScene($"{ScenesDir}/{s}.unity", true));
            }
            EditorBuildSettings.scenes = list.ToArray();
        }

        private static void ConfigurePlayerSettings()
        {
            PlayerSettings.companyName = "Group 2 - ITS120P/CM8";
            PlayerSettings.productName = "CareerQuest";
            PlayerSettings.bundleVersion = "1.0.0";
            PlayerSettings.defaultScreenWidth = 1280;
            PlayerSettings.defaultScreenHeight = 720;
            PlayerSettings.runInBackground = true;
            PlayerSettings.WebGL.template = "PROJECT:CareerQuest";
        }

        // ---------- Helpers ----------

        private static Camera CreateOrthoCamera(Color bg, float orthoSize, bool pixelPerfect, int refX = 480, int refY = 270)
        {
            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            camGo.transform.position = new Vector3(0f, 0f, -10f);
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = orthoSize;
            cam.backgroundColor = bg;
            cam.clearFlags = CameraClearFlags.SolidColor;
            camGo.AddComponent<AudioListener>();

            if (pixelPerfect)
            {
                var ppc = camGo.AddComponent<PixelPerfectCamera>();
                ppc.assetsPPU = 32;
                ppc.refResolutionX = refX;
                ppc.refResolutionY = refY;
                ppc.upscaleRT = false;
                ppc.pixelSnapping = true;
                ppc.cropFrameX = false;
                ppc.cropFrameY = false;
            }
            return cam;
        }

        private static void CreateCloud(string name, Sprite sprite, Vector3 pos, float speed)
        {
            var go = new GameObject(name);
            go.transform.position = pos;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = 1;
            var drifter = go.AddComponent<CloudDrifter>();
            drifter.speed = speed;
        }

        private static void CreateNpcSprite(string name, string sheetRelPath, Vector3 localPos, int order, Transform parent)
        {
            Sprite[] frames = LoadAllSprites(sheetRelPath);
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            var sr = go.AddComponent<SpriteRenderer>();
            if (frames.Length > 0) sr.sprite = frames[0];
            sr.sortingOrder = order;
            if (frames.Length >= 2)
            {
                var anim = go.AddComponent<NpcIdleAnimator>();
                anim.frameA = frames[0];
                anim.frameB = frames[1];
            }
        }

        private static GameObject CreateProp(string name, string artRelPath, Vector3 pos, int order, bool hasCollider = true, Transform parent = null)
        {
            var go = new GameObject(name);
            if (parent != null) go.transform.SetParent(parent, false);
            go.transform.position = pos;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = LoadSprite(artRelPath);
            sr.sortingOrder = order;
            if (hasCollider && sr.sprite != null)
            {
                var col = go.AddComponent<BoxCollider2D>();
                col.size = new Vector2(sr.sprite.bounds.size.x * 0.8f, sr.sprite.bounds.size.y * 0.55f);
                col.offset = new Vector2(0f, -sr.sprite.bounds.size.y * 0.15f);
            }
            return go;
        }

        private static void CreateBoxWall(Transform parent, string name, Vector2 pos, Vector2 size)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            var col = go.AddComponent<BoxCollider2D>();
            col.size = size;
        }

        private static GameObject CreateSolidSpriteObject(string name, Vector3 pos, Vector2 size, Color color, int order, Transform parent = null)
        {
            var go = new GameObject(name);
            if (parent != null) go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = GetWhitePixelSprite();
            sr.color = color;
            sr.drawMode = SpriteDrawMode.Sliced;
            sr.size = size;
            sr.sortingOrder = order;
            return go;
        }

        private static void CreateWorldText(string name, string text, Vector3 pos, float fontSize, Color color, int order, Transform parent = null)
        {
            var go = new GameObject(name);
            if (parent != null) go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            var tmp = go.AddComponent<TextMeshPro>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.fontStyle = FontStyles.Bold;
            tmp.color = color;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.sortingOrder = order;
        }

        private static void PaintBoothFloor(Tilemap tm, Tile[] tiles, int x0, int y0, int x1, int y1, int tileIdx)
        {
            if (tileIdx >= tiles.Length) return;
            for (int y = y0; y <= y1; y++)
            {
                for (int x = x0; x <= x1; x++)
                {
                    tm.SetTile(new Vector3Int(x, y, 0), tiles[tileIdx]);
                }
            }
        }

        private static Sprite LoadSprite(string artRelPath) =>
            AssetDatabase.LoadAssetAtPath<Sprite>($"{Root}/Art/{artRelPath}");

        private static Sprite[] LoadAllSprites(string artRelPath)
        {
            Object[] all = AssetDatabase.LoadAllAssetsAtPath($"{Root}/Art/{artRelPath}");
            var list = new List<Sprite>();
            foreach (Object o in all)
            {
                if (o is Sprite s) list.Add(s);
            }
            list.Sort((a, b) => string.CompareOrdinal(a.name, b.name));
            return list.ToArray();
        }

        private static Sprite[] SliceRange(Sprite[] src, int start, int count)
        {
            var arr = new Sprite[count];
            for (int i = 0; i < count && start + i < src.Length; i++) arr[i] = src[start + i];
            return arr;
        }

        private static Sprite _whiteSprite;
        private static Sprite GetWhitePixelSprite()
        {
            if (_whiteSprite != null) return _whiteSprite;
            string path = Root + "/Art/UI/white_pixel.png";
            if (!File.Exists(path))
            {
                var tex = new Texture2D(4, 4, TextureFormat.RGBA32, false);
                var cols = new Color[16];
                for (int i = 0; i < 16; i++) cols[i] = Color.white;
                tex.SetPixels(cols);
                tex.Apply();
                File.WriteAllBytes(path, tex.EncodeToPNG());
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
                var imp = AssetImporter.GetAtPath(path) as TextureImporter;
                if (imp != null)
                {
                    imp.textureType = TextureImporterType.Sprite;
                    imp.spriteImportMode = SpriteImportMode.Single;
                    imp.spritePixelsPerUnit = 4f;
                    imp.filterMode = FilterMode.Point;
                    imp.textureCompression = TextureImporterCompression.Uncompressed;
                    var ts = new TextureImporterSettings();
                    imp.ReadTextureSettings(ts);
                    ts.spriteMeshType = SpriteMeshType.FullRect;
                    imp.SetTextureSettings(ts);
                    imp.SaveAndReimport();
                }
            }
            _whiteSprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            return _whiteSprite;
        }
    }
}
