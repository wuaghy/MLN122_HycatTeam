using System.Collections.Generic;
using System.IO;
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
    public static class EndingSceneBuilder
    {
        private const string ScenePath = "Assets/TheLastShop/Scenes/EndingScene.unity";
        private static readonly Vector2 ReferenceResolution = new Vector2(1920f, 1080f);
        private static TMP_FontAsset regularFont;
        private static TMP_FontAsset boldFont;

        [MenuItem("Tools/The Last Shop/Build Ending Scene")]
        public static void BuildEndingScene()
        {
            EnsureProjectFolders();
            BeVietnamProFontAssetBuilder.EnsureFontAssetsExist();
            regularFont = BeVietnamProFontAssetBuilder.GetRegularFontAsset();
            boldFont = BeVietnamProFontAssetBuilder.GetBoldFontAsset();

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                Debug.Log("[EndingSceneBuilder] Build cancelled because scene saving was declined.");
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

            Debug.Log($"[EndingSceneBuilder] EndingScene built and saved at '{ScenePath}'.");
        }

        private static void EnsureProjectFolders()
        {
            EnsureFolder("Assets", "TheLastShop");
            EnsureFolder("Assets/TheLastShop", "Scenes");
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
            DestroyObject("EndingCanvas");
            DestroyObject("EndingController");
            DestroyObject("EventSystem");

            CreateMainCamera(scene);
            Canvas canvas = CreateCanvas(scene);

            Sprite monopolyBackground = LoadSpriteByFilename("ending_monopoly.png");
            Sprite dependentBackground = LoadSpriteByFilename("ending_dependent.png");
            Sprite fairMarketBackground = LoadSpriteByFilename("ending_fair_market.png", false);
            if (fairMarketBackground == null)
            {
                fairMarketBackground = LoadSpriteByFilename("ending_fear_market.png");
            }

            Sprite popupFrame = LoadSpriteByFilename("popupFrame.png");
            Sprite buttonSprite = LoadSpriteByFilename("pauseButtoninPopUp.png");

            Image backgroundImage = CreateBackground(canvas.transform, fairMarketBackground);
            EndingUiRefs ui = CreateEndingUi(canvas.transform, popupFrame, buttonSprite);

            GameObject controllerObject = new GameObject("EndingController");
            EditorSceneManager.MoveGameObjectToScene(controllerObject, scene);
            EndingController controller = controllerObject.AddComponent<EndingController>();
            controller.SetReferences(
                backgroundImage,
                monopolyBackground,
                dependentBackground,
                fairMarketBackground,
                ui.EndingTitleText,
                ui.EndingSubtitleText,
                ui.LessonTitleText,
                ui.LessonContentText,
                ui.SourceText,
                ui.FinalStatsText,
                ui.RestartButton,
                ui.MainMenuButton);

            EditorUtility.SetDirty(controller);
            EnsureEventSystem(scene);
        }

        private static void DestroyObject(string objectName)
        {
            GameObject existing = GameObject.Find(objectName);
            if (existing != null)
            {
                Object.DestroyImmediate(existing);
            }
        }

        private static Sprite LoadSpriteByFilename(string filename, bool warnIfMissing = true)
        {
            string nameWithoutExtension = Path.GetFileNameWithoutExtension(filename);
            string[] guids = AssetDatabase.FindAssets(nameWithoutExtension, new[] { "Assets" });

            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (Path.GetFileName(path) == filename)
                {
                    EnsureSpriteImportSettings(path);
                    return AssetDatabase.LoadAssetAtPath<Sprite>(path);
                }
            }

            if (warnIfMissing)
            {
                Debug.LogWarning($"[EndingSceneBuilder] Could not find sprite named '{filename}'.");
            }

            return null;
        }

        private static void EnsureSpriteImportSettings(string assetPath)
        {
            TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null)
            {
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
            GameObject canvasObject = new GameObject("EndingCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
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
            GameObject backgroundObject = CreateImage("BackgroundImage", parent, sprite, Color.white);
            Stretch(backgroundObject.GetComponent<RectTransform>(), Vector2.zero, Vector2.zero);

            Image image = backgroundObject.GetComponent<Image>();
            image.preserveAspect = false;
            return image;
        }

        private static EndingUiRefs CreateEndingUi(Transform canvas, Sprite popupFrame, Sprite buttonSprite)
        {
            EndingUiRefs refs = new EndingUiRefs();

            GameObject panel = CreateImage("EndingContentPanel", canvas, popupFrame, popupFrame != null ? Color.white : new Color(0.84f, 0.74f, 0.58f, 0.96f));
            AnchorCenter(panel.GetComponent<RectTransform>(), new Vector2(1080f, 880f), Vector2.zero);

            refs.EndingTitleText = CreateText("EndingTitleText", panel.transform, "KẾT QUẢ CUỐI CÙNG", 42, FontStyles.Bold, TextAlignmentOptions.Center);
            AnchorTop(refs.EndingTitleText.rectTransform, new Vector2(850f, 58f), new Vector2(0f, -68f));

            refs.EndingSubtitleText = CreateText("EndingSubtitleText", panel.transform, "", 38, FontStyles.Bold, TextAlignmentOptions.Center);
            AnchorTop(refs.EndingSubtitleText.rectTransform, new Vector2(850f, 56f), new Vector2(0f, -132f));

            refs.LessonTitleText = CreateText("LessonTitleText", panel.transform, "", 29, FontStyles.Bold, TextAlignmentOptions.Center);
            AnchorTop(refs.LessonTitleText.rectTransform, new Vector2(880f, 74f), new Vector2(0f, -202f));
            ConfigureAutoText(refs.LessonTitleText, 22f, 30f);

            refs.LessonContentText = CreateScrollableLesson(panel.transform);

            refs.SourceText = CreateText("SourceText", panel.transform, "", 21, FontStyles.Italic, TextAlignmentOptions.Center);
            AnchorBottom(refs.SourceText.rectTransform, new Vector2(850f, 46f), new Vector2(0f, 186f));
            ConfigureAutoText(refs.SourceText, 17f, 22f);

            refs.FinalStatsText = CreateText("FinalStatsText", panel.transform, "", 24, FontStyles.Bold, TextAlignmentOptions.TopLeft);
            AnchorBottomLeft(refs.FinalStatsText.rectTransform, new Vector2(420f, 160f), new Vector2(118f, 62f));
            ConfigureAutoText(refs.FinalStatsText, 18f, 24f);

            refs.RestartButton = CreateButton("RestartButton", panel.transform, buttonSprite, "CHƠI LẠI", new Vector2(262f, 78f), new Vector2(110f, 102f));
            refs.MainMenuButton = CreateButton("MainMenuButton", panel.transform, buttonSprite, "VỀ MENU", new Vector2(262f, 78f), new Vector2(400f, 102f));

            return refs;
        }

        private static TMP_Text CreateScrollableLesson(Transform parent)
        {
            GameObject scrollObject = new GameObject("LessonContentScrollRect", typeof(RectTransform), typeof(Image), typeof(RectMask2D), typeof(ScrollRect));
            scrollObject.transform.SetParent(parent, false);
            AnchorTop(scrollObject.GetComponent<RectTransform>(), new Vector2(860f, 260f), new Vector2(0f, -300f));

            Image viewportImage = scrollObject.GetComponent<Image>();
            viewportImage.color = new Color(1f, 1f, 1f, 0f);

            GameObject contentObject = new GameObject("Content", typeof(RectTransform));
            contentObject.transform.SetParent(scrollObject.transform, false);
            RectTransform contentRect = contentObject.GetComponent<RectTransform>();
            contentRect.anchorMin = new Vector2(0f, 1f);
            contentRect.anchorMax = new Vector2(1f, 1f);
            contentRect.pivot = new Vector2(0.5f, 1f);
            contentRect.offsetMin = new Vector2(0f, -420f);
            contentRect.offsetMax = Vector2.zero;
            contentRect.sizeDelta = new Vector2(0f, 420f);

            TMP_Text lessonText = CreateText("LessonContentText", contentObject.transform, "", 26, FontStyles.Normal, TextAlignmentOptions.TopLeft);
            Stretch(lessonText.rectTransform, Vector2.zero, Vector2.zero);
            ConfigureAutoText(lessonText, 20f, 26f);

            ScrollRect scrollRect = scrollObject.GetComponent<ScrollRect>();
            scrollRect.viewport = scrollObject.GetComponent<RectTransform>();
            scrollRect.content = contentRect;
            scrollRect.horizontal = false;
            scrollRect.vertical = true;
            scrollRect.movementType = ScrollRect.MovementType.Clamped;

            return lessonText;
        }

        private static Button CreateButton(string name, Transform parent, Sprite sprite, string labelText, Vector2 size, Vector2 position)
        {
            GameObject buttonObject = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            buttonObject.transform.SetParent(parent, false);
            AnchorBottom(buttonObject.GetComponent<RectTransform>(), size, position);

            Image image = buttonObject.GetComponent<Image>();
            image.sprite = sprite;
            image.type = Image.Type.Simple;
            image.preserveAspect = false;

            Button button = buttonObject.GetComponent<Button>();
            button.targetGraphic = image;
            button.onClick.RemoveAllListeners();

            TMP_Text label = CreateText("Label", buttonObject.transform, labelText, 29, FontStyles.Bold, TextAlignmentOptions.Center);
            Stretch(label.rectTransform, new Vector2(14f, 6f), new Vector2(-14f, -6f));
            ConfigureAutoText(label, 21f, 29f);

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

            return gameObject;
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
            tmpText.color = new Color(0.18f, 0.09f, 0.035f);
            tmpText.raycastTarget = false;

            return tmpText;
        }

        private static void ConfigureAutoText(TMP_Text text, float minSize, float maxSize)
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
            AddSceneToBuildSettings("Assets/TheLastShop/Scenes/GameScene.unity");
            AddSceneToBuildSettings(ScenePath);
        }

        private static void AddSceneToBuildSettings(string scenePath)
        {
            if (!File.Exists(scenePath))
            {
                Debug.LogWarning($"[EndingSceneBuilder] Scene not found for Build Settings: '{scenePath}'.");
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

        private class EndingUiRefs
        {
            public TMP_Text EndingTitleText;
            public TMP_Text EndingSubtitleText;
            public TMP_Text LessonTitleText;
            public TMP_Text LessonContentText;
            public TMP_Text SourceText;
            public TMP_Text FinalStatsText;
            public Button RestartButton;
            public Button MainMenuButton;
        }
    }
}
