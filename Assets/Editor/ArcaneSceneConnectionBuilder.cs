using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public static class ArcaneSceneConnectionBuilder
{
    const string MenuPath = "Assets/Scenes/MainMenu.unity";
    const string ArenaPath = "Assets/Scenes/BattleArena.unity";
    [MenuItem("Arcane Towers/11. Connect Main Menu and Battle")]
    public static void Connect()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) { EditorUtility.DisplayDialog("Arcane Towers", "Stop Play first.", "OK"); return; }
        if (!AssetDatabase.LoadAssetAtPath<SceneAsset>(MenuPath) || !AssetDatabase.LoadAssetAtPath<SceneAsset>(ArenaPath)) { EditorUtility.DisplayDialog("Arcane Towers", "MainMenu or BattleArena scene missing.", "OK"); return; }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var menuScene = EditorSceneManager.OpenScene(MenuPath, OpenSceneMode.Single);
        ArcaneMainMenu controller = null;
        foreach (var root in menuScene.GetRootGameObjects()) { controller = root.GetComponentInChildren<ArcaneMainMenu>(true); if(controller) break; }
        if (!controller) { EditorUtility.DisplayDialog("Arcane Towers", "Main Menu Controller missing.", "OK"); return; }
        Undo.RecordObject(controller, "Connect battle arena");
        controller.arenaPath = ArenaPath;
        EditorUtility.SetDirty(controller);
        EditorSceneManager.MarkSceneDirty(menuScene);
        if (!EditorSceneManager.SaveScene(menuScene)) return;
        var scenes = new List<EditorBuildSettingsScene> { new EditorBuildSettingsScene(MenuPath,true), new EditorBuildSettingsScene(ArenaPath,true) };
        foreach(var scene in EditorBuildSettings.scenes) if(scene.path != MenuPath && scene.path != ArenaPath) scenes.Add(scene);
        EditorBuildSettings.scenes = scenes.ToArray();
        Selection.activeGameObject = controller.gameObject;
        EditorUtility.DisplayDialog("Arcane Towers", "Main menu connected. Press Play in Unity, then Play in the game menu.", "OK");
    }
}
