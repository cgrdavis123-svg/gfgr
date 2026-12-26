using UnityEngine;

namespace GoneFishing
{
    public sealed class FishingController : MonoBehaviour
    {
        public FishingStage Stage { get; private set; }
        public float Tension { get; private set; }
        public float ReelProgress { get; private set; }
        public float BiteRemaining => Mathf.Clamp01(timer/1.8f);
        public bool NearWater => game != null && WorldBuilder.CanFish(game.Player.transform.position);
        GameDirector game;
        float timer;
        FishDefinition candidate;
        GameObject bobber;
        LineRenderer line;
        Vector3 castPoint;

        public void Initialize(GameDirector director) { game=director; }
        void Update()
        {
            if(game==null||game.Mode!=GameMode.Fishing||!game.InputAllowed) return;
            if(Stage!=FishingStage.Ready && Input.GetMouseButtonDown(1)) { ResetCast(); game.Notify("Line reeled in."); return; }
            if(Stage!=FishingStage.Ready && !NearWater) { ResetCast(); game.Notify("Moved too far from your cast."); return; }
            float dt=Time.deltaTime;
            switch(Stage)
            {
                case FishingStage.Ready:
                    if(Input.GetMouseButtonDown(0))
                    {
                        if(!NearWater) { game.Notify("Walk to the fishing platform to cast."); break; }
                        Cast();
                    }
                    break;
                case FishingStage.Waiting:
                    timer-=dt;
                    if(timer<=0) { Stage=FishingStage.Bite; timer=1.8f; game.PlayCue(game.Config.biteSound); }
                    else if(Input.GetMouseButtonDown(0)) { ResetCast(); game.Notify("Too early! Wait for the bite."); }
                    break;
                case FishingStage.Bite:
                    timer-=dt;
                    if(Input.GetMouseButtonDown(0)) { Stage=FishingStage.Reeling; Tension=.25f; ReelProgress=0; }
                    else if(timer<=0) { ResetCast(); game.Notify("The fish got away."); }
                    break;
                case FishingStage.Reeling:
                    bool holding=Input.GetMouseButton(0);
                    Tension=Mathf.Clamp01(Tension+(holding?.62f:-.82f)*dt);
                    if(holding && Tension<.9f) ReelProgress+=.48f*dt;
                    else if(!holding) ReelProgress=Mathf.Max(0,ReelProgress-.055f*dt);
                    if(Tension>=1f) { ResetCast(); game.Notify("Line snapped! Release the mouse to reduce tension."); }
                    else if(ReelProgress>=1f)
                    {
                        var fish=candidate; ResetCast(); game.CatchFish(fish);
                    }
                    break;
            }
            if(bobber)
            {
                float amplitude=Stage==FishingStage.Bite?.13f:.035f;
                bobber.transform.position=castPoint+Vector3.up*Mathf.Sin(Time.time*(Stage==FishingStage.Bite?22:4))*amplitude;
                line.SetPosition(0,game.Player.View.transform.TransformPoint(new Vector3(.32f,.2f,.95f)));
                line.SetPosition(1,bobber.transform.position);
            }
        }
        void Cast()
        {
            candidate=game.Config.Roll(game.Progress.ordinaryCatches,game.Progress.bossWins);
            Stage=FishingStage.Waiting; timer=Random.Range(2.2f,4.2f);
            Vector3 p=game.Player.transform.position;
            castPoint=new Vector3(Mathf.Clamp(p.x+game.Player.View.transform.forward.x*3,-6,6),.02f,15);
            bobber=WorldBuilder.Shape(PrimitiveType.Sphere,"Bobber",transform,castPoint,new Vector3(.19f,.19f,.19f),
                new Color(1f,.26f,.17f));
            // Parent game root is at origin, so local and world points agree.
            var lineGo=new GameObject("Fishing line"); lineGo.transform.SetParent(bobber.transform,false);
            line=lineGo.AddComponent<LineRenderer>(); line.positionCount=2; line.useWorldSpace=true;
            line.startWidth=.013f; line.endWidth=.008f; line.sharedMaterial=Effects.LineMaterial;
            line.startColor=line.endColor=new Color(.93f,.95f,.88f,.9f);
            line.SetPosition(0,game.Player.View.transform.position);
            line.SetPosition(1,castPoint);
        }
        public void ResetCast()
        {
            Stage=FishingStage.Ready; ReelProgress=0; Tension=0; timer=0; candidate=null;
            if(bobber) Destroy(bobber); bobber=null; line=null;
        }
    }
}
