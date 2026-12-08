using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class ArcaneEnemyAIBuilder {
    [MenuItem("Arcane Towers/12. Add Enemy AI")]
    public static void Build() {
        if(EditorApplication.isPlaying) {EditorUtility.DisplayDialog("Arcane Towers","Stop Play first.","OK");return;}
        const string path="Assets/Scenes/BattleArena.unity";
        if(!AssetDatabase.LoadAssetAtPath<SceneAsset>(path)){Debug.LogError("BattleArena missing.");return;}
        if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
        var scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);
        var root=GameObject.Find("Arcane Deployment");
        var d=root?root.GetComponent<ArcaneDeployment>():null;
        var c=root?root.GetComponent<ArcaneCombat>():null;
        if(!d || !c || !d.deck || !d.arena || !d.towers || !d.battleCamera || !c.spiritPrefab || d.prefabs==null || d.prefabs.Length!=5){Debug.LogError("Complete steps 9-11 first: deployment/combat references missing.");return;}
        int towers=0;foreach(Transform t in d.towers)if(t.GetComponent<ArcaneTowerHealth>() && t.GetComponent<SpriteRenderer>())towers++;
        if(towers!=6){Debug.LogError("Six towers with health required.");return;}
        foreach(var prefab in d.prefabs)if(!prefab || !prefab.GetComponent<ArcaneUnitDefinition>() || !prefab.GetComponent<ArcaneUnitMotion>()){Debug.LogError("Unit prefab or animation missing.");return;}
        Undo.RecordObject(c,"Enable Enemy AI");c.deployment=d;c.enemyAIEnabled=true;c.enabled=true;
        EditorUtility.SetDirty(c);EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);Selection.activeGameObject=root;
        EditorUtility.DisplayDialog("Arcane Towers","Enemy AI enabled. Start Battle to activate enemy mana and deployment.","OK");
    }
}
