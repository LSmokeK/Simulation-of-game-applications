using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

public static class ArcaneArenaBuilder
{
    const string TexturePath = "Assets/Sprites/ArcaneArena/Arena.png";
    [MenuItem("Arcane Towers/2. Create Arena Environment")]
    public static void Build()
    {
        if (EditorApplication.isPlaying) return;
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var importer = AssetImporter.GetAtPath(TexturePath) as TextureImporter;
        if (importer == null) { EditorUtility.DisplayDialog("Arena", "Arena.png not found.", "OK"); return; }
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = 100;
        importer.mipmapEnabled = false;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.maxTextureSize = 4096;
        importer.npotScale = TextureImporterNPOTScale.None;
        importer.filterMode = FilterMode.Bilinear;
        importer.SaveAndReimport();
        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(TexturePath);
        if (sprite == null) return;
        const string path = "Assets/Scenes/BattleArena.unity";
        if (!AssetDatabase.IsValidFolder("Assets/Scenes")) AssetDatabase.CreateFolder("Assets", "Scenes");
        if (System.IO.File.Exists(path) && !EditorUtility.DisplayDialog("Arena", "Replace BattleArena only? Main menu is unchanged.", "Replace", "Cancel")) return;
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var camera = new GameObject("Main Camera");
        camera.tag = "MainCamera";
        camera.transform.position = new Vector3(0, 0, -10);
        var c = camera.AddComponent<Camera>();
        c.orthographic = true; c.orthographicSize = 4.5f;
        c.clearFlags = CameraClearFlags.SolidColor; c.backgroundColor = Color.black;
        camera.AddComponent<AudioListener>();
        var go = new GameObject("Static Arena Background");
        ArcaneArenaEnvironment.SetArtwork(go, sprite);
        var shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
        if (shader == null) shader = Shader.Find("Sprites/Default");
        if (shader != null)
        {
            const string matPath = "Assets/Sprites/ArcaneArena/ArenaUnlit.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (mat == null) { mat = new Material(shader); AssetDatabase.CreateAsset(mat, matPath); }
            else { mat.shader = shader; EditorUtility.SetDirty(mat); }
            go.GetComponent<SpriteRenderer>().sharedMaterial = mat;
        }
        EditorSceneManager.SaveScene(scene, path);
        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("Arena", "Static arena ready. Select Full HD (16:9) and press Play.", "OK");
    }
}
