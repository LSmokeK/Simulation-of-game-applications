using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class ArcaneHealthBuilder
{
    const string ScenePath = "Assets/Scenes/BattleArena.unity";
    const string Art = "Assets/Sprites/ArcaneTowers/Health/";
    [MenuItem("Arcane Towers/4. Add Tower Health")]
    static void Build()
    {
        if (EditorApplication.isPlaying) return;
        if (!AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath)) { EditorUtility.DisplayDialog("HP", "BattleArena not found.", "OK"); return; }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        var towers = GameObject.Find("Arcane Six Towers");
        var bg = GameObject.Find("Static Arena Background");
        if (!towers || towers.transform.childCount != 6 || !bg || !bg.GetComponent<SpriteRenderer>()) { EditorUtility.DisplayDialog("HP", "Complete step 3 first.", "OK"); return; }
        foreach (Transform t in towers.transform) if (!t.GetComponent<SpriteRenderer>()) return;
        var frame = Load("Frame"); var red = Load("RedFill"); var blue = Load("BlueFill");
        if (!frame || !red || !blue) { EditorUtility.DisplayDialog("HP", "HP sprites missing.", "OK"); return; }
        var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (!font) { EditorUtility.DisplayDialog("HP", "Font unavailable.", "OK"); return; }
        var bounds = bg.GetComponent<SpriteRenderer>().bounds;
        var mat = bg.GetComponent<SpriteRenderer>().sharedMaterial;
        foreach (Transform t in towers.transform) {
            var old = t.Find("HP Display"); if (old) Object.DestroyImmediate(old.gameObject);
            var health = t.GetComponent<ArcaneTowerHealth>(); if (!health) health = t.gameObject.AddComponent<ArcaneTowerHealth>();
            var b = t.GetComponent<SpriteRenderer>().bounds;
            bool main = t.name.Contains("Main"); bool enemy = t.name.StartsWith("Enemy");
            float h = bounds.size.y; float w = h * (main ? .15f : .105f);
            var display = new GameObject("HP Display"); display.transform.SetParent(t, false);
            display.transform.localScale = new Vector3(1/t.lossyScale.x, 1/t.lossyScale.y, 1);
            display.transform.position = new Vector3(b.center.x, Mathf.Min(b.max.y + h*.012f,bounds.max.y-h*.042f),0);
            var f = SpriteChild(display.transform,"Gold Frame",frame,mat,w,h*.018f, 100);
            var fill = SpriteChild(display.transform,"Health Fill",enemy?red:blue,mat,w*.92f,h*.010f,101);
            // Fill sprite is imported at one world unit width, so localScale.x is the physical width.
            var label = new GameObject("HP Number"); label.transform.SetParent(display.transform,false);
            label.transform.localPosition = new Vector3(0,h*.017f,0);
            var tm = label.AddComponent<TextMesh>(); tm.font = font; tm.anchor = TextAnchor.MiddleCenter; tm.alignment = TextAlignment.Center;
            tm.fontSize = 64; tm.characterSize = h*.0022f; tm.color = new Color(1f,.93f,.77f);
            var mr = label.GetComponent<MeshRenderer>(); mr.sharedMaterial = font.material; mr.sortingOrder = 102;
            health.Configure(main?3000:1500,fill.transform,tm); EditorUtility.SetDirty(health);
        }
        EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
        EditorUtility.DisplayDialog("HP", "Six health bars added. No combat enabled.", "OK");
    }
    static Sprite Load(string name) {
        string path = Art+name+".png"; var i = AssetImporter.GetAtPath(path) as TextureImporter; if (!i) return null;
        i.textureType=TextureImporterType.Sprite; i.spriteImportMode=SpriteImportMode.Single; i.spritePixelsPerUnit=256;
        i.mipmapEnabled=false; i.alphaIsTransparency=true; i.textureCompression=TextureImporterCompression.Uncompressed; i.npotScale=TextureImporterNPOTScale.None; i.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
    static GameObject SpriteChild(Transform parent,string name,Sprite sprite,Material mat,float w,float h,int order) {
        var go=new GameObject(name); go.transform.SetParent(parent,false); var r=go.AddComponent<SpriteRenderer>(); r.sprite=sprite; r.sortingOrder=order; if(mat)r.sharedMaterial=mat;
        go.transform.localScale=new Vector3(w/sprite.bounds.size.x,h/sprite.bounds.size.y,1); return go;
    }
}
