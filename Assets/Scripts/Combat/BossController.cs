using UnityEngine;

namespace GoneFishing
{
    public sealed class BossController : MonoBehaviour
    {
        enum Attack { Fan, Burst, Splash }
        GameDirector game;
        FishDefinition definition;
        Transform visual;
        Vector3 home;
        float timer, flash, shotGap;
        int attackIndex, burstRemaining;
        bool windingUp, active;
        Attack nextAttack;
        public float Health { get; private set; }
        public float MaxHealth { get; private set; }
        public int Phase => Health > MaxHealth*.5f ? 1 : 2;
        public string Telegraph { get; private set; } = "";
        public string BossName => definition == null ? "" : definition.name;

        public void Initialize(GameDirector director,FishDefinition fish)
        {
            game=director; definition=fish; MaxHealth=Health=Mathf.Max(1,fish.bossHealth);
            home=transform.position; active=true; timer=1.7f;
            // A dedicated hitbox remains stable when Spiral replaces the model.
            var hitbox=gameObject.AddComponent<BoxCollider>();
            hitbox.center=Vector3.zero; hitbox.size=new Vector3(3.5f,2.9f,2.7f);
            visual=new GameObject("Boss visual").transform; visual.SetParent(transform,false);
            if(game.Config.bossPrefab)
            {
                var model=Instantiate(game.Config.bossPrefab,visual);
                foreach(var col in model.GetComponentsInChildren<Collider>()) col.enabled=false;
            }
            else BuildFish(visual,fish.color);
        }
        void Update()
        {
            if(!active||game.Mode!=GameMode.BossFight) return;
            float dt=Time.deltaTime;
            transform.position=home+new Vector3(Mathf.Sin(Time.time*(Phase==1?.63f:1.05f))*3.4f,Mathf.Sin(Time.time*1.7f)*.42f,0);
            var target=game.Player.transform.position+Vector3.up;
            Vector3 facing=target-transform.position; facing.y=0;
            if(facing.sqrMagnitude>.001f) transform.rotation=Quaternion.LookRotation(facing);
            flash=Mathf.MoveTowards(flash,0,dt*5);
            visual.localScale=Vector3.one*(1+flash*.08f);
            if(burstRemaining>0)
            {
                shotGap-=dt;
                if(shotGap<=0) { FireTowards(target,0,Phase==1?10:13); burstRemaining--; shotGap=.22f; }
            }
            timer-=dt; if(timer>0) return;
            if(!windingUp)
            {
                nextAttack=(Attack)(attackIndex++%3);
                windingUp=true; timer=Phase==1?.9f:.6f;
                Telegraph=nextAttack==Attack.Fan?"INCOMING • Fan volley":nextAttack==Attack.Burst?"INCOMING • Tracking darts":"INCOMING • Splash zone";
                game.PlayCue(game.Config.warningSound);
                if(nextAttack==Attack.Splash)
                {
                    SplashAttack.Spawn(game,WorldBuilder.ClampToArena(game.Player.transform.position),Phase==1?1.55f:2.05f,Phase==1?1.35f:1.0f,Phase==1?25:32);
                    if(Phase==2)
                    {
                        var p=game.Player.transform.position+game.Player.transform.right*2.6f;
                        SplashAttack.Spawn(game,WorldBuilder.ClampToArena(p),1.4f,1.2f,25);
                    }
                }
            }
            else
            {
                windingUp=false; Telegraph="";
                switch(nextAttack)
                {
                    case Attack.Fan:
                        int count=Phase==1?5:7;
                        for(int i=0;i<count;i++) FireTowards(target,(i-(count-1)*.5f)*(Phase==1?12:10),Phase==1?9:12);
                        break;
                    case Attack.Burst:
                        burstRemaining=Phase==1?3:5; shotGap=0;
                        break;
                    case Attack.Splash: break;
                }
                timer=Phase==1?2.0f:1.35f;
            }
        }
        void FireTowards(Vector3 target,float angle,float speed)
        {
            Vector3 origin=transform.position+transform.forward*1.6f;
            Vector3 direction=Quaternion.Euler(0,angle,0)*(target-origin).normalized;
            EnemyProjectile.Spawn(game,origin,direction,speed,Phase==1?12:16);
        }
        public void TakeDamage(int damage)
        {
            if(!active||game.Mode!=GameMode.BossFight) return;
            int previous=Phase; Health=Mathf.Max(0,Health-damage); flash=1;
            if(Health<=0) { active=false; game.WinBoss(); }
            else if(previous!=Phase) game.Notify("ENRAGED • Attacks are faster now!",3);
        }
        public void Shutdown() { active=false; }
        static void BuildFish(Transform parent,Color color)
        {
            var pale=Color.Lerp(color,Color.white,.42f); var dark=new Color(.12f,.12f,.18f);
            // The head faces local +Z. Tail, fins, eyes and crown are separate replaceable pieces.
            WorldBuilder.Shape(PrimitiveType.Sphere,"Fish body",parent,Vector3.zero,new Vector3(3.35f,2.45f,2.9f),color);
            WorldBuilder.Shape(PrimitiveType.Sphere,"Belly",parent,new Vector3(0,-.45f,.32f),new Vector3(2.45f,1.56f,2.2f),pale);
            var tail=WorldBuilder.Shape(PrimitiveType.Sphere,"Tail fin",parent,new Vector3(0,.05f,-1.75f),new Vector3(.55f,2.45f,1.2f),color);
            tail.transform.localRotation=Quaternion.Euler(15,0,0);
            for(int i=-1;i<=1;i+=2)
            {
                var fin=WorldBuilder.Shape(PrimitiveType.Sphere,"Side fin",parent,new Vector3(i*1.48f,-.22f,0),new Vector3(1.6f,.42f,1.1f),pale);
                fin.transform.localRotation=Quaternion.Euler(0,0,i*18);
                WorldBuilder.Shape(PrimitiveType.Sphere,"Eye white",parent,new Vector3(i*.92f,.43f,1.02f),new Vector3(.68f,.72f,.46f),Color.white);
                WorldBuilder.Shape(PrimitiveType.Sphere,"Pupil",parent,new Vector3(i*.92f,.43f,1.26f),new Vector3(.32f,.38f,.16f),dark);
                var brow=WorldBuilder.Shape(PrimitiveType.Cube,"Angry eyebrow",parent,new Vector3(i*.92f,.8f,1.25f),new Vector3(.7f,.15f,.18f),dark);
                brow.transform.localRotation=Quaternion.Euler(0,0,i*20);
            }
            WorldBuilder.Shape(PrimitiveType.Sphere,"Mouth",parent,new Vector3(0,-.21f,1.38f),new Vector3(.68f,.37f,.19f),dark);
            var crown=new Color(1f,.82f,.16f);
            WorldBuilder.Shape(PrimitiveType.Cylinder,"Crown band",parent,new Vector3(0,1.14f,0),new Vector3(.9f,.16f,.9f),crown);
            for(int i=-1;i<=1;i++) WorldBuilder.Shape(PrimitiveType.Cube,"Crown points",parent,new Vector3(i*.31f,1.46f,.05f),new Vector3(.2f,.53f,.24f),crown);
        }
    }
}
