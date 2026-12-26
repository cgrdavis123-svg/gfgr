using UnityEngine;

namespace GoneFishing
{
    public static class Effects
    {
        static Material lineMaterial;
        public static Material LineMaterial
        {
            get
            {
                if(!lineMaterial)
                {
                    var shader=Shader.Find("Sprites/Default");
                    if(!shader) shader=Shader.Find("Unlit/Color");
                    if(!shader) shader=Shader.Find("Standard");
                    lineMaterial=new Material(shader); lineMaterial.color=Color.white;
                }
                return lineMaterial;
            }
        }
        public static void Tracer(Vector3 start,Vector3 end,Color color,float width,float life)
        {
            var go=new GameObject("Dart trail");
            var line=go.AddComponent<LineRenderer>();
            line.sharedMaterial=LineMaterial; line.positionCount=2; line.useWorldSpace=true;
            line.startWidth=width; line.endWidth=width*.25f;
            line.startColor=color; line.endColor=color;
            line.SetPosition(0,start); line.SetPosition(1,end);
            Object.Destroy(go,life);
        }
    }
}
