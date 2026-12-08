using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
public static class ArcaneCollapseBuilder {
    [MenuItem("Arcane Towers/5. Add Tower Destruction")]
    static void Build() {
        if(EditorApplication.isPlaying) return;
        const string path="Assets/Scenes/BattleArena.unity";
        if(!AssetDatabase.LoadAssetAtPath<SceneAsset>(path)) return;
        if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);
        var root=GameObject.Find("Arcane Six Towers");
        if(!root || root.transform.childCount!=6) { EditorUtility.DisplayDialog("Destruction","Complete step 3 first.","OK");return; }
        foreach(Transform tower in root.transform) if(!tower.GetComponent<ArcaneTowerHealth>()) { EditorUtility.DisplayDialog("Destruction","Complete step 4 first.","OK");return; }
        var sprites=new Sprite[6]; int n=0;
        foreach(Transform tower in root.transform) {
            string name=(tower.name.StartsWith("Enemy")?"Red":"Blue")+(tower.name.Contains("Main")?"Main":"Side")+"Ruins";
            string art="Assets/Sprites/ArcaneTowers/Ruins/"+name+".png";
            var imp=AssetImporter.GetAtPath(art) as TextureImporter;
            if(!imp) { EditorUtility.DisplayDialog("Destruction","Missing "+art,"OK");return; }
            imp.textureType=TextureImporterType.Sprite;imp.spriteImportMode=SpriteImportMode.Single;imp.spritePixelsPerUnit=100;imp.mipmapEnabled=false;imp.alphaIsTransparency=true;imp.textureCompression=TextureImporterCompression.Uncompressed;imp.npotScale=TextureImporterNPOTScale.None;imp.SaveAndReimport();
            sprites[n++]=AssetDatabase.LoadAssetAtPath<Sprite>(art);
        }
        n=0;
        foreach(Transform tower in root.transform) { var c=tower.GetComponent<ArcaneTowerCollapse>(); if(!c)c=Undo.AddComponent<ArcaneTowerCollapse>(tower.gameObject); Undo.RecordObject(c,"Configure tower ruins");c.Configure(sprites[n++]);EditorUtility.SetDirty(c); }
        EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
        EditorUtility.DisplayDialog("Destruction","Six towers configured. Test via component context menu in Play mode.","OK");
    }
}
