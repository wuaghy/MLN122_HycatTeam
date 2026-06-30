using System.Collections.Generic;
using System.IO;
using TheLastShop.Data;
using TheLastShop.Managers;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace TheLastShop.EditorTools
{
    public static class GameSceneBuilder
    {
        private const string ScenePath = "Assets/TheLastShop/Scenes/GameScene.unity";
        private const string RoundImageFolder = "Assets/Sprites/RoundImage";

        private static readonly Vector2 ReferenceResolution = new Vector2(1920f, 1080f);
        private static TMP_FontAsset regularFont;
        private static TMP_FontAsset boldFont;

        [MenuItem("Tools/The Last Shop/Build Game Scene")]
        public static void BuildGameScene()
        {
            EnsureProjectFolders();
            EnsureRoundSpritesAreUiSprites();
            BeVietnamProFontAssetBuilder.EnsureFontAssetsExist();

            regularFont = BeVietnamProFontAssetBuilder.GetRegularFontAsset();
            boldFont = BeVietnamProFontAssetBuilder.GetBoldFontAsset();

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                Debug.Log("[GameSceneBuilder] Build cancelled because scene saving was declined.");
                return;
            }

            Scene scene = OpenOrCreateScene();
            EditorSceneManager.SetActiveScene(scene);
            RebuildScene(scene);
            AddProjectScenesToBuildSettings();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"[GameSceneBuilder] GameScene built and saved at '{ScenePath}'.");
        }

        private static void EnsureProjectFolders()
        {
            EnsureFolder("Assets", "TheLastShop");
            EnsureFolder("Assets/TheLastShop", "Scenes");
            EnsureFolder("Assets/TheLastShop", "Scripts");
            EnsureFolder("Assets/TheLastShop/Scripts", "Data");
            EnsureFolder("Assets/TheLastShop/Scripts", "Managers");
            EnsureFolder("Assets/TheLastShop", "Editor");
        }

        private static void EnsureFolder(string parent, string childName)
        {
            string path = $"{parent}/{childName}";
            if (!AssetDatabase.IsValidFolder(path))
            {
                AssetDatabase.CreateFolder(parent, childName);
            }
        }

        private static void EnsureRoundSpritesAreUiSprites()
        {
            string[] spritePaths =
            {
                "choiceButtonBlank.png",
                "competitionIcon.png",
                "customersIcon.png",
                "eventPanelFrame.png",
                "hudBarBackground.png",
                "hudStatSlot.png",
                "independenceIcon.png",
                "moneyIcon.png",
                "monopolyPowerIcon.png",
                "pauseButton.png",
                "pauseButtoninPopUp.png",
                "pausePannelFrame.png",
                "popupFrame.png",
                "resolvedChoiceFrame.png",
                "round1_market.png",
                "round2_megamart_appears.png",
                "round3_supplier_locked.png",
                "round4_shops_closing.png",
                "round5_price_increase.png",
                "round6_state_intervention.png",
                "round7_final_market.png"
            };

            foreach (string spritePath in spritePaths)
            {
                EnsureSpriteImportSettings($"{RoundImageFolder}/{spritePath}");
            }
        }

        private static void EnsureSpriteImportSettings(string assetPath)
        {
            TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null)
            {
                Debug.LogWarning($"[GameSceneBuilder] Sprite asset not found at '{assetPath}'.");
                return;
            }

            bool changed = false;
            if (importer.textureType != TextureImporterType.Sprite)
            {
                importer.textureType = TextureImporterType.Sprite;
                changed = true;
            }

            if (importer.spriteImportMode != SpriteImportMode.Single)
            {
                importer.spriteImportMode = SpriteImportMode.Single;
                changed = true;
            }

            if (changed)
            {
                importer.SaveAndReimport();
            }
        }

        private static Scene OpenOrCreateScene()
        {
            if (File.Exists(ScenePath))
            {
                return EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            }

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            EditorSceneManager.SaveScene(scene, ScenePath);
            return scene;
        }

        private static void RebuildScene(Scene scene)
        {
            DestroyObject("Main Camera");
            DestroyObject("GameCanvas");
            DestroyObject("GameManagers");
            DestroyObject("EventSystem");

            CreateMainCamera(scene);
            Canvas canvas = CreateCanvas(scene);

            Sprite[] roundBackgrounds = LoadRoundBackgrounds();
            Image backgroundImage = CreateBackground(canvas.transform, roundBackgrounds[0]);

            UiBuildResult ui = CreateGameUi(canvas.transform);
            GameObject managersObject = new GameObject("GameManagers");
            EditorSceneManager.MoveGameObjectToScene(managersObject, scene);

            UIManager uiManager = managersObject.AddComponent<UIManager>();
            MapManager mapManager = managersObject.AddComponent<MapManager>();
            GameManager gameManager = managersObject.AddComponent<GameManager>();

            uiManager.SetReferences(
                ui.MoneyText,
                ui.CustomersText,
                ui.IndependenceText,
                ui.CompetitionText,
                ui.MonopolyPowerText,
                ui.PauseButton,
                ui.SelectingGroup,
                ui.ResolvedGroup,
                ui.ResolvedChoiceFrame,
                ui.RoundTitleText,
                ui.RoundDescriptionText,
                ui.ChoiceButtons,
                ui.ChoiceButtonTexts,
                ui.SelectedChoiceTitleText,
                ui.SelectedChoiceText,
                ui.ChoiceFeedbackText,
                ui.ResultRowText,
                ui.ContinueButton,
                ui.TheoryCardPanel,
                ui.TheoryTitleText,
                ui.TheoryContentText,
                ui.TheorySourceText,
                ui.PausePanel,
                ui.ResumeButton,
                ui.RestartButton,
                ui.MenuButton);

            mapManager.SetReferences(backgroundImage, roundBackgrounds);
            gameManager.SetReferences(uiManager, mapManager);

            EditorUtility.SetDirty(uiManager);
            EditorUtility.SetDirty(mapManager);
            EditorUtility.SetDirty(gameManager);

            EnsureEventSystem(scene);
        }

        private static Sprite[] LoadRoundBackgrounds()
        {
            Sprite[] sprites = new Sprite[RoundDatabase.TotalRounds];
            for (int roundNumber = 1; roundNumber <= RoundDatabase.TotalRounds; roundNumber++)
            {
                RoundData round = RoundDatabase.GetRound(roundNumber);
                sprites[roundNumber - 1] = LoadSprite(round.BackgroundSpritePath);
            }

            return sprites;
        }

        private static void DestroyObject(string objectName)
        {
            GameObject existing = GameObject.Find(objectName);
            if (existing != null)
            {
                Object.DestroyImmediate(existing);
            }
        }

        private static Sprite LoadSprite(string path)
        {
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite == null)
            {
                Debug.LogWarning($"[GameSceneBuilder] Could not load sprite at '{path}'.");
            }

            return sprite;
        }

        private static void CreateMainCamera(Scene scene)
        {
            GameObject cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            EditorSceneManager.MoveGameObjectToScene(cameraObject, scene);

            Camera camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Color.black;
            camera.nearClipPlane = -10f;
            camera.farClipPlane = 10f;

            cameraObject.AddComponent<AudioListener>();
        }

        private static Canvas CreateCanvas(Scene scene)
        {
            GameObject canvasObject = new GameObject("GameCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            EditorSceneManager.MoveGameObjectToScene(canvasObject, scene);

            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = ReferenceResolution;
            scaler.matchWidthOrHeight = 0.5f;

            return canvas;
        }

        private static Image CreateBackground(Transform parent, Sprite sprite)
        {
            GameObject backgroundObject = CreateImage("BackgroundMap", parent, sprite, Color.white);
            RectTransform rect = backgroundObject.GetComponent<RectTransform>();
            Stretch(rect, Vector2.zero, Vector2.zero);

            Image image = backgroundObject.GetComponent<Image>();
            image.type = Image.Type.Simple;
            image.preserveAspect = false;
            return image;
        }

        private static UiBuildResult CreateGameUi(Transform canvas)
        {
            UiBuildResult result = new UiBuildResult();

            CreateHud(canvas, result);
            CreateEventPanel(canvas, result);
            CreateTheoryPanel(canvas, result);
            CreatePausePanel(canvas, result);

            // Keep all edit-time panels visible so the scene can be adjusted by hand.
            // Runtime visibility is reset by UIManager.ShowRound when Play starts.
            result.SelectingGroup.SetActive(true);
            result.ResolvedGroup.SetActive(true);
            result.TheoryCardPanel.SetActive(true);
            result.PausePanel.SetActive(true);

            return result;
        }

        private static void CreateHud(Transform canvas, UiBuildResult result)
        {
            Sprite hudBar = LoadSprite($"{RoundImageFolder}/hudBarBackground.png");
            Sprite statSlot = LoadSprite($"{RoundImageFolder}/hudStatSlot.png");
            Sprite moneyIcon = LoadSprite($"{RoundImageFolder}/moneyIcon.png");
            Sprite customersIcon = LoadSprite($"{RoundImageFolder}/customersIcon.png");
            Sprite independenceIcon = LoadSprite($"{RoundImageFolder}/independenceIcon.png");
            Sprite competitionIcon = LoadSprite($"{RoundImageFolder}/competitionIcon.png");
            Sprite monopolyIcon = LoadSprite($"{RoundImageFolder}/monopolyPowerIcon.png");
            Sprite pauseIcon = LoadSprite($"{RoundImageFolder}/pauseButton.png");

            GameObject hud = CreateImage("TopHUD", canvas, hudBar, Color.white);
            RectTransform hudRect = hud.GetComponent<RectTransform>();
            AnchorTop(hudRect, new Vector2(1540f, 108f), new Vector2(0f, -62f));

            result.MoneyText = CreateStatSlot(hud.transform, "MoneyStat", moneyIcon, statSlot, "Tiền", new Vector2(-560f, 0f));
            result.CustomersText = CreateStatSlot(hud.transform, "CustomersStat", customersIcon, statSlot, "Khách hàng", new Vector2(-280f, 0f));
            result.IndependenceText = CreateStatSlot(hud.transform, "IndependenceStat", independenceIcon, statSlot, "Tự chủ", new Vector2(0f, 0f));
            result.CompetitionText = CreateStatSlot(hud.transform, "CompetitionStat", competitionIcon, statSlot, "Cạnh tranh", new Vector2(280f, 0f));
            result.MonopolyPowerText = CreateStatSlot(hud.transform, "MonopolyPowerStat", monopolyIcon, statSlot, "Độc quyền", new Vector2(560f, 0f));

            result.PauseButton = CreateImageButton("PauseButton", hud.transform, pauseIcon, new Vector2(74f, 74f), new Vector2(720f, 0f));
        }

        private static TMP_Text CreateStatSlot(Transform parent, string name, Sprite icon, Sprite slotSprite, string label, Vector2 position)
        {
            GameObject slot = CreateImage(name, parent, slotSprite, Color.white);
            RectTransform slotRect = slot.GetComponent<RectTransform>();
            AnchorCenter(slotRect, new Vector2(250f, 72f), position);

            GameObject iconObject = CreateImage("Icon", slot.transform, icon, Color.white);
            AnchorCenter(iconObject.GetComponent<RectTransform>(), new Vector2(42f, 42f), new Vector2(-88f, 0f));

            TMP_Text labelText = CreateText("Label", slot.transform, label, 18, FontStyles.Bold, TextAlignmentOptions.Left);
            AnchorCenter(labelText.rectTransform, new Vector2(138f, 24f), new Vector2(26f, 15f));
            labelText.color = new Color(0.26f, 0.13f, 0.05f);

            TMP_Text valueText = CreateText("Value", slot.transform, "", 22, FontStyles.Bold, TextAlignmentOptions.Left);
            AnchorCenter(valueText.rectTransform, new Vector2(144f, 30f), new Vector2(28f, -14f));
            valueText.color = new Color(0.12f, 0.07f, 0.03f);
            return valueText;
        }

        private static void CreateEventPanel(Transform canvas, UiBuildResult result)
        {
            Sprite eventFrame = LoadSprite($"{RoundImageFolder}/eventPanelFrame.png");
            Sprite choiceButtonSprite = LoadSprite($"{RoundImageFolder}/choiceButtonBlank.png");
            Sprite continueSprite = LoadSprite($"{RoundImageFolder}/pauseButtoninPopUp.png");
            Sprite resolvedFrame = LoadSprite($"{RoundImageFolder}/resolvedChoiceFrame.png");

            GameObject panel = CreateImage("EventPanel", canvas, eventFrame, Color.white);
            RectTransform panelRect = panel.GetComponent<RectTransform>();
            AnchorBottomLeft(panelRect, new Vector2(900f, 430f), new Vector2(62f, 42f));

            result.SelectingGroup = new GameObject("SelectingGroup", typeof(RectTransform));
            result.SelectingGroup.transform.SetParent(panel.transform, false);
            Stretch(result.SelectingGroup.GetComponent<RectTransform>(), new Vector2(56f, 44f), new Vector2(-56f, -46f));

            result.RoundTitleText = CreateText("RoundTitleText", result.SelectingGroup.transform, "", 31, FontStyles.Bold, TextAlignmentOptions.Left);
            AnchorTopLeft(result.RoundTitleText.rectTransform, new Vector2(760f, 40f), new Vector2(0f, 0f));

            result.RoundDescriptionText = CreateText("RoundDescriptionText", result.SelectingGroup.transform, "", 21, FontStyles.Normal, TextAlignmentOptions.TopLeft);
            AnchorTopLeft(result.RoundDescriptionText.rectTransform, new Vector2(760f, 96f), new Vector2(0f, -46f));
            ConfigureBodyText(result.RoundDescriptionText, 16f, 22f);

            result.ChoiceButtons = new List<Button>();
            result.ChoiceButtonTexts = new List<TMP_Text>();

            Vector2[] choicePositions =
            {
                new Vector2(0f, 74f),
                new Vector2(0f, 8f),
                new Vector2(0f, -58f),
                new Vector2(0f, -124f)
            };

            for (int i = 0; i < 4; i++)
            {
                Button button = CreateImageButton($"ChoiceButton{(char)('A' + i)}", result.SelectingGroup.transform, choiceButtonSprite, new Vector2(760f, 54f), choicePositions[i]);
                TMP_Text label = CreateText("ChoiceText", button.transform, "", 24, FontStyles.Bold, TextAlignmentOptions.Center);
                Stretch(label.rectTransform, new Vector2(36f, 8f), new Vector2(-36f, -8f));
                ConfigureChoiceText(label);

                result.ChoiceButtons.Add(button);
                result.ChoiceButtonTexts.Add(label);
            }

            result.ResolvedGroup = new GameObject("ResolvedGroup", typeof(RectTransform));
            result.ResolvedGroup.transform.SetParent(panel.transform, false);
            Stretch(result.ResolvedGroup.GetComponent<RectTransform>(), new Vector2(56f, 44f), new Vector2(-56f, -46f));

            GameObject resolvedBox = CreateImage("SelectedChoiceBarAnchor", result.ResolvedGroup.transform, resolvedFrame, new Color(1f, 1f, 1f, 0.35f));
            result.ResolvedChoiceFrame = resolvedBox;
            AnchorTop(resolvedBox.GetComponent<RectTransform>(), new Vector2(684f, 64f), new Vector2(0f, -42f));

            TMP_Text selectedTitle = CreateText("SelectedChoiceTitleText", result.ResolvedGroup.transform, "Bạn đã chọn:", 30, FontStyles.Bold, TextAlignmentOptions.Left);
            result.SelectedChoiceTitleText = selectedTitle;
            AnchorTopLeft(selectedTitle.rectTransform, new Vector2(720f, 38f), new Vector2(34f, -24f));

            result.SelectedChoiceText = CreateText("SelectedChoiceText", result.ResolvedGroup.transform, "", 30, FontStyles.Bold, TextAlignmentOptions.Center);
            AnchorTop(result.SelectedChoiceText.rectTransform, new Vector2(640f, 48f), new Vector2(0f, -50f));
            ConfigureBodyText(result.SelectedChoiceText, 22f, 30f);

            result.ChoiceFeedbackText = CreateText("ChoiceFeedbackText", result.ResolvedGroup.transform, "", 24, FontStyles.Bold, TextAlignmentOptions.Center);
            AnchorTop(result.ChoiceFeedbackText.rectTransform, new Vector2(700f, 110f), new Vector2(0f, -114f));
            ConfigureBodyText(result.ChoiceFeedbackText, 18f, 25f);

            TMP_Text resultTitle = CreateText("ResultTitleText", result.ResolvedGroup.transform, "Kết quả lựa chọn:", 30, FontStyles.Bold, TextAlignmentOptions.Left);
            AnchorTopLeft(resultTitle.rectTransform, new Vector2(720f, 38f), new Vector2(34f, -220f));

            result.ResultRowText = CreateText("ResultRowText", result.ResolvedGroup.transform, "", 23, FontStyles.Bold, TextAlignmentOptions.Left);
            AnchorTopLeft(result.ResultRowText.rectTransform, new Vector2(720f, 72f), new Vector2(34f, -264f));
            ConfigureBodyText(result.ResultRowText, 17f, 24f);

            result.ContinueButton = CreateImageButton("ContinueButton", result.ResolvedGroup.transform, continueSprite, new Vector2(300f, 76f), new Vector2(175f, -150f));
            TMP_Text continueText = CreateText("ContinueText", result.ContinueButton.transform, "TIẾP TỤC", 30, FontStyles.Bold, TextAlignmentOptions.Center);
            Stretch(continueText.rectTransform, new Vector2(14f, 6f), new Vector2(-14f, -6f));
        }

        private static void CreateTheoryPanel(Transform canvas, UiBuildResult result)
        {
            Sprite popupFrame = LoadSprite($"{RoundImageFolder}/popupFrame.png");

            GameObject panel = CreateImage("TheoryCardPanel", canvas, popupFrame, Color.white);
            result.TheoryCardPanel = panel;
            AnchorBottomRight(panel.GetComponent<RectTransform>(), new Vector2(560f, 430f), new Vector2(-62f, 42f));

            TMP_Text header = CreateText("HeaderText", panel.transform, "THẺ LÝ THUYẾT", 32, FontStyles.Bold, TextAlignmentOptions.Center);
            AnchorTop(header.rectTransform, new Vector2(520f, 48f), new Vector2(0f, -42f));

            result.TheoryTitleText = CreateText("TheoryTitleText", panel.transform, "", 30, FontStyles.Bold, TextAlignmentOptions.Center);
            AnchorTop(result.TheoryTitleText.rectTransform, new Vector2(500f, 46f), new Vector2(0f, -102f));

            result.TheoryContentText = CreateText("TheoryContentText", panel.transform, "", 25, FontStyles.Normal, TextAlignmentOptions.TopLeft);
            Stretch(result.TheoryContentText.rectTransform, new Vector2(68f, 166f), new Vector2(-68f, -120f));
            ConfigureBodyText(result.TheoryContentText, 18f, 25f);

            result.TheorySourceText = CreateText("TheorySourceText", panel.transform, "", 22, FontStyles.Italic, TextAlignmentOptions.Center);
            AnchorBottom(result.TheorySourceText.rectTransform, new Vector2(500f, 42f), new Vector2(0f, 54f));
        }

        private static void CreatePausePanel(Transform canvas, UiBuildResult result)
        {
            Sprite pauseFrame = LoadSprite($"{RoundImageFolder}/pausePannelFrame.png");
            Sprite buttonSprite = LoadSprite($"{RoundImageFolder}/pauseButtoninPopUp.png");

            GameObject overlay = CreateImage("PausePanel", canvas, null, new Color(0f, 0f, 0f, 0.55f));
            result.PausePanel = overlay;
            Stretch(overlay.GetComponent<RectTransform>(), Vector2.zero, Vector2.zero);

            GameObject frame = CreateImage("PauseFrame", overlay.transform, pauseFrame, Color.white);
            AnchorCenter(frame.GetComponent<RectTransform>(), new Vector2(620f, 560f), Vector2.zero);

            TMP_Text title = CreateText("PauseTitleText", frame.transform, "TẠM DỪNG", 42, FontStyles.Bold, TextAlignmentOptions.Center);
            AnchorTop(title.rectTransform, new Vector2(430f, 58f), new Vector2(0f, -88f));

            result.ResumeButton = CreatePopupButton("ResumeButton", frame.transform, buttonSprite, "TIẾP TỤC", new Vector2(0f, -72f));
            result.RestartButton = CreatePopupButton("RestartButton", frame.transform, buttonSprite, "CHƠI LẠI", new Vector2(0f, -178f));
            result.MenuButton = CreatePopupButton("MenuButton", frame.transform, buttonSprite, "VỀ MENU", new Vector2(0f, -284f));
        }

        private static Button CreatePopupButton(string name, Transform parent, Sprite sprite, string text, Vector2 position)
        {
            Button button = CreateImageButton(name, parent, sprite, new Vector2(360f, 82f), position);
            TMP_Text label = CreateText("Label", button.transform, text, 31, FontStyles.Bold, TextAlignmentOptions.Center);
            Stretch(label.rectTransform, new Vector2(16f, 6f), new Vector2(-16f, -6f));
            return button;
        }

        private static GameObject CreateImage(string name, Transform parent, Sprite sprite, Color color)
        {
            GameObject gameObject = new GameObject(name, typeof(RectTransform), typeof(Image));
            gameObject.transform.SetParent(parent, false);

            Image image = gameObject.GetComponent<Image>();
            image.sprite = sprite;
            image.color = color;
            image.type = Image.Type.Simple;
            image.preserveAspect = sprite != null;
            image.raycastTarget = false;

            return gameObject;
        }

        private static Button CreateImageButton(string name, Transform parent, Sprite sprite, Vector2 size, Vector2 position)
        {
            GameObject gameObject = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            gameObject.transform.SetParent(parent, false);
            AnchorCenter(gameObject.GetComponent<RectTransform>(), size, position);

            Image image = gameObject.GetComponent<Image>();
            image.sprite = sprite;
            image.type = Image.Type.Simple;
            image.preserveAspect = false;
            image.raycastTarget = true;

            Button button = gameObject.GetComponent<Button>();
            button.targetGraphic = image;
            button.onClick.RemoveAllListeners();
            return button;
        }

        private static TMP_Text CreateText(string name, Transform parent, string text, float fontSize, FontStyles style, TextAlignmentOptions alignment)
        {
            GameObject gameObject = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            gameObject.transform.SetParent(parent, false);

            TMP_Text tmpText = gameObject.GetComponent<TMP_Text>();
            tmpText.font = style == FontStyles.Bold ? boldFont : regularFont;
            tmpText.text = text;
            tmpText.fontSize = fontSize;
            tmpText.fontStyle = style;
            tmpText.alignment = alignment;
            tmpText.enableWordWrapping = true;
            tmpText.overflowMode = TextOverflowModes.Truncate;
            tmpText.color = new Color(0.19f, 0.1f, 0.04f);
            tmpText.raycastTarget = false;

            return tmpText;
        }

        private static void ConfigureChoiceText(TMP_Text text)
        {
            text.enableAutoSizing = true;
            text.fontSizeMin = 14f;
            text.fontSizeMax = 25f;
            text.overflowMode = TextOverflowModes.Truncate;
            text.enableWordWrapping = true;
        }

        private static void ConfigureBodyText(TMP_Text text, float minSize, float maxSize)
        {
            text.enableAutoSizing = true;
            text.fontSizeMin = minSize;
            text.fontSizeMax = maxSize;
            text.enableWordWrapping = true;
            text.overflowMode = TextOverflowModes.Truncate;
        }

        private static void Stretch(RectTransform rect, Vector2 offsetMin, Vector2 offsetMax)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;
        }

        private static void AnchorCenter(RectTransform rect, Vector2 size, Vector2 position)
        {
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = size;
            rect.anchoredPosition = position;
        }

        private static void AnchorTop(RectTransform rect, Vector2 size, Vector2 position)
        {
            rect.anchorMin = new Vector2(0.5f, 1f);
            rect.anchorMax = new Vector2(0.5f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.sizeDelta = size;
            rect.anchoredPosition = position;
        }

        private static void AnchorTopLeft(RectTransform rect, Vector2 size, Vector2 position)
        {
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.sizeDelta = size;
            rect.anchoredPosition = position;
        }

        private static void AnchorBottom(RectTransform rect, Vector2 size, Vector2 position)
        {
            rect.anchorMin = new Vector2(0.5f, 0f);
            rect.anchorMax = new Vector2(0.5f, 0f);
            rect.pivot = new Vector2(0.5f, 0f);
            rect.sizeDelta = size;
            rect.anchoredPosition = position;
        }

        private static void AnchorBottomLeft(RectTransform rect, Vector2 size, Vector2 position)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.zero;
            rect.pivot = Vector2.zero;
            rect.sizeDelta = size;
            rect.anchoredPosition = position;
        }

        private static void AnchorBottomRight(RectTransform rect, Vector2 size, Vector2 position)
        {
            rect.anchorMin = new Vector2(1f, 0f);
            rect.anchorMax = new Vector2(1f, 0f);
            rect.pivot = new Vector2(1f, 0f);
            rect.sizeDelta = size;
            rect.anchoredPosition = position;
        }

        private static void EnsureEventSystem(Scene scene)
        {
            GameObject eventSystemObject = new GameObject("EventSystem");
            EditorSceneManager.MoveGameObjectToScene(eventSystemObject, scene);
            eventSystemObject.AddComponent<EventSystem>();
            eventSystemObject.AddComponent<InputSystemUIInputModule>();
        }

        private static void AddProjectScenesToBuildSettings()
        {
            AddSceneToBuildSettings("Assets/TheLastShop/Scenes/MainMenuScene.unity");
            AddSceneToBuildSettings(ScenePath);
            AddSceneToBuildSettings("Assets/TheLastShop/Scenes/EndingScene.unity");
        }

        private static void AddSceneToBuildSettings(string scenePath)
        {
            if (!File.Exists(scenePath))
            {
                Debug.LogWarning($"[GameSceneBuilder] Scene not found for Build Settings: '{scenePath}'. Build that scene first if you need it.");
                return;
            }

            List<EditorBuildSettingsScene> scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            foreach (EditorBuildSettingsScene scene in scenes)
            {
                if (scene.path == scenePath)
                {
                    scene.enabled = true;
                    EditorBuildSettings.scenes = scenes.ToArray();
                    return;
                }
            }

            scenes.Add(new EditorBuildSettingsScene(scenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }

        private class UiBuildResult
        {
            public TMP_Text MoneyText;
            public TMP_Text CustomersText;
            public TMP_Text IndependenceText;
            public TMP_Text CompetitionText;
            public TMP_Text MonopolyPowerText;
            public Button PauseButton;
            public GameObject SelectingGroup;
            public GameObject ResolvedGroup;
            public GameObject ResolvedChoiceFrame;
            public TMP_Text RoundTitleText;
            public TMP_Text RoundDescriptionText;
            public List<Button> ChoiceButtons;
            public List<TMP_Text> ChoiceButtonTexts;
            public TMP_Text SelectedChoiceTitleText;
            public TMP_Text SelectedChoiceText;
            public TMP_Text ChoiceFeedbackText;
            public TMP_Text ResultRowText;
            public Button ContinueButton;
            public GameObject TheoryCardPanel;
            public TMP_Text TheoryTitleText;
            public TMP_Text TheoryContentText;
            public TMP_Text TheorySourceText;
            public GameObject PausePanel;
            public Button ResumeButton;
            public Button RestartButton;
            public Button MenuButton;
        }
    }
}
