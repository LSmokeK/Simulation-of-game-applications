using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

[DisallowMultipleComponent]
public sealed class ArcaneCombat : MonoBehaviour
{
    public ArcaneDeployment deployment;
    public GameObject spiritPrefab;
    [Header("Enemy AI")]
    public bool enemyAIEnabled;
    [SerializeField, Range(0f,10f)] float enemyMana = 5f;
    public float EnemyMana => enemyMana;
    public int EnemyDeployments { get; private set; }
    float aiDelay = 3f;
    bool aiStarted;
    int lastLane = -1;
    int lastCard = -1;

    // All coordinates refer to the existing arena, not the screen resolution.
    bool EnemySpotFree(Vector2 point) {
        foreach(var t in towers) {
            if(!t.hp || t.hp.IsDestroyed || !t.art) continue;
            var b=t.art.bounds;
            if(Mathf.Abs(point.x-b.center.x)<b.extents.x+H*.025f &&
               point.y>=b.min.y-H*.035f && point.y<=b.min.y+b.size.y*.40f+H*.025f) return false;
        }
        foreach(var u in units) if(!u.dead && u.go && Vector2.Distance(point,u.go.transform.position)<H*.065f) return false;
        return true;
    }
    bool FindEnemySpot(int lane, bool gate, out Vector2 point) {
        float[] xs=lane==0?new[]{.38f,.42f,.33f,.44f}:new[]{.62f,.58f,.67f,.56f};
        float[] ys=gate?new[]{.29f,.32f,.35f}:new[]{.39f,.36f,.33f,.30f};
        foreach(float y in ys) foreach(float x in xs) {
            point=Map(x,y); if(EnemySpotFree(point)) return true;
        }
        point=Vector2.zero;return false;
    }
    void TickEnemyAI(float dt) {
        if(!enemyAIEnabled || dt<=0 || towers.Count!=6 || deployment.prefabs==null) return;
        if(!aiStarted) { aiStarted=true; enemyMana=5f; aiDelay=3f; }
        enemyMana=Mathf.Min(10f,enemyMana+dt*ManaMultiplier);
        aiDelay-=dt;if(aiDelay>0)return;
        aiDelay=.65f;
        float leftThreat=0,rightThreat=0;
        int own=0,gates=0;
        foreach(var u in units) {
            if(u.dead || !u.go)continue;
            if(u.enemy) {own++;if(u.def.stationary)gates++;continue;}
            float y=Y(u.go.transform.position);
            if(y>.65f)continue;
            float threat=(y<.46f?2f:1f)*Mathf.Max(1f,u.hp/400f);
            if(X(u.go.transform.position)<.5f)leftThreat+=threat;else rightThreat+=threat;
        }
        if(own>=16)return;
        bool defend=leftThreat+rightThreat>0;
        int lane=defend && Mathf.Abs(leftThreat-rightThreat)>.1f?(leftThreat>rightThreat?0:1):lastLane==0?1:0;
        // Prefer durable defenders and ranged support against approaching troops.
        float[] weights=defend?new[]{1.5f,4f,2.5f,4f,.2f}:new[]{3f,3f,3f,2.5f,1.5f};
        int count=Mathf.Min(5,deployment.prefabs.Length);
        // Save mana for a more substantial deployment when there is no immediate threat.
        if(!defend && enemyMana<4f)return;
        for(int attempt=0;attempt<count;attempt++) {
            float total=0;
            for(int i=0;i<count;i++) {
                var prefab=deployment.prefabs[i];
                var def=prefab?prefab.GetComponent<ArcaneUnitDefinition>():null;
                if(!def || def.manaCost<=0 || def.manaCost>enemyMana || (def.stationary && gates>=1)) weights[i]=0;
                else if(i==lastCard && attempt==0)weights[i]*=.45f;
                total+=weights[i];
            }
            if(total<=0)return;
            float roll=Random.Range(0f,total);int selected=-1;
            for(int i=0;i<count;i++) {if(weights[i]<=0)continue;selected=i;roll-=weights[i];if(roll<=0)break;}
            if(selected<0)return;
            var choice=deployment.prefabs[selected].GetComponent<ArcaneUnitDefinition>();
            Vector2 spot;
            if(!FindEnemySpot(lane,choice.stationary,out spot)) {
                if(!FindEnemySpot(1-lane,choice.stationary,out spot)){weights[selected]=0;continue;}
                lane=1-lane;
            }
            if(SpawnEnemy(selected,spot)) {
                enemyMana=Mathf.Max(0f,enemyMana-choice.manaCost);
                EnemyDeployments++;lastLane=lane;lastCard=selected;
                aiDelay=defend?Random.Range(2.5f,3.8f):Random.Range(3.5f,5f);
            }
            return;
        }
    }

