using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class ArcaneDeploymentBuilder
{
    [MenuItem("Arcane Towers/9. Add Unit Deployment")]
    public static void Build() {
        if(EditorApplication.isPlaying){EditorUtility.DisplayDialog("Arcane Towers","Stop Play first.","OK");return;}
        const string path="Assets/Scenes/BattleArena.unity";
        if(!AssetDatabase.LoadAssetAtPath<SceneAsset>(path)){Debug.LogError("BattleArena missing.");return;}
        string[] names={"Kitsune","Ronin","Dragon","ShadowMage","SpiritGate"};
        var prefabs=new GameObject[names.Length];
        for(int i=0;i<names.Length;i++){
            prefabs[i]=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/ArcaneUnits/"+names[i]+".prefab");
            if(!prefabs[i] || !prefabs[i].GetComponent<ArcaneUnitDefinition>() || !prefabs[i].GetComponent<ArcaneUnitMotion>()){Debug.LogError("Complete steps 7 and 8 for "+names[i]);return;}
        }
        if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
        var scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);
        var bg=GameObject.Find("Static Arena Background");
        var cards=GameObject.Find("Arcane Cards and Mana");
        var towers=GameObject.Find("Arcane Six Towers");
        var cam=Camera.main;
        if(!bg || !bg.GetComponent<SpriteRenderer>() || !cards || !cards.GetComponent<ArcaneBattleCards>() || !towers || !cam){Debug.LogError("Arena, camera, towers or cards missing. Complete previous steps.");return;}
        var root=GameObject.Find("Arcane Deployment");
        if(!root)root=new GameObject("Arcane Deployment");
        var d=root.GetComponent<ArcaneDeployment>();if(!d)d=root.AddComponent<ArcaneDeployment>();
        d.deck=cards.GetComponent<ArcaneBattleCards>();d.arena=bg.GetComponent<SpriteRenderer>();d.battleCamera=cam;d.prefabs=prefabs;d.towers=towers.transform;
        EditorUtility.SetDirty(d);EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
        EditorUtility.DisplayDialog("Arcane Towers","Deployment installed. Press Play, then START BATTLE. Choose a card and click the lower courtyard. No enemy AI yet.","OK");
    }
}
