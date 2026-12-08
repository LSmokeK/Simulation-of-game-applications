using UnityEngine;

[DisallowMultipleComponent]
public sealed class ArcaneDeployment : MonoBehaviour
{
    public ArcaneBattleCards deck;
    public SpriteRenderer arena;
    public Camera battleCamera;
    public GameObject[] prefabs;
    public Transform towers;
    Transform units;
    string notice = "Press START BATTLE to enable mana and deployment.";
    float noticeUntil;
    Texture2D panel, gold;

    static Texture2D Solid(Color color) {
        var t = new Texture2D(1,1); t.SetPixel(0,0,color); t.Apply(); return t;
    }
    void Awake() {
        panel=Solid(new Color(.065f,.035f,.055f,.95f));
        gold=Solid(new Color(.73f,.46f,.18f));
        var group=new GameObject("Deployed Player Units");
        group.transform.SetParent(transform,false); units=group.transform;
        // Ensure combat is active even if the editor installation was skipped.
        var combat=GetComponent<ArcaneCombat>();
        if(!combat) combat=gameObject.AddComponent<ArcaneCombat>();
        combat.deployment=this; combat.enabled=true;
    }
    void OnGUI() {
        if(!deck || !arena || !battleCamera || !panel || !gold) return;
        var combatState=GetComponent<ArcaneCombat>();
        if(combatState && (combatState.BattleFinished || combatState.IsPaused)) return;
        var e=Event.current;
        // Read screen coordinates before applying the reference-resolution matrix.
        Vector2 mouse=e.mousePosition;
        var old=GUI.matrix;
        GUI.matrix=Matrix4x4.TRS(Vector3.zero,Quaternion.identity,new Vector3(Screen.width/1920f,Screen.height/1080f,1));
        var style=new GUIStyle(GUI.skin.label){fontSize=20,fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleCenter,wordWrap=true};
        style.normal.textColor=new Color(1,.88f,.63f);
        if(!deck.BattleActive) {
            Rect r=new Rect(30,30,300,64);
            GUI.DrawTexture(r,gold); GUI.DrawTexture(new Rect(33,33,294,58),panel);
            if(GUI.Button(r,"START BATTLE",style)) {deck.BeginBattle(); notice="Choose a card, then click your side of the arena.";}
        } else {
            Rect r=new Rect(30,30,390,80);
            GUI.DrawTexture(r,panel);
            string msg=Time.unscaledTime<noticeUntil?notice:deck.Selected>=0?"Place the selected unit on your side.":"Choose a card to deploy a unit.";
            GUI.Label(r,msg,style);
        }
        GUI.matrix=old;
        if(!deck.BattleActive || deck.Selected<0 || e.type!=EventType.MouseUp || e.button!=0) return;
        // Card clicks, mana display, and their labels must never deploy units.
        float sx=mouse.x/Screen.width, sy=mouse.y/Screen.height;
        if(sy>=873f/1080f && sx>=1147f/1920f) return;
        if(sy>=933f/1080f && sx<=540f/1920f) return;
        var ray=battleCamera.ScreenPointToRay(new Vector3(mouse.x,Screen.height-mouse.y,0));
        var plane=new Plane(Vector3.forward,new Vector3(0,0,arena.transform.position.z));
        if(!plane.Raycast(ray,out float distance)) return;
        Vector3 point=ray.GetPoint(distance);
        var b=arena.bounds;
        float x=(point.x-b.min.x)/b.size.x, y=(b.max.y-point.y)/b.size.y;
        // Lower stone courtyard only; excludes water, bridge, lanterns and edges.
        if(y<.60f || y>.91f || x<Mathf.Lerp(.29f,.25f,Mathf.InverseLerp(.60f,.91f,y)) || x>Mathf.Lerp(.71f,.75f,Mathf.InverseLerp(.60f,.91f,y))) {
            Feedback("Place units on the lower stone courtyard."); return;
        }
        int index=deck.Selected;
        if(prefabs==null || index>=prefabs.Length || !prefabs[index]) {Feedback("Unit prefab missing.");return;}
        if(towers) foreach(Transform tower in towers) {
            var sr=tower.GetComponent<SpriteRenderer>(); if(!sr) continue;
            var footprint=sr.bounds;
            // Keep a margin around each tower's base, without blocking its entire roof.
            if(Mathf.Abs(point.x-footprint.center.x)<footprint.extents.x+b.size.y*.025f && point.y>=footprint.min.y-b.size.y*.035f && point.y<=footprint.min.y+footprint.size.y*.40f+b.size.y*.025f) {Feedback("Cannot deploy on a tower.");return;}
        }
        foreach(Transform u in units) if(Vector2.Distance(u.position,point)<b.size.y*.045f) {Feedback("Choose a free spot.");return;}
        if(!deck.CommitDeployment(index)) {Feedback("Not enough mana.");return;}
        var go=Instantiate(prefabs[index],point,Quaternion.identity,units);
        var motion=go.GetComponent<ArcaneUnitMotion>();
        if(motion){motion.preview=false;motion.SetPose(ArcaneUnitMotion.Pose.Idle);}
        var combat=GetComponent<ArcaneCombat>(); if(combat) combat.RegisterPlayer(go);
        Feedback("Unit deployed."); e.Use();
    }
    void Feedback(string message){notice=message;noticeUntil=Time.unscaledTime+2f;}
    void OnDestroy(){if(panel)Destroy(panel);if(gold)Destroy(gold);}
}
