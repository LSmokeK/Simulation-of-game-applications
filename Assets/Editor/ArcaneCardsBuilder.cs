using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
public static class ArcaneCardsBuilder {
 [MenuItem("Arcane Towers/6. Add Cards and Mana")]
 static void Build(){
  if(EditorApplication.isPlaying)return;
  const string path="Assets/Scenes/BattleArena.unity";
  if(!AssetDatabase.LoadAssetAtPath<SceneAsset>(path)){EditorUtility.DisplayDialog("Cards","BattleArena not found.","OK");return;}
  string[] names={"Kitsune","Ronin","Dragon","ShadowMage","SpiritGate"};
  var textures=new Texture2D[5];
  for(int i=0;i<5;i++){string p="Assets/Sprites/ArcaneCards/"+names[i]+".png"; var imp=AssetImporter.GetAtPath(p) as TextureImporter; if(!imp){EditorUtility.DisplayDialog("Cards","Missing "+p,"OK");return;} imp.textureType=TextureImporterType.Default; imp.mipmapEnabled=false; imp.npotScale=TextureImporterNPOTScale.None; imp.textureCompression=TextureImporterCompression.Uncompressed; imp.SaveAndReimport(); textures[i]=AssetDatabase.LoadAssetAtPath<Texture2D>(p);}
  if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
  var scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);
  var old=GameObject.Find("Arcane Cards and Mana"); if(old)Object.DestroyImmediate(old);
  var go=new GameObject("Arcane Cards and Mana"); go.AddComponent<ArcaneBattleCards>().cards=textures;
  EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene); EditorUtility.DisplayDialog("Cards","Cards and mana ready. No automatic combat.","OK");
 }
}
