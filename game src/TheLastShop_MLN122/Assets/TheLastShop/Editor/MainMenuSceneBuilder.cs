using System.Collections.Generic;
using System.IO;
using TheLastShop.UI;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace TheLastShop.EditorTools
{
    /// <summary>
    /// Usage:
    /// 1. Open Unity.
    /// 2. Click Tools > The Last Shop > Build Main Menu Scene.
    /// 3. Open Assets/TheLastShop/Scenes/MainMenuScene.unity.
    /// 4. Press Play to test the buttons and hover/click animation.
    /// </summary>
    public static class MainMenuSceneBuilder
    {
        private const string ScenePath = "Assets/TheLastShop/Scenes/MainMenuScene.unity";
        private const string BackgroundPath = "Assets/Sprites/MainMenu/background.png";
        private const string PlayButtonPath = "Assets/Sprites/MainMenu/playButton.png";
        private const string InstructionButtonPath = "Assets/Sprites/MainMenu/InstructionButton.png";
        private const string QuitButtonPath = "Assets/Sprites/MainMenu/quitButton.png";
        private const string PopupFramePath = "Assets/Sprites/RoundImage/popupFrame.png";
        private const string CloseButtonPath = "Assets/Sprites/RoundImage/close_button.png";

        private static readonly Vector2 CanvasReferenceResolution = new Vector2(1920f, 1080f);
        private static readonly Vector2 ButtonSize = new Vector2(520f, 120f);

        [MenuItem("Tools/The Last Shop/Build Main Menu Scene")]
        public static void BuildMainMenuScene()
        {
            EnsureProjectFolders();
            EnsureSpriteImportSettings(BackgroundPath);
            EnsureSpriteImportSettings(PlayButtonPath);
            EnsureSpriteImportSettings(InstructionButtonPath);
            EnsureSpriteImportSettings(QuitButtonPath);
            EnsureSpriteImportSettings(PopupFramePath);
            EnsureSpriteImportSettings(CloseButtonPath);
            BeVietnamProFontAssetBuilder.EnsureFontAssetsExist();

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                Debug.Log("[MainMenuSceneBuilder] Build cancelled because scene saving was declined.");
                return;
            }

            Scene scene = OpenOrCreateScene();
            EditorSceneManager.SetActiveScene(scene);

            BuildSceneContents(scene);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AddProjectScenesToBuildSettings();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"[MainMenuSceneBuilder] Main menu scene built and saved at '{ScenePath}'.");
        }

        private static void EnsureProjectFolders()
        {
            EnsureFolder("Assets", "TheLastShop");
            EnsureFolder("Assets/TheLastShop", "Scenes");
            EnsureFolder("Assets/TheLastShop", "Scripts");
            EnsureFolder("Assets/TheLastShop/Scripts", "UI");
            EnsureFolder("Assets/TheLastShop", "Editor");
        }

        private static void EnsureFolder(string parent, string childName)
        {
            string targetPath = $"{parent}/{childName}";
            if (!AssetDatabase.IsValidFolder(targetPath))
            {
                AssetDatabase.CreateFolder(parent, childName);
            }
        }

        private static void EnsureSpriteImportSettings(string assetPath)
        {
            TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null)
            {
                Debug.LogWarning($"[MainMenuSceneBuilder] Sprite asset not found at '{assetPath}'.");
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

            Scene newScene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            EditorSceneManager.SaveScene(newScene, ScenePath);
            return newScene;
        }

        private static void BuildSceneContents(Scene scene)
        {
            DestroyExistingObject("Main Camera");
            DestroyExistingObject("MainMenuCanvas");
            DestroyExistingObject("MainMenuController");
            DestroyExistingObject("EventSystem");

            Sprite backgroundSprite = LoadSprite(BackgroundPath);
            Sprite playSprite = LoadSprite(PlayButtonPath);
            Sprite instructionSprite = LoadSprite(InstructionButtonPath);
            Sprite quitSprite = LoadSprite(QuitButtonPath);
            Sprite popupFrameSprite = LoadSprite(PopupFramePath);
            Sprite closeButtonSprite = LoadSprite(CloseButtonPath);

            CreateMainCamera(scene);

            Canvas canvas = CreateCanvas(scene);
            GameObject controllerObject = new GameObject("MainMenuController");
            EditorSceneManager.MoveGameObjectToScene(controllerObject, scene);
            MainMenuController controller = controllerObject.AddComponent<MainMenuController>();

            CreateBackground(canvas.transform, backgroundSprite);
            CreateMenuButton(canvas.transform, "PlayButton", playSprite, new Vector2(0f, 80f), controller.PlayGameWithDelay);
            CreateMenuButton(canvas.transform, "InstructionButton", instructionSprite, new Vector2(0f, -80f), controller.ShowInstructionsWithDelay);
            CreateMenuButton(canvas.transform, "QuitButton", quitSprite, new Vector2(0f, -240f), controller.QuitGameWithDelay);

            GameObject instructionPopup = CreateInstructionPopup(canvas.transform, popupFrameSprite, closeButtonSprite, controller.HideInstructions);
            controller.SetInstructionPopup(instructionPopup);
            instructionPopup.SetActive(false);

            EnsureEventSystem(scene);
            EditorUtility.SetDirty(controller);
        }

        private static void DestroyExistingObject(string objectName)
        {
            GameObject existing = GameObject.Find(objectName);
            if (existing != null)
            {
                Object.DestroyImmediate(existing);
            }
        }

        private static Sprite LoadSprite(string assetPath)
        {
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
            if (sprite == null)
            {
                Debug.LogWarning($"[MainMenuSceneBuilder] Could not load sprite at '{assetPath}'.");
            }

            return sprite;
        }

        private static void CreateMainCamera(Scene scene)
        {
            GameObject cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            EditorSceneManager.MoveGameObjectToScene(cameraObject, scene);

            Camera cameraComponent = cameraObject.AddComponent<Camera>();
            cameraComponent.orthographic = true;
            cameraComponent.clearFlags = CameraClearFlags.SolidColor;
            cameraComponent.backgroundColor = Color.black;
            cameraComponent.nearClipPlane = -10f;
            cameraComponent.farClipPlane = 10f;

            cameraObject.AddComponent<AudioListener>();
        }

        private static Canvas CreateCanvas(Scene scene)
        {
            GameObject canvasObject = new GameObject("MainMenuCanvas");
            EditorSceneManager.MoveGameObjectToScene(canvasObject, scene);

            Canvas canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = CanvasReferenceResolution;
            scaler.matchWidthOrHeight = 0.5f;

            canvasObject.AddComponent<GraphicRaycaster>();
            return canvas;
        }

        private static void CreateBackground(Transform parent, Sprite sprite)
        {
            GameObject backgroundObject = new GameObject("Background", typeof(RectTransform), typeof(Image));
            backgroundObject.transform.SetParent(parent, false);

            RectTransform rectTransform = backgroundObject.GetComponent<RectTransform>();
            rectTransform.anchorMin = Vector2.zero;
            rectTransform.anchorMax = Vector2.one;
            rectTransform.offsetMin = Vector2.zero;
            rectTransform.offsetMax = Vector2.zero;

            Image image = backgroundObject.GetComponent<Image>();
            image.sprite = sprite;
            image.type = Image.Type.Simple;
            image.preserveAspect = false;
        }

        private static Button CreateMenuButton(
            Transform parent,
            string buttonName,
            Sprite sprite,
            Vector2 anchoredPosition,
            UnityEngine.Events.UnityAction onClickAction)
        {
            GameObject buttonObject = new GameObject(buttonName, typeof(RectTransform), typeof(Image), typeof(Button), typeof(MenuButtonAnimator));
            buttonObject.transform.SetParent(parent, false);

            RectTransform rectTransform = buttonObject.GetComponent<RectTransform>();
            rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            rectTransform.pivot = new Vector2(0.5f, 0.5f);
            rectTransform.sizeDelta = ButtonSize;
            rectTransform.anchoredPosition = anchoredPosition;

            Image image = buttonObject.GetComponent<Image>();
            image.sprite = sprite;
            image.type = Image.Type.Simple;
            image.preserveAspect = false;

            Button button = buttonObject.GetComponent<Button>();
            button.targetGraphic = image;
            ConfigureButtonEvent(button, onClickAction);

            return button;
        }

        private static GameObject CreateInstructionPopup(
            Transform parent,
            Sprite popupFrameSprite,
            Sprite closeButtonSprite,
            UnityEngine.Events.UnityAction onCloseAction)
        {
            GameObject popupRoot = new GameObject("InstructionPopup", typeof(RectTransform), typeof(Image));
            popupRoot.transform.SetParent(parent, false);

            RectTransform popupRect = popupRoot.GetComponent<RectTransform>();
            popupRect.anchorMin = Vector2.zero;
            popupRect.anchorMax = Vector2.one;
            popupRect.offsetMin = Vector2.zero;
            popupRect.offsetMax = Vector2.zero;

            Image overlayImage = popupRoot.GetComponent<Image>();
            overlayImage.color = new Color(0f, 0f, 0f, 0.65f);

            GameObject panelObject = new GameObject("Panel", typeof(RectTransform), typeof(Image));
            panelObject.transform.SetParent(popupRoot.transform, false);

            RectTransform panelRect = panelObject.GetComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0.5f, 0.5f);
            panelRect.anchorMax = new Vector2(0.5f, 0.5f);
            panelRect.pivot = new Vector2(0.5f, 0.5f);
            panelRect.sizeDelta = new Vector2(1160f, 700f);

            Image panelImage = panelObject.GetComponent<Image>();
            panelImage.sprite = popupFrameSprite;
            panelImage.color = Color.white;
            panelImage.preserveAspect = false;

            GameObject borderObject = new GameObject("Border", typeof(RectTransform), typeof(Image));
            borderObject.transform.SetParent(panelObject.transform, false);
            borderObject.SetActive(false);

            RectTransform borderRect = borderObject.GetComponent<RectTransform>();
            borderRect.anchorMin = Vector2.zero;
            borderRect.anchorMax = Vector2.one;
            borderRect.offsetMin = new Vector2(16f, 16f);
            borderRect.offsetMax = new Vector2(-16f, -16f);

            Image borderImage = borderObject.GetComponent<Image>();
            borderImage.color = new Color(0.45f, 0.29f, 0.14f, 0.45f);

            TMP_FontAsset bodyFontAsset = BeVietnamProFontAssetBuilder.GetRegularFontAsset();
            TMP_FontAsset boldFontAsset = BeVietnamProFontAssetBuilder.GetBoldFontAsset();

            if (bodyFontAsset == null)
            {
                Debug.LogWarning(
                    "[MainMenuSceneBuilder] Be Vietnam Pro TMP font asset is missing. " +
                    "Run Tools > The Last Shop > Generate TMP Font Assets.");
            }

            GameObject titleObject = new GameObject("TitleText", typeof(RectTransform), typeof(TextMeshProUGUI));
            titleObject.transform.SetParent(panelObject.transform, false);

            RectTransform titleRect = titleObject.GetComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0.5f, 1f);
            titleRect.anchorMax = new Vector2(0.5f, 1f);
            titleRect.pivot = new Vector2(0.5f, 1f);
            titleRect.sizeDelta = new Vector2(700f, 80f);
            titleRect.anchoredPosition = new Vector2(0f, -96f);

            TextMeshProUGUI titleText = titleObject.GetComponent<TextMeshProUGUI>();
            titleText.font = boldFontAsset != null ? boldFontAsset : bodyFontAsset;
            titleText.fontSize = 38;
            titleText.alignment = TextAlignmentOptions.Center;
            titleText.color = new Color(0.19f, 0.11f, 0.05f, 1f);
            titleText.fontStyle = FontStyles.Bold;
            titleText.text = "Hướng dẫn";

            GameObject textObject = new GameObject("InstructionText", typeof(RectTransform), typeof(TextMeshProUGUI));
            textObject.transform.SetParent(panelObject.transform, false);

            RectTransform textRect = textObject.GetComponent<RectTransform>();
            textRect.anchorMin = new Vector2(0.5f, 0.5f);
            textRect.anchorMax = new Vector2(0.5f, 0.5f);
            textRect.pivot = new Vector2(0.5f, 0.5f);
            textRect.sizeDelta = new Vector2(860f, 340f);
            textRect.anchoredPosition = new Vector2(0f, -18f);

            TextMeshProUGUI instructionText = textObject.GetComponent<TextMeshProUGUI>();
            instructionText.font = bodyFontAsset;
            instructionText.fontSize = 30;
            instructionText.alignment = TextAlignmentOptions.Center;
            instructionText.color = new Color(0.19f, 0.11f, 0.05f, 1f);
            instructionText.enableWordWrapping = true;
            instructionText.fontStyle = FontStyles.Normal;
            instructionText.text =
                "Bạn là chủ của <b>cửa hàng cuối cùng</b> còn trụ lại trong thị trấn.\n\n" +
                "Mỗi quyết định của bạn sẽ ảnh hưởng đến khách hàng, cạnh tranh và tương lai của thị trường.\n\n" +
                "Liệu bạn có thể duy trì một thị trường công bằng, hay sẽ chứng kiến sự hình thành của độc quyền?";

            CreatePopupCloseButton(panelObject.transform, closeButtonSprite, onCloseAction);
            return popupRoot;
        }

        private static Button CreatePopupCloseButton(
            Transform parent,
            Sprite closeButtonSprite,
            UnityEngine.Events.UnityAction onCloseAction)
        {
            GameObject buttonObject = new GameObject("CloseButton", typeof(RectTransform), typeof(Image), typeof(Button));
            buttonObject.transform.SetParent(parent, false);

            RectTransform rectTransform = buttonObject.GetComponent<RectTransform>();
            rectTransform.anchorMin = new Vector2(1f, 1f);
            rectTransform.anchorMax = new Vector2(1f, 1f);
            rectTransform.pivot = new Vector2(1f, 1f);
            rectTransform.sizeDelta = new Vector2(74f, 74f);
            rectTransform.anchoredPosition = new Vector2(-82f, -68f);

            Image image = buttonObject.GetComponent<Image>();
            image.sprite = closeButtonSprite;
            image.color = Color.white;
            image.preserveAspect = true;

            Button button = buttonObject.GetComponent<Button>();
            button.targetGraphic = image;
            ConfigureButtonEvent(button, onCloseAction);

            return button;
        }

        private static void ConfigureButtonEvent(Button button, UnityEngine.Events.UnityAction action)
        {
            ClearPersistentListeners(button);
            button.onClick.RemoveAllListeners();
            UnityEventTools.AddPersistentListener(button.onClick, action);
            EditorUtility.SetDirty(button);
        }

        private static void ClearPersistentListeners(Button button)
        {
            for (int i = button.onClick.GetPersistentEventCount() - 1; i >= 0; i--)
            {
                UnityEventTools.RemovePersistentListener(button.onClick, i);
            }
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
            AddSceneToBuildSettings(ScenePath);
            AddSceneToBuildSettings("Assets/TheLastShop/Scenes/GameScene.unity");
            AddSceneToBuildSettings("Assets/TheLastShop/Scenes/EndingScene.unity");
        }

        private static void AddSceneToBuildSettings(string scenePath)
        {
            if (!File.Exists(scenePath))
            {
                Debug.LogWarning($"[MainMenuSceneBuilder] Scene not found for Build Settings: '{scenePath}'. Build that scene first if you need it.");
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
    }
}
