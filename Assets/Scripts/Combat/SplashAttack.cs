using UnityEngine;

namespace GoneFishing
{
    public sealed class SplashAttack : MonoBehaviour
    {
        GameDirector game;
        LineRenderer ring;
        float radius, timer, total, damage;
        bool detonated;
        public static void Spawn(GameDirector director,Vector3 center,float radius,float delay,float damage)
        {
            var go=new GameObject("Splash warning"); go.transform.SetParent(director.transform);
            go.transform.position=new Vector3(center.x,.075f,center.z);
            var attack=go.AddComponent<SplashAttack>();
            attack.game=director; attack.radius=radius; attack.timer=attack.total=delay; attack.damage=damage;
            attack.ring=go.AddComponent<LineRenderer>(); attack.ring.useWorldSpace=false;
            attack.ring.loop=true; attack.ring.positionCount=64; attack.ring.sharedMaterial=Effects.LineMaterial;
            attack.ring.startWidth=attack.ring.endWidth=.075f; attack.ring.startColor=attack.ring.endColor=new Color(1f,.27f,.13f);
            for(int i=0;i<64;i++)
            {
                float a=i*Mathf.PI*2/64;
                attack.ring.SetPosition(i,new Vector3(Mathf.Cos(a)*radius,0,Mathf.Sin(a)*radius));
            }
        }
        void Update()
        {
            if(!game||game.Mode!=GameMode.BossFight) { Destroy(gameObject); return; }
            timer-=Time.deltaTime;
            if(!detonated)
            {
                float width=Mathf.Lerp(.075f,.20f,Mathf.Clamp01(1-timer/total));
                ring.startWidth=ring.endWidth=width;
            }
            if(timer>0) return;
            if(!detonated)
            {
                detonated=true;
                Vector3 delta=game.Player.transform.position-transform.position; delta.y=0;
                if(delta.sqrMagnitude<=radius*radius) game.Player.Hurt(damage);
                ring.startColor=ring.endColor=new Color(.6f,.9f,1f);
                ring.startWidth=ring.endWidth=.25f;
                timer=.24f;
            }
            else Destroy(gameObject);
        }
    }
}
