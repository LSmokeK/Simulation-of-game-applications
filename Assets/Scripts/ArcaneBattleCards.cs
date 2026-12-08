using UnityEngine;
using System;

public class ArcaneBattleCards : MonoBehaviour
{
    public Texture2D[] cards = new Texture2D[5];
    public readonly string[] UnitIds = { "kitsune", "ronin", "dragon", "shadowMage", "spiritGate" };
    public readonly int[] Costs = {3,4,5,3,2};
    public float Mana { get; private set; } = 5f;
    public int Selected { get; private set; } = -1;
    public bool BattleActive { get; private set; }
    public event Action<string> SelectionChanged;
    Texture2D gold, dark, purple, empty, shade, manaFrame, manaFill;
    static Texture2D Solid(Color c) { var t = new Texture2D(1,1); t.SetPixel(0,0,c); t.Apply(); return t; }
    void Awake() { manaFrame=Resources.Load<Texture2D>("ArcaneManaFrame"); manaFill=Resources.Load<Texture2D>("ArcaneManaFill"); gold=Solid(new Color(.73f,.46f,.18f)); dark=Solid(new Color(.065f,.035f,.055f,.96f)); purple=Solid(new Color(.68f,.22f,.91f)); empty=Solid(new Color(.20f,.12f,.25f)); shade=Solid(new Color(0,0,0,.52f)); }
    public void BeginBattle() { Mana=5; Selected=-1; BattleActive=true; }
    public void EndBattle() { BattleActive=false; Selected=-1; }
    ArcaneCombat combat;
    bool Paused => combat && combat.IsPaused;
    void Update() { if(!combat) combat=FindFirstObjectByType<ArcaneCombat>(); if(BattleActive && !Paused) Mana=Mathf.Min(10, Mana+Time.deltaTime*(combat?combat.ManaMultiplier:1f)); }
    public bool CommitDeployment(int index) { if(Paused || !BattleActive || index<0 || index>=Costs.Length || index!=Selected || Mana<Costs[index]) return false; Mana-=Costs[index]; Selected=-1; return true; }
    void OnGUI() {
        if(!gold || !dark) return;
        var old=GUI.matrix; GUI.matrix=Matrix4x4.TRS(Vector3.zero,Quaternion.identity,new Vector3(Screen.width/1920f,Screen.height/1080f,1));
        var style=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,fontSize=22,fontStyle=FontStyle.Bold}; style.normal.textColor=new Color(1,.88f,.63f);
        string[] names={"KITSUNE","RONIN","DRAGON","SHADOW MAGE","SPIRIT GATE"};
        float[] xs={1150,1302,1454,1606,1758};
        for(int i=0;i<5;i++) {
            Rect r=new Rect(xs[i],900,140,157);
            GUI.DrawTexture(new Rect(r.x-3,r.y-3,r.width+6,r.height+6),Selected==i?purple:gold);
            if(cards!=null && i<cards.Length && cards[i]) GUI.DrawTexture(r,cards[i],ScaleMode.StretchToFill); else GUI.DrawTexture(r,dark);
            if(Mana<Costs[i]) GUI.DrawTexture(r,shade);
            if(GUI.Button(r,GUIContent.none,GUIStyle.none) && BattleActive && !Paused && Mana>=Costs[i]) { Selected=Selected==i?-1:i; SelectionChanged?.Invoke(Selected<0?null:UnitIds[Selected]); }
            style.fontSize=15; GUI.Label(new Rect(r.x,r.y-27,r.width,25),names[i],style);
        }
        Rect p=new Rect(30,933,510,124);
        if(manaFrame) GUI.DrawTexture(p,manaFrame); else GUI.DrawTexture(p,dark);
        style.fontSize=25; GUI.Label(new Rect(p.x+88,p.y+12,402,35),"MANA   "+Mathf.FloorToInt(Mana)+" / 10",style);
        for(int i=0;i<10;i++) {
            Rect seg=new Rect(p.x+93+i*39,p.y+67,34,27);
            float f=Mathf.Clamp01(Mana-i);
            if(f>0) { Rect fill=new Rect(seg.x,seg.y,seg.width*f,seg.height); if(manaFill) GUI.DrawTextureWithTexCoords(fill,manaFill,new Rect(0,0,f,1)); else GUI.DrawTexture(fill,purple); }
        }
        GUI.matrix=old;
    }
    void OnDestroy(){ foreach(var t in new[]{gold,dark,purple,empty,shade}) if(t) Destroy(t); }
}
