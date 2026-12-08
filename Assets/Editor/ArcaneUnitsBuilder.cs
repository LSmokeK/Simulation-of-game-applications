using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

public static class ArcaneUnitsBuilder
{
    const string Art = "Assets/Sprites/ArcaneUnits/";
    const string Prefabs = "Assets/Prefabs/ArcaneUnits/";
    static readonly string[] Names = {"Kitsune","Ronin","Dragon","ShadowMage","SpiritGate","Spirit"};
    static readonly string[] Ids = {"kitsune","ronin","dragon","shadowMage","spiritGate","spirit"};
    static readonly int[] HP = {450,850,1200,400,600,80};
    static readonly int[] Damage = {90,150,200,120,0,100};
    static readonly int[] Cost = {3,4,5,3,2,0};
    static readonly float[] Heights = {.075f,.085f,.105f,.085f,.105f,.02125f};
    [MenuItem("Arcane Towers/7. Create Unit Prefabs")]
    public static void Build()
    {
        if (EditorApplication.isPlaying) return;
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var sceneAsset = AssetDatabase.LoadAssetAtPath<SceneAsset>("Assets/Scenes/BattleArena.unity");
        if (!sceneAsset) { Debug.LogError("BattleArena not found"); return; }
        EditorSceneManager.OpenScene(AssetDatabase.GetAssetPath(sceneAsset),OpenSceneMode.Single);
        var bg = GameObject.Find("Static Arena Background");
        if (!bg || !bg.GetComponent<SpriteRenderer>()) { Debug.LogError("Arena background missing"); return; }
        var r = bg.GetComponent<SpriteRenderer>();
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs")) AssetDatabase.CreateFolder("Assets","Prefabs");
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs/ArcaneUnits")) AssetDatabase.CreateFolder("Assets/Prefabs","ArcaneUnits");
        var sprites = new Sprite[6];
        for(int i=0;i<6;i++) {
            var path=Art+Names[i]+".png";
            var imp=AssetImporter.GetAtPath(path) as TextureImporter;
            if(!imp) { Debug.LogError("Missing "+path); return; }
            imp.textureType=TextureImporterType.Sprite; imp.spriteImportMode=SpriteImportMode.Single;
            imp.spritePixelsPerUnit=100; imp.alphaIsTransparency=true; imp.mipmapEnabled=false;
            imp.textureCompression=TextureImporterCompression.Uncompressed; imp.filterMode=FilterMode.Bilinear;
            imp.npotScale=TextureImporterNPOTScale.None; imp.SaveAndReimport();
            sprites[i]=AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if(!sprites[i]) { Debug.LogError("Sprite missing "+path); return; }
        }
        GameObject spirit=null;
        for(int i=5;i>=0;i--) {
            var go=new GameObject(Names[i]);
            var visual=new GameObject("Visual"); visual.transform.SetParent(go.transform,false);
            var sr=visual.AddComponent<SpriteRenderer>(); sr.sprite=sprites[i]; sr.sharedMaterial=r.sharedMaterial; sr.sortingOrder=30;
            float scale=r.bounds.size.y*Heights[i]/sr.sprite.bounds.size.y;
            visual.transform.localScale=new Vector3(scale,scale,1);
            visual.transform.localPosition=new Vector3(-sr.sprite.bounds.center.x*scale,-sr.sprite.bounds.min.y*scale,0);
            var def=go.AddComponent<ArcaneUnitDefinition>(); def.unitId=Ids[i]; def.maxHealth=HP[i]; def.attackDamage=Damage[i]; def.manaCost=Cost[i];
            if(i==4) {def.stationary=true; def.lifetime=30; def.spawnInterval=5; def.maxSpawns=6; def.spawnedUnit=spirit;}
            var prefab=PrefabUtility.SaveAsPrefabAsset(go,Prefabs+Names[i]+".prefab");
            if(i==5) spirit=prefab;
            Object.DestroyImmediate(go);
        }
        AssetDatabase.SaveAssets(); AssetDatabase.Refresh();
        EditorUtility.DisplayDialog("Arcane Towers","Six unit prefabs created. No automatic deployment or battle.","OK");
    }
}
