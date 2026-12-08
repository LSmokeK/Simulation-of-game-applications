using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
public static class ArcaneCombatBuilder {
    [MenuItem("Arcane Towers/10. Add Combat System")]
    public static void Build(){
        if(EditorApplication.isPlaying){EditorUtility.DisplayDialog("Arcane Towers","Stop Play first.","OK");return;}
        if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
        const string path="Assets/Scenes/BattleArena.unity";
        if(!AssetDatabase.LoadAssetAtPath<SceneAsset>(path)){Debug.LogError("BattleArena missing.");return;}
        var scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);
        var root=GameObject.Find("Arcane Deployment");
        if(!root || !root.GetComponent<ArcaneDeployment>()){Debug.LogError("Complete step 9 first.");return;}
        var d=root.GetComponent<ArcaneDeployment>();
        if(!d.deck || !d.arena || !d.towers || !d.battleCamera){Debug.LogError("Deployment references missing.");return;}
        int count=0; foreach(Transform t in d.towers) if(t.GetComponent<ArcaneTowerHealth>())count++;
        if(count!=6){Debug.LogError("Complete step 4 for all six towers.");return;}
        var spirit=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/ArcaneUnits/Spirit.prefab");
        if(!spirit || !spirit.GetComponent<ArcaneUnitMotion>()){Debug.LogError("Spirit prefab or animation missing. Complete steps 7 and 8.");return;}
        var c=root.GetComponent<ArcaneCombat>();if(!c)c=root.AddComponent<ArcaneCombat>();c.deployment=d;c.spiritPrefab=spirit;c.enabled=true;
        EditorUtility.SetDirty(c);EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);Selection.activeGameObject=root;
        EditorUtility.DisplayDialog("Arcane Towers","Combat installed. Start Battle, deploy units. Enemy AI is disabled. Use Arcane Combat context menu to spawn test enemies.","OK");
    }
}
