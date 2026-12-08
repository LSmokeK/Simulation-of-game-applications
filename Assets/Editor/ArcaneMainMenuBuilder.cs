using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using System.Linq;
using System.Collections.Generic;

public static class ArcaneMainMenuBuilder
{
    const string MenuPath = "Assets/Scenes/MainMenu.unity";
    const string BackgroundPath = "Assets/Sprites/ArcaneV2/Menu/Menu.png";
    const string AudioFolder = "Assets/Audio/Menu/";

    [MenuItem("Arcane Towers/1. Create Main Menu")]
    public static void Build()
    {
        var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(BackgroundPath);
        var clips = new[] { "Wood_Creak", "Bamboo_Click", "Bamboo_Rustle", "Waterfall", "Wind" }
            .Select(name => AssetDatabase.LoadAssetAtPath<AudioClip>(AudioFolder + name + ".wav")).ToArray();
        if (texture == null || clips.Any(clip => clip == null))
        {
            EditorUtility.DisplayDialog("Arcane Towers", "Menu.png or menu sounds missing. Check imported Assets.", "OK");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (!AssetDatabase.IsValidFolder("Assets/Scenes")) AssetDatabase.CreateFolder("Assets", "Scenes");
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(MenuPath) != null &&
            !EditorUtility.DisplayDialog("Arcane Towers", "Replace existing MainMenu scene?", "Replace", "Cancel")) return;

        var importer = AssetImporter.GetAtPath(BackgroundPath) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Default;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.maxTextureSize = 2048;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.SaveAndReimport();
            texture = AssetDatabase.LoadAssetAtPath<Texture2D>(BackgroundPath);
        }

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var camera = new GameObject("Main Camera").AddComponent<Camera>();
        camera.tag = "MainCamera";
        camera.transform.position = new Vector3(0, 0, -10);
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = Color.black;
        camera.orthographic = true;
        camera.gameObject.AddComponent<AudioListener>();

        var menu = new GameObject("Main Menu Controller").AddComponent<ArcaneMainMenu>();
        menu.background = texture;
        menu.arenaPath = "";
        menu.hoverSound = clips[0];
        menu.clickSound = clips[1];
        menu.bambooSound = clips[2];
        menu.waterfallSound = clips[3];
        menu.windSound = clips[4];
        if (!EditorSceneManager.SaveScene(scene, MenuPath)) return;
        var scenes = new List<EditorBuildSettingsScene> { new EditorBuildSettingsScene(MenuPath, true) };
        scenes.AddRange(EditorBuildSettings.scenes.Where(item => item.path != MenuPath));
        EditorBuildSettings.scenes = scenes.ToArray();
        Selection.activeGameObject = menu.gameObject;
        Debug.Log("Arcane Towers: MainMenu created. Press Play to test.");
        EditorUtility.DisplayDialog("Arcane Towers", "MainMenu created. All five sounds connected. Press Play to test. Battle arena is not connected yet.", "OK");
    }
}
