using UnityEngine;
using UnityEditor;

public static class ArcaneMotionBuilder {
    const string Prefabs="Assets/Prefabs/ArcaneUnits/";
    const string Art="Assets/Sprites/ArcaneUnitFrames/";
    static readonly string[] Names={"Kitsune","Ronin","Dragon","ShadowMage","SpiritGate","Spirit"};
    static readonly float[] Heights={86f,117f,101f,118f,101f,73f};
    [MenuItem("Arcane Towers/8. Add Unit Animations")]
    static void Build(){
        if(EditorApplication.isPlaying) {Debug.LogWarning("Stop Play first.");return;}
        foreach(var n in Names) {
            var p=AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs+n+".prefab");
            if(!p || !p.transform.Find("Visual") || !p.transform.Find("Visual").GetComponent<SpriteRenderer>()) {Debug.LogError("Missing prefab or Visual: "+n);return;}
            for(int f=0;f<16;f++) if(!(AssetImporter.GetAtPath(Art+n+"/"+f.ToString("00")+".png") is TextureImporter)) {Debug.LogError("Missing animation frame: "+n+" "+f);return;}
        }
        for(int i=0;i<Names.Length;i++) {
            string n=Names[i]; var frames=new Sprite[16];
            for(int f=0;f<16;f++) {
                string path=Art+n+"/"+f.ToString("00")+".png";
                var imp=(TextureImporter)AssetImporter.GetAtPath(path);
                imp.textureType=TextureImporterType.Sprite; imp.spriteImportMode=SpriteImportMode.Single;
                imp.spritePixelsPerUnit=100; imp.alphaIsTransparency=true; imp.mipmapEnabled=false;
                imp.textureCompression=TextureImporterCompression.Uncompressed;
                imp.filterMode=FilterMode.Bilinear; imp.npotScale=TextureImporterNPOTScale.None;
                var settings=new TextureImporterSettings(); imp.ReadTextureSettings(settings);
                settings.spriteAlignment=(int)SpriteAlignment.BottomCenter; settings.spriteMeshType=SpriteMeshType.FullRect;
                imp.SetTextureSettings(settings); imp.SaveAndReimport();
                frames[f]=AssetDatabase.LoadAssetAtPath<Sprite>(path);
                if(!frames[f]) {Debug.LogError("Cannot import sprite: "+path);return;}
            }
            string pp=Prefabs+n+".prefab"; var root=PrefabUtility.LoadPrefabContents(pp);
            try {
                var m=root.GetComponent<ArcaneUnitMotion>(); if(!m)m=root.AddComponent<ArcaneUnitMotion>();
                m.visual=root.transform.Find("Visual"); m.frames=frames; m.idleHeightPixels=Heights[i];
                m.pose=ArcaneUnitMotion.Pose.Idle; m.preview=false;
                PrefabUtility.SaveAsPrefabAsset(root,pp);
            } finally {PrefabUtility.UnloadPrefabContents(root);}
        }
        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("Arcane Towers","96 animation frames installed. Enter Play, then use 8. Preview Unit Animations.","OK");
    }
    [MenuItem("Arcane Towers/8. Preview Unit Animations")]
    static void Preview(){
        if(!EditorApplication.isPlaying){EditorUtility.DisplayDialog("Arcane Towers","Open BattleArena and press Play first.","OK");return;}
        var bg=GameObject.Find("Static Arena Background"); if(!bg || !bg.GetComponent<SpriteRenderer>()){Debug.LogError("Arena missing");return;}
        foreach(var n in Names){var p=AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs+n+".prefab"); var m=p?p.GetComponent<ArcaneUnitMotion>():null; if(!m || m.frames==null || m.frames.Length!=16){Debug.LogError("Run 8. Add Unit Animations first: "+n);return;}}
        var old=GameObject.Find("Arcane Motion Preview"); if(old){old.SetActive(false); Object.Destroy(old);}
        var group=new GameObject("Arcane Motion Preview"); var b=bg.GetComponent<SpriteRenderer>().bounds;
        for(int i=0;i<Names.Length;i++){
            var p=AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs+Names[i]+".prefab");
            var go=Object.Instantiate(p,group.transform);go.transform.position=new Vector3(b.min.x+b.size.x*(.30f+i*.075f),b.min.y+b.size.y*.38f,0);
            go.GetComponent<ArcaneUnitMotion>().preview=true;
        }
    }
}
