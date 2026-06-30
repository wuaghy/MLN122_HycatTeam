# Main Menu Setup

1. Open Unity.
2. Choose `Tools > The Last Shop > Generate TMP Font Assets`.
3. Choose `Tools > The Last Shop > Build Main Menu Scene`.
4. Open `Assets/TheLastShop/Scenes/MainMenuScene.unity`.
5. Press Play to test hover and click animation on `PlayButton`, `InstructionButton`, and `QuitButton`.

# Game Scene Setup

1. Open Unity and wait for scripts to compile.
2. Choose `Tools > The Last Shop > Generate TMP Font Assets`.
3. Choose `Tools > The Last Shop > Build Game Scene`.
4. Choose `Tools > The Last Shop > Build Ending Scene`.
5. Open `Assets/TheLastShop/Scenes/GameScene.unity`.
6. Press Play to test all 7 rounds, background changes, choice resolving, HUD updates, theory card, transition to EndingScene, and Pause Menu resume/restart/main menu actions.

The Game Scene builder only rebuilds the UI when you click the editor menu. Runtime scripts use the scene references already in the scene, so manual layout edits will not be recreated when you press Play.
