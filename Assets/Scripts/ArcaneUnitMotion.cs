using UnityEngine;

[DisallowMultipleComponent]
public class ArcaneUnitMotion : MonoBehaviour
{
    public enum Pose { Idle, Walk, Attack, Death }
    public Transform visual;
    public Pose pose;
    public bool preview;
    public Sprite[] frames;
    public float idleHeightPixels = 100f;
    SpriteRenderer sr;
    Sprite original;
    ArcaneUnitDefinition definition;
    Vector3 origin, originalScale, animatedScale, previewOrigin;
    Quaternion originalRotation;
    Color originalColor;
    float elapsed, previewClock;
    Pose lastPose;
    bool ready, previewStarted;

    void Awake() {
        if (!visual) visual=transform.Find("Visual");
        if (!visual) return;
        sr=visual.GetComponent<SpriteRenderer>();
        if (!sr || !sr.sprite) return;
        original=sr.sprite; originalColor=sr.color;
        origin=visual.localPosition; originalScale=visual.localScale;
        originalRotation=visual.localRotation;
        definition=GetComponent<ArcaneUnitDefinition>();
        float k=original.bounds.size.y/Mathf.Max(.01f,idleHeightPixels/100f);
        animatedScale=new Vector3(originalScale.x*k,originalScale.y*k,originalScale.z);
        lastPose=pose; ready=true;
    }
    public void SetPose(Pose next) { if(pose!=next) {pose=next; elapsed=0; lastPose=next;} }
    void LateUpdate() {
        if(!ready || frames==null || frames.Length!=16) return;
        if(pose!=lastPose) {elapsed=0; lastPose=pose;}
        elapsed+=Time.deltaTime;
        bool gate=definition && definition.stationary;
        bool spirit=definition && definition.unitId=="spirit";
        Pose active=pose; float t=elapsed;
        if(preview) {
            if(!previewStarted) {previewOrigin=transform.position; previewStarted=true;}
            previewClock+=Time.deltaTime;
            float p=previewClock%10f;
            active=p<2?Pose.Idle:p<5?Pose.Walk:p<8?Pose.Attack:p<9?Pose.Death:Pose.Idle;
            t=p<2?p:p<5?p-2:p<8?p-5:p<9?p-8:p-9;
            if(!gate) {
                float travel=p<2?0:p<5?Mathf.Sin((p-2)/3f*Mathf.PI)*.45f:0;
                transform.position=previewOrigin+Vector3.up*travel;
            }
        }
        if(gate && active==Pose.Walk) active=Pose.Idle;
        float fps=active==Pose.Idle?5f:active==Pose.Walk?9f:active==Pose.Attack?8f:5f;
        int tick=Mathf.FloorToInt(t*fps);
        int f=active==Pose.Death?Mathf.Min(tick,3):tick%4;
        Sprite next=frames[(int)active*4+f];
        if(!next) return;
        sr.sprite=next;
        // Bottom-center pivots keep feet and gate foundation at the original ground anchor.
        float ground=origin.y+original.bounds.min.y*originalScale.y;
        float center=origin.x+original.bounds.center.x*originalScale.x;
        float bob=spirit && active!=Pose.Death?Mathf.Sin(t*5f)*.04f+.06f:0;
        visual.localPosition=new Vector3(center,ground+bob,origin.z);
        visual.localScale=animatedScale; visual.localRotation=originalRotation;
        Color c=originalColor;
        if(active==Pose.Death) c.a*=1f-Mathf.Clamp01((t-.65f)/.35f);
        sr.color=c;
    }
    void OnDisable() {
        if(previewStarted){transform.position=previewOrigin;previewStarted=false;previewClock=0;}
        if(!ready || !visual || !sr) return;
        sr.sprite=original; sr.color=originalColor;
        visual.localPosition=origin; visual.localScale=originalScale; visual.localRotation=originalRotation;
    }
}
