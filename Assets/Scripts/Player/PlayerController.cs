using UnityEngine;

namespace GoneFishing
{
    public sealed class PlayerController : MonoBehaviour
    {
        const int Magazine = 8;
        public int Ammo { get; private set; } = Magazine;
        public float Health { get; private set; } = 100;
        public Camera View { get; private set; }
        public bool Reloading => reloadTimer > 0;
        public float DashReady => Mathf.Clamp01(1f - dashCooldown / 2.5f);
        public bool IsInvulnerable => invulnerable > 0;
        public bool Combat { get; private set; }
        public float HitFlash { get; private set; }

        GameDirector game;
        Transform cameraPivot, viewModel;
        GameObject rod, blaster;
        CharacterController motor;
        float yaw, pitch, shootTimer, reloadTimer, dashCooldown, dashTimer, invulnerable;
        Vector3 dashDirection;
        float recoil;
        public void Initialize(GameDirector director)
        {
            game = director;
            motor = gameObject.AddComponent<CharacterController>();
            motor.height = 1.8f; motor.radius = .32f; motor.center = Vector3.up*.9f; motor.stepOffset=.25f;
            cameraPivot = new GameObject("Camera pivot").transform;
            cameraPivot.SetParent(transform,false); cameraPivot.localPosition = Vector3.up*1.65f;
            var cam = new GameObject("Main Camera"); cam.tag = "MainCamera";
            cam.transform.SetParent(cameraPivot,false);
            View = cam.AddComponent<Camera>(); View.fieldOfView=72; View.nearClipPlane=.06f;
            View.clearFlags=CameraClearFlags.SolidColor; View.backgroundColor=new Color(.65f,.81f,.88f);
            cam.AddComponent<AudioListener>();
            viewModel = new GameObject("Viewmodel").transform;
            viewModel.SetParent(cam.transform,false); viewModel.localPosition=new Vector3(.32f,-.3f,.66f);
            rod=game.Config.fishingRodPrefab ? Instantiate(game.Config.fishingRodPrefab,viewModel) : BuildRod(viewModel);
            blaster=game.Config.blasterPrefab ? Instantiate(game.Config.blasterPrefab,viewModel) : BuildBlaster(viewModel);
            blaster.SetActive(false);
        }
        void Update()
        {
            if (game == null || !game.InputAllowed) return;
            float dt=Time.deltaTime;
            yaw += Input.GetAxisRaw("Mouse X")*2.4f;
            pitch = Mathf.Clamp(pitch-Input.GetAxisRaw("Mouse Y")*2.4f,-75,75);
            transform.rotation=Quaternion.Euler(0,yaw,0);
            cameraPivot.localRotation=Quaternion.Euler(pitch,0,0);
            var move = new Vector3(
                (Input.GetKey(KeyCode.D)?1:0)-(Input.GetKey(KeyCode.A)?1:0),0,
                (Input.GetKey(KeyCode.W)?1:0)-(Input.GetKey(KeyCode.S)?1:0));
            move=transform.TransformDirection(Vector3.ClampMagnitude(move,1));
            dashCooldown=Mathf.Max(0,dashCooldown-dt); invulnerable=Mathf.Max(0,invulnerable-dt);
            HitFlash=Mathf.MoveTowards(HitFlash,0,dt*3);
            if(Combat && (Input.GetKeyDown(KeyCode.LeftShift)||Input.GetKeyDown(KeyCode.RightShift)) && dashCooldown<=0)
            {
                dashDirection=move.sqrMagnitude>.01f?move:transform.forward;
                dashDirection.y=0; dashDirection.Normalize();
                dashTimer=.18f; dashCooldown=2.5f; invulnerable=.3f;
            }
            float speed=Combat?5.8f:4.4f;
            if(dashTimer>0) { dashTimer-=dt; move=dashDirection; speed=16; }
            Vector3 delta=move*speed*dt;
            // Axis-separated walk checks allow sliding along dock edges, not falling through water.
            Vector3 next=transform.position;
            if(Combat)
            {
                Vector3 candidate=WorldBuilder.ClampToArena(next+delta);
                motor.Move(candidate-next+Vector3.down*.5f*dt);
            }
            else
            {
                if(WorldBuilder.Walkable(next+new Vector3(delta.x,0,0))) motor.Move(new Vector3(delta.x,0,0));
                if(WorldBuilder.Walkable(transform.position+new Vector3(0,0,delta.z))) motor.Move(new Vector3(0,0,delta.z));
                motor.Move(Vector3.down*.5f*dt);
            }
            if(Combat)
            {
                shootTimer-=dt;
                if(reloadTimer>0)
                {
                    reloadTimer-=dt; if(reloadTimer<=0) Ammo=Magazine;
                }
                if(Input.GetKeyDown(KeyCode.R) && Ammo<Magazine && reloadTimer<=0) BeginReload();
                if(Input.GetMouseButton(0) && shootTimer<=0 && reloadTimer<=0)
                {
                    if(Ammo>0) Fire(); else BeginReload();
                }
            }
            recoil=Mathf.MoveTowards(recoil,0,dt*5.5f);
            float bob=move.sqrMagnitude>.01f?Mathf.Sin(Time.time*10)*.014f:0;
            viewModel.localPosition=new Vector3(.32f,-.3f+bob,.66f-recoil*.12f);
        }
        void BeginReload() { reloadTimer=1.35f; }
        void Fire()
        {
            Ammo--; shootTimer=.19f; recoil=1; game.PlayCue(game.Config.fireSound);
            var ray=View.ViewportPointToRay(new Vector3(.5f,.5f));
            Vector3 hitPos=ray.origin+ray.direction*60;
            if(Physics.Raycast(ray,out RaycastHit hit,60,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))
            {
                hitPos=hit.point;
                var boss=hit.collider.GetComponentInParent<BossController>();
                if(boss) { boss.TakeDamage(game.Progress.Damage); game.PlayCue(game.Config.hitSound); }
            }
            Vector3 start=View.transform.TransformPoint(new Vector3(.32f,-.21f,1.08f));
            Effects.Tracer(start,hitPos,new Color(1f,.81f,.28f),.055f,.09f);
        }
        public void EnterCombat()
        {
            Combat=true; Health=100; Ammo=Magazine; reloadTimer=shootTimer=0; dashCooldown=0;
            dashTimer=invulnerable=0; HitFlash=0;
            motor.enabled=false; transform.position=WorldBuilder.ClampToArena(transform.position);
            motor.enabled=true;
            yaw=0; pitch=0; transform.rotation=Quaternion.identity; cameraPivot.localRotation=Quaternion.identity;
            rod.SetActive(false); blaster.SetActive(true); View.backgroundColor=new Color(.23f,.18f,.32f);
        }
        public void ExitCombat()
        {
            Combat=false; Health=100; Ammo=Magazine; reloadTimer=0; dashTimer=0; HitFlash=0;
            rod.SetActive(true); blaster.SetActive(false); View.backgroundColor=new Color(.65f,.81f,.88f);
        }
        public void Hurt(float amount)
        {
            if(!Combat||game.Mode!=GameMode.BossFight||invulnerable>0) return;
            Health=Mathf.Max(0,Health-amount); invulnerable=.65f; HitFlash=1;
            if(Health<=0) game.LoseBoss();
        }
        static GameObject BuildRod(Transform parent)
        {
            var root=new GameObject("Fishing rod"); root.transform.SetParent(parent,false);
            var dark=new Color(.17f,.24f,.25f); var orange=new Color(.94f,.54f,.24f);
            var shaft=WorldBuilder.Shape(PrimitiveType.Cylinder,"Rod shaft",root.transform,new Vector3(0,.36f,.23f),new Vector3(.035f,.55f,.035f),dark);
            shaft.transform.localRotation=Quaternion.Euler(27,0,0);
            WorldBuilder.Shape(PrimitiveType.Cylinder,"Cork handle",root.transform,Vector3.zero,new Vector3(.08f,.17f,.08f),orange);
            WorldBuilder.Shape(PrimitiveType.Sphere,"Reel",root.transform,new Vector3(.05f,-.02f,.05f),new Vector3(.16f,.18f,.1f),dark);
            return root;
        }
        static GameObject BuildBlaster(Transform parent)
        {
            var root=new GameObject("Foam dart blaster"); root.transform.SetParent(parent,false);
            var teal=new Color(.15f,.64f,.68f); var coral=new Color(1f,.37f,.12f); var navy=new Color(.10f,.16f,.22f);
            WorldBuilder.Shape(PrimitiveType.Cube,"Body",root.transform,new Vector3(0,0,.18f),new Vector3(.22f,.19f,.53f),teal);
            WorldBuilder.Shape(PrimitiveType.Cube,"Grip",root.transform,new Vector3(0,-.15f,.06f),new Vector3(.13f,.24f,.13f),navy);
            WorldBuilder.Shape(PrimitiveType.Cube,"Muzzle",root.transform,new Vector3(0,0,.49f),new Vector3(.25f,.21f,.13f),coral);
            WorldBuilder.Shape(PrimitiveType.Cube,"Top rail",root.transform,new Vector3(0,.11f,.17f),new Vector3(.14f,.04f,.32f),navy);
            WorldBuilder.Shape(PrimitiveType.Cube,"Dart chamber",root.transform,new Vector3(0,-.1f,.3f),new Vector3(.17f,.09f,.18f),coral);
            return root;
        }
    }
}
