using UnityEngine;

namespace GoneFishing
{
    public sealed class EnemyProjectile : MonoBehaviour
    {
        GameDirector game;
        Vector3 velocity;
        float damage, life=4.5f;
        public static void Spawn(GameDirector director,Vector3 origin,Vector3 direction,float speed,float damage)
        {
            var obj=WorldBuilder.Shape(PrimitiveType.Sphere,"Enemy water bolt",director.transform,origin,
                new Vector3(.38f,.38f,.38f),new Color(.35f,.84f,1f));
            var shot=obj.AddComponent<EnemyProjectile>();
            shot.game=director; shot.velocity=direction*speed; shot.damage=damage;
        }
        void Update()
        {
            if(!game||game.Mode!=GameMode.BossFight) { Destroy(gameObject); return; }
            float dt=Time.deltaTime;
            Vector3 a=transform.position,b=a+velocity*dt;
            Vector3 target=game.Player.transform.position+Vector3.up*.9f;
            Vector3 segment=b-a;
            float t=Mathf.Clamp01(Vector3.Dot(target-a,segment)/Mathf.Max(segment.sqrMagnitude,.00001f));
            if((target-(a+segment*t)).sqrMagnitude<.58f*.58f)
            {
                game.Player.Hurt(damage); Destroy(gameObject); return;
            }
            transform.position=b;
            life-=dt; if(life<=0) Destroy(gameObject);
        }
    }
}