    sealed class Unit {
        public GameObject go; public ArcaneUnitDefinition def; public ArcaneUnitMotion motion;
        public SpriteRenderer art; public bool enemy, dead; public int hp, spawned;
        public float cooldown, age, nextSpawn, attackPose, deathTime;
        public float lane, exitY; public bool routed; public int routeStage;
    }
    sealed class Tower {
        public ArcaneTowerHealth hp; public SpriteRenderer art; public bool enemy;
        public Vector2 foot; public float cooldown;
    }
    readonly List<Unit> units = new List<Unit>();
    readonly List<Tower> towers = new List<Tower>();
    readonly Dictionary<GameObject,Unit> known = new Dictionary<GameObject,Unit>();
    Transform playerGroup, enemyGroup;
    Texture2D white;
    public bool BattleFinished { get; private set; }
    public float RemainingTime { get; private set; } = 180f;
    public bool IsPaused { get; private set; }
    public float ManaMultiplier => RemainingTime <= 30f ? 2f : 1f;
    bool pauseSettings;
    string resultTitle;
    Color resultColor;
    float resultAt;
    bool returningToMenu;
    bool CheckBattleEnd() {
        if(BattleFinished) return true;
        bool playerLost=false, enemyLost=false;
        foreach(var t in towers) {
            if(!t.hp || t.hp.MaxHealth<3000 || !t.hp.IsDestroyed) continue;
            if(t.enemy) enemyLost=true; else playerLost=true;
        }
        if(!playerLost && !enemyLost) return false;
        FinishBattle(playerLost && enemyLost?"DRAW":playerLost?"DEFEAT":"VICTORY");
        return true;
    }
    void FinishBattle(string result) {
        if(BattleFinished) return;
        BattleFinished=true;
        resultTitle=result;
        resultColor=result=="DRAW"?new Color(1f,.8f,.4f):result=="DEFEAT"?new Color(1f,.35f,.32f):new Color(.5f,.85f,1f);
        string key="ArcaneStats_"+result;
        PlayerPrefs.SetInt(key,PlayerPrefs.GetInt(key,0)+1);
        PlayerPrefs.Save();
        resultAt=Time.unscaledTime+.45f;
        deployment.deck.EndBattle();
        foreach(var u in units) if(u.go && !u.dead) Pose(u,ArcaneUnitMotion.Pose.Idle);
    }
    void FinishOnTime() {
        int playerDestroyed=0, enemyDestroyed=0, playerHP=0, enemyHP=0;
        foreach(var t in towers) {
            if(!t.hp) continue;
            if(t.enemy) {enemyHP+=t.hp.CurrentHealth; if(t.hp.IsDestroyed) enemyDestroyed++;}
            else {playerHP+=t.hp.CurrentHealth; if(t.hp.IsDestroyed) playerDestroyed++;}
        }
        int score=enemyDestroyed-playerDestroyed;
        if(score==0) score=playerHP-enemyHP;
        FinishBattle(score>0?"VICTORY":score<0?"DEFEAT":"DRAW");
    }
    void TogglePause() {
        IsPaused=!IsPaused; pauseSettings=false; Time.timeScale=IsPaused?0f:1f;
    }
    void DrawBattleHUD() {
        if(!deployment || !deployment.deck || !deployment.deck.BattleActive) return;
        var old=GUI.matrix; var col=GUI.color; int depth=GUI.depth;
        GUI.depth=-100;
        GUI.matrix=Matrix4x4.TRS(Vector3.zero,Quaternion.identity,new Vector3(Screen.width/1920f,Screen.height/1080f,1));
        var label=new GUIStyle(GUI.skin.label){fontSize=32,fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleCenter};
        label.normal.textColor=new Color(1f,.85f,.58f);
        var button=new GUIStyle(GUI.skin.button){fontSize=27,fontStyle=FontStyle.Bold};
        GUI.color=new Color(.73f,.46f,.18f);GUI.DrawTexture(new Rect(1580,25,220,64),Texture2D.whiteTexture);
        GUI.color=new Color(.065f,.035f,.055f);GUI.DrawTexture(new Rect(1583,28,214,58),Texture2D.whiteTexture);GUI.color=Color.white;
        int sec=Mathf.CeilToInt(RemainingTime);
        GUI.Label(new Rect(1580,25,220,64),string.Format("{0:00}:{1:00}",sec/60,sec%60),label);
        if(RemainingTime<=30f){label.fontSize=20;GUI.Label(new Rect(1580,90,220,34),"DOUBLE MANA",label);}
        if(!IsPaused && GUI.Button(new Rect(1810,25,80,64),"II",button)) TogglePause();
        if(IsPaused) {
            GUI.color=new Color(0,0,0,.65f);GUI.DrawTexture(new Rect(0,0,1920,1080),Texture2D.whiteTexture);
            GUI.color=new Color(.73f,.46f,.18f);GUI.DrawTexture(new Rect(650,290,620,500),Texture2D.whiteTexture);
            GUI.color=new Color(.065f,.035f,.055f);GUI.DrawTexture(new Rect(654,294,612,492),Texture2D.whiteTexture);GUI.color=Color.white;
            label.fontSize=48;GUI.Label(new Rect(650,315,620,80),pauseSettings?"SETTINGS":"PAUSED",label);
            if(pauseSettings) {
                label.fontSize=27; float volume=AudioListener.volume;
                GUI.Label(new Rect(750,425,420,50),"Volume: "+Mathf.RoundToInt(volume*100)+"%",label);
                float next=GUI.HorizontalSlider(new Rect(760,490,400,35),volume,0f,1f);
                if(next!=volume){AudioListener.volume=next;PlayerPrefs.SetFloat("ArcaneVolume",next);PlayerPrefs.Save();}
                bool full=GUI.Toggle(new Rect(800,550,340,45),Screen.fullScreen,"Fullscreen");if(full!=Screen.fullScreen)Screen.fullScreen=full;
                if(GUI.Button(new Rect(765,650,390,65),"BACK",button))pauseSettings=false;
            } else {
                if(GUI.Button(new Rect(765,420,390,75),"RESUME",button))TogglePause();
                if(GUI.Button(new Rect(765,520,390,75),"SETTINGS",button))pauseSettings=true;
                if(GUI.Button(new Rect(765,620,390,75),"BACK TO MENU",button)){
                    if(Application.CanStreamedLevelBeLoaded("Assets/Scenes/MainMenu.unity")){Time.timeScale=1f;IsPaused=false;SceneManager.LoadScene("Assets/Scenes/MainMenu.unity");}
                }
            }
        }
        GUI.matrix=old;GUI.color=col;GUI.depth=depth;
    }
    void OnGUI() {
        if(!BattleFinished){
            if(deployment && deployment.deck && deployment.deck.BattleActive && Event.current.type==EventType.KeyDown && Event.current.keyCode==KeyCode.Escape){TogglePause();Event.current.Use();}
            DrawBattleHUD();return;
        }
        if(Time.unscaledTime<resultAt) return;
        if(!white) {white=new Texture2D(1,1);white.SetPixel(0,0,Color.white);white.Apply();}
        var old=GUI.matrix; var color=GUI.color; int depth=GUI.depth;
        GUI.depth=-100;
        GUI.matrix=Matrix4x4.TRS(Vector3.zero,Quaternion.identity,new Vector3(Screen.width/1920f,Screen.height/1080f,1));
        GUI.color=new Color(0,0,0,.58f);GUI.DrawTexture(new Rect(0,0,1920,1080),white);
        GUI.color=new Color(.78f,.53f,.22f);GUI.DrawTexture(new Rect(650,345,620,390),white);
        GUI.color=new Color(.055f,.035f,.065f,.98f);GUI.DrawTexture(new Rect(654,349,612,382),white);
        GUI.color=Color.white;
        var title=new GUIStyle(GUI.skin.label){fontSize=64,fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleCenter};title.normal.textColor=resultColor;
        GUI.Label(new Rect(650,414,620,105),resultTitle,title);
        var subtitle=new GUIStyle(GUI.skin.label){fontSize=24,alignment=TextAnchor.MiddleCenter};subtitle.normal.textColor=new Color(1,.85f,.6f);
        GUI.Label(new Rect(650,530,620,54),"Battle finished",subtitle);
        var button=new GUIStyle(GUI.skin.button){fontSize=28,fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleCenter};
        button.normal.textColor=button.hover.textColor=button.active.textColor=new Color(1f,.87f,.6f);
        Rect back=new Rect(765,610,390,76);
        GUI.color=new Color(.78f,.53f,.22f); GUI.DrawTexture(back,white);
        GUI.color=new Color(.13f,.075f,.10f); GUI.DrawTexture(new Rect(769,614,382,68),white);
        GUI.color=Color.white;
        if(GUI.Button(back,"BACK TO MENU",button) && !returningToMenu) {
            const string menuPath="Assets/Scenes/MainMenu.unity";
            if(Application.CanStreamedLevelBeLoaded(menuPath)) {
                returningToMenu=true; Time.timeScale=1f; SceneManager.LoadScene(menuPath);
            } else Debug.LogError("MainMenu is not registered. Run Arcane Towers > 11. Connect Main Menu and Battle.");
        }
        GUI.matrix=old;GUI.color=color;GUI.depth=depth;
    }
    Bounds B => deployment.arena.bounds;
    float H => B.size.y;
    Vector2 Map(float x,float y) => new Vector2(B.min.x+B.size.x*x,B.max.y-H*y);
    float Y(Vector2 p) => (B.max.y-p.y)/H;
    float X(Vector2 p) => (p.x-B.min.x)/B.size.x;
    void Awake() { if(!deployment) deployment=GetComponent<ArcaneDeployment>(); }
    void EnsureReady() {
        if(!deployment) deployment=GetComponent<ArcaneDeployment>();
        if(!deployment || !deployment.arena) return;
        if(!deployment.towers) { var root=GameObject.Find("Arcane Six Towers"); if(root) deployment.towers=root.transform; }
        if(towers.Count==0 && deployment.towers) {
            foreach(Transform t in deployment.towers) {
                var hp=t.GetComponent<ArcaneTowerHealth>(); var sr=t.GetComponent<SpriteRenderer>();
                if(hp && sr) towers.Add(new Tower{hp=hp,art=sr,enemy=t.name.StartsWith("Enemy") || Y(sr.bounds.center)<.5f,foot=new Vector2(sr.bounds.center.x,sr.bounds.min.y)});
            }
        }
        if(!enemyGroup) { enemyGroup=new GameObject("Deployed Enemy Units").transform; enemyGroup.SetParent(transform,false); }
        if(!playerGroup) playerGroup=deployment.transform.Find("Deployed Player Units");
    }
    public void RegisterPlayer(GameObject go) { EnsureReady(); Register(go,false); }
    Unit Register(GameObject go,bool enemy) {
        if(known.TryGetValue(go,out var old)) return old;
        var d=go.GetComponent<ArcaneUnitDefinition>(); if(!d) return null;
        var m=go.GetComponent<ArcaneUnitMotion>(); if(m){m.preview=false;m.SetPose(ArcaneUnitMotion.Pose.Idle);}
        var u=new Unit{go=go,def=d,motion=m,art=go.GetComponentInChildren<SpriteRenderer>(),enemy=enemy,hp=d.maxHealth,nextSpawn=Mathf.Max(.1f,d.spawnInterval)};
        known.Add(go,u); units.Add(u); return u;
    }
    public bool SpawnEnemy(int index,Vector2 position) {
        EnsureReady();
        if(IsPaused || BattleFinished || !Application.isPlaying || !deployment || !deployment.deck || !deployment.deck.BattleActive || !enemyGroup || index<0 || index>=deployment.prefabs.Length || !deployment.prefabs[index]) return false;
        var p=Instantiate(deployment.prefabs[index],new Vector3(position.x,position.y,0),Quaternion.identity,enemyGroup); Register(p,true); return true;
    }
    [ContextMenu("TEST / Spawn enemy Ronin (Play mode)")]
    void TestEnemy() { if(Application.isPlaying && deployment && deployment.arena) SpawnEnemy(1,Map(.40f,.36f)); }
    [ContextMenu("TEST / Spawn enemy Dragon (Play mode)")]
    void TestDragon() { if(Application.isPlaying && deployment && deployment.arena) SpawnEnemy(2,Map(.60f,.36f)); }
    void Update() {
        EnsureReady();
        if(BattleFinished || !deployment || !deployment.deck || !deployment.arena || !deployment.deck.BattleActive) return;
        if(CheckBattleEnd()) return;
        if(IsPaused) return;
        if(towers.Count==6) {
            RemainingTime=Mathf.Max(0f,RemainingTime-Time.deltaTime);
            if(RemainingTime<=0f){FinishOnTime();return;}
        }
        if(!playerGroup) playerGroup=deployment.transform.Find("Deployed Player Units");
        if(playerGroup) foreach(Transform t in playerGroup) Register(t.gameObject,false);
        float dt=Time.deltaTime;
        for(int i=units.Count-1;i>=0;i--) {
            var u=units[i];
            if(!u.go || (u.dead && (u.deathTime+=dt)>=.85f)) {
                if(!ReferenceEquals(u.go,null)) known.Remove(u.go); if(u.go) Destroy(u.go); units.RemoveAt(i);
            }
        }
        int count=units.Count;
        for(int i=0;i<count;i++) {
            if(!units[i].dead && units[i].go) Tick(units[i],dt);
            if(CheckBattleEnd()) return;
        }
        foreach(var t in towers) TickTower(t,dt);
        if(!CheckBattleEnd()) TickEnemyAI(dt);
    }
    void Pose(Unit u,ArcaneUnitMotion.Pose p) { if(u.motion) u.motion.SetPose(p); }
    void Hurt(Unit u,int damage) {
        if(u.dead) return; u.hp=Mathf.Max(0,u.hp-damage); if(u.hp==0) Die(u);
    }
    void Die(Unit u) { if(u.dead)return;u.dead=true;u.deathTime=0;Pose(u,ArcaneUnitMotion.Pose.Death); }
    void Tick(Unit u,float dt) {
        u.age+=dt; u.cooldown-=dt; u.attackPose-=dt;
        if(u.def.stationary) {
            if(u.def.spawnInterval>0 && u.age>=u.nextSpawn && u.spawned<u.def.maxSpawns) {
                var prefab=u.def.spawnedUnit?u.def.spawnedUnit:spiritPrefab;
                if(prefab) {
                    Vector3 p=u.go.transform.position+Vector3.up*(u.enemy?-1:1)*H*.045f;
                    var child=Instantiate(prefab,p,Quaternion.identity,u.enemy?enemyGroup:playerGroup);
                    Register(child,u.enemy); u.spawned++; u.attackPose=.5f;
                }
                u.nextSpawn+=u.def.spawnInterval;
            }
            if(u.def.lifetime>0 && u.age>=u.def.lifetime){Die(u);return;}
            Pose(u,u.attackPose>0?ArcaneUnitMotion.Pose.Attack:ArcaneUnitMotion.Pose.Idle); return;
        }
        Vector2 p0=u.go.transform.position;
        Unit target=null; Tower tower=null; float best=float.PositiveInfinity;
        foreach(var v in units) if(v!=u && !v.dead && v.go && v.enemy!=u.enemy) {
            float d=Vector2.Distance(p0,v.go.transform.position); if(d<best && d<H*.24f){best=d;target=v;}
        }
        if(target==null) foreach(var t in towers) if(t.hp && !t.hp.IsDestroyed && t.enemy!=u.enemy) {
            float d=Vector2.Distance(p0,t.foot); if(d<best){best=d;tower=t;}
        }
        if(target==null && tower==null){Pose(u,ArcaneUnitMotion.Pose.Idle);return;}
        Vector2 goal=target!=null?(Vector2)target.go.transform.position:tower.foot;
        string id=u.def.unitId;
        bool spirit=id=="spirit", ranged=id=="dragon" || id=="shadowMage";
        float range=H*(spirit?.025f:ranged?.12f:.055f);
        // Lock the bridge route until the unit reaches the opposite bank.
        float py=Y(p0), gy=Y(goal);
        if(!u.routed && ((py>=.57f && gy<=.46f)||(py<=.46f && gy>=.57f)||(py>.46f && py<.57f))) {
            u.lane=X(p0)<.5f?.322f:.678f;
            u.exitY=gy<py?.43f:.61f;
            u.routeStage=0; u.routed=true;
        }
        if(u.routed) {
            float near=u.exitY<.5f?.61f:.43f;
            Vector2 waypoint=Map(u.lane,u.routeStage==0?near:u.exitY);
            Move(u,p0,waypoint,dt);
            if(Vector2.Distance(u.go.transform.position,waypoint)<H*.002f) {
                if(u.routeStage==0) u.routeStage=1; else u.routed=false;
            }
            return;
        }
        if(Vector2.Distance(p0,goal)<=range) {
            Face(u,goal.x-p0.x); Pose(u,ArcaneUnitMotion.Pose.Attack);
            if(u.cooldown<=0) {
                u.cooldown=id=="ronin"?1.05f:id=="dragon"?1.5f:1f;
                if(target!=null) Hurt(target,u.def.attackDamage); else tower.hp.TakeDamage(u.def.attackDamage);
                if(spirit) Die(u);
            }
        } else Move(u,p0,goal,dt);
    }
    void Face(Unit u,float dx) { if(u.art && Mathf.Abs(dx)>.015f) u.art.flipX=dx<0; }
    void Move(Unit u,Vector2 p,Vector2 goal,float dt) {
        string id=u.def.unitId; float speed=H*(id=="spirit"?.24f:id=="kitsune"?.16f:id=="dragon"?.105f:.12f);
        Vector2 next=Vector2.MoveTowards(p,goal,speed*dt); Face(u,next.x-p.x);
        u.go.transform.position=new Vector3(next.x,next.y,u.go.transform.position.z); Pose(u,ArcaneUnitMotion.Pose.Walk);
    }
    void TickTower(Tower t,float dt) {
        if(!t.hp || t.hp.IsDestroyed) return;
        t.cooldown-=dt; if(t.cooldown>0)return;
        Unit target=null; float best=H*.19f;
        foreach(var u in units) if(!u.dead && u.go && u.enemy!=t.enemy) {
            float d=Vector2.Distance(t.foot,u.go.transform.position); if(d<best){best=d;target=u;}
        }
        if(target!=null){t.cooldown=1.15f;Hurt(target,t.hp.MaxHealth>=3000?105:75);}
    }
    void OnDestroy(){if(IsPaused) Time.timeScale=1f;if(white)Destroy(white);}
}
