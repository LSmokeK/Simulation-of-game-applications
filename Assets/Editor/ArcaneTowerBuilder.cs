using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

public static class ArcaneTowerBuilder
{
    const string ScenePath = "Assets/Scenes/BattleArena.unity";
    const string ArtPath = "Assets/Sprites/ArcaneTowers/Buildings/";
    [MenuItem("Arcane Towers/3. Add Six Towers")]
    public static void Build()
    {
        if (EditorApplication.isPlaying) { EditorUtility.DisplayDialog("Towers", "Stop Play first.", "OK"); return; }
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) == null) { EditorUtility.DisplayDialog("Towers", "BattleArena scene not found. Complete step 2 first.", "OK"); return; }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        var background = GameObject.Find("Static Arena Background");
        if (background == null || background.GetComponent<SpriteRenderer>() == null) { EditorUtility.DisplayDialog("Towers", "Static Arena Background not found.", "OK"); return; }
        var bounds = background.GetComponent<SpriteRenderer>().bounds;
        var redMain = Load("RedMain"); var redSide = Load("RedSide");
        var blueMain = Load("BlueMain"); var blueSide = Load("BlueSide");
        if (!redMain || !redSide || !blueMain || !blueSide) { EditorUtility.DisplayDialog("Towers", "Tower sprites missing.", "OK"); return; }
        var old = GameObject.Find("Arcane Six Towers");
        if (old != null) Object.DestroyImmediate(old);
        var root = new GameObject("Arcane Six Towers");
        var mat = background.GetComponent<SpriteRenderer>().sharedMaterial;
        Add(root.transform, bounds, mat, redMain, "Enemy Main - Kitsune", 0.5f,0.265f,0.19f, 10);
        Add(root.transform, bounds, mat, redSide, "Enemy Left", 0.322f,0.33f,0.145f, 11);
        Add(root.transform, bounds, mat, redSide, "Enemy Right", 0.678f,0.33f,0.145f, 12);
        Add(root.transform, bounds, mat, blueSide, "Player Left", 0.315f,0.77f,0.145f, 13);
        Add(root.transform, bounds, mat, blueSide, "Player Right", 0.685f,0.77f,0.145f, 14);
        Add(root.transform, bounds, mat, blueMain, "Player Main - Dragon", 0.5f,0.94f,0.23f, 15);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Selection.activeGameObject = root;
        EditorUtility.DisplayDialog("Towers", "Six towers added. No combat or animations. Main menu and background unchanged.", "OK");
    }
    static Sprite Load(string name)
    {
        string path = ArtPath + name + ".png";
        var imp = AssetImporter.GetAtPath(path) as TextureImporter;
        if (imp == null) return null;
        imp.textureType = TextureImporterType.Sprite; imp.spriteImportMode = SpriteImportMode.Single;
        imp.spritePixelsPerUnit = 100; imp.mipmapEnabled = false; imp.alphaIsTransparency = true;
        imp.textureCompression = TextureImporterCompression.Uncompressed; imp.filterMode = FilterMode.Bilinear;
        imp.maxTextureSize = 2048; imp.npotScale = TextureImporterNPOTScale.None;
        imp.SaveAndReimport(); return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
    static void Add(Transform parent, Bounds b, Material mat, Sprite sprite, string name, float x, float y, float height, int order)
    {
        var go = new GameObject(name); go.transform.SetParent(parent, false);
        var r = go.AddComponent<SpriteRenderer>(); r.sprite = sprite; r.sortingOrder = order;
        if (mat != null) r.sharedMaterial = mat;
        float scale = b.size.y * height / sprite.bounds.size.y;
        go.transform.localScale = new Vector3(scale, scale, 1);
        go.transform.position = new Vector3(b.min.x + b.size.x*x - sprite.bounds.center.x*scale, b.max.y - b.size.y*y - sprite.bounds.min.y*scale, 0);
    }
}
