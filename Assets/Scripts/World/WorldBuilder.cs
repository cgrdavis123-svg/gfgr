using System.Collections.Generic;
using UnityEngine;

namespace GoneFishing
{
    public static class WorldBuilder
    {
        static Light sun;
        static Material water;
        static readonly Dictionary<Color, Material> Materials = new Dictionary<Color, Material>();
        public static Color LakeColor = new Color(.13f, .55f, .63f);
        public static Material Mat(Color color)
        {
            if (Materials.TryGetValue(color, out var mat) && mat) return mat;
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (!shader) shader = Shader.Find("Standard");
            if (!shader) shader = Shader.Find("Diffuse");
            mat = new Material(shader) { color = color, name = "Prototype " + ColorUtility.ToHtmlStringRGB(color) };
            Materials[color] = mat;
            return mat;
        }
        public static GameObject Shape(PrimitiveType type, string name, Transform parent, Vector3 localPosition,
            Vector3 scale, Color color, bool collider = false)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name; go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition; go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = Mat(color);
            if (!collider && go.TryGetComponent<Collider>(out var col)) { col.enabled = false; Object.Destroy(col); }
            return go;
        }
        static GameObject Block(Transform parent, string name, Vector3 pos, Vector3 size, Color color, bool coll = false)
            => Shape(PrimitiveType.Cube, name, parent, pos, size, color, coll);
        public static void Build(Transform parent)
        {
            Materials.Clear();
            var root = new GameObject("Willowmere • Environment").transform;
            root.SetParent(parent, false);
            RenderSettings.ambientLight = new Color(.58f, .64f, .70f);
            RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Exponential;
            RenderSettings.fogColor = new Color(.64f, .79f, .84f); RenderSettings.fogDensity = .016f;
            var lightObj = new GameObject("Sun"); lightObj.transform.SetParent(root, false);
            sun = lightObj.AddComponent<Light>(); sun.type = LightType.Directional;
            sun.intensity = 1.2f; sun.shadows = LightShadows.Soft; sun.color = new Color(1f, .91f, .75f);
            sun.transform.rotation = Quaternion.Euler(42, -36, 0);

            var grass = new Color(.34f, .54f, .29f); var sand = new Color(.79f, .68f, .46f);
            var wood = new Color(.51f, .30f, .16f); var goldWood = new Color(.68f, .43f, .24f);
            Block(root, "Grassy bank", new Vector3(0, -.6f, -6), new Vector3(44, 1, 12), grass, true);
            Block(root, "Sandy shore", new Vector3(0, -.51f, -.9f), new Vector3(44, .95f, 2), sand, true);
            var lake = Block(root, "Lake surface", new Vector3(0, -.13f, 23), new Vector3(64, .1f, 46), LakeColor);
            water = new Material(lake.GetComponent<Renderer>().sharedMaterial);
            lake.GetComponent<Renderer>().sharedMaterial = water;
            Block(root, "Dock base", new Vector3(0, -.18f, 2.1f), new Vector3(4, .36f, 4.2f), wood, true);
            Block(root, "Fishing platform", new Vector3(0, -.18f, 7.6f), new Vector3(14, .36f, 8), wood, true);
            for (int z = 0; z < 16; z++)
            {
                float pz = .15f + z * .72f;
                float width = pz < 3.6f ? 4 : 14;
                Block(root, "Dock plank", new Vector3(0, .015f, pz), new Vector3(width, .025f, .68f),
                    z % 3 == 0 ? wood : goldWood);
            }
            for (int i = -1; i <= 1; i += 2)
            for (int j = 0; j < 4; j++)
            {
                float x = i * (j == 0 ? 1.9f : 6.8f), z = j == 0 ? 1f : 4f + (j-1)*3.6f;
                Shape(PrimitiveType.Cylinder, "Mooring post", root, new Vector3(x,.24f,z), new Vector3(.28f,.48f,.28f), wood);
                Shape(PrimitiveType.Sphere, "Post cap", root, new Vector3(x,.73f,z), new Vector3(.32f,.18f,.32f), goldWood);
            }
            var state = Random.state; Random.InitState(14);
            for (int i = 0; i < 39; i++)
            {
                var x = Random.Range(-22f, 22f); var z = Random.Range(-11f, -2.4f);
                if (Mathf.Abs(x) < 3 && z > -7) continue;
                Tree(root, new Vector3(x,0,z), Random.Range(.75f,1.45f));
            }
            for (int i = 0; i < 28; i++)
            {
                var x = Random.Range(-23f,23f); var z = Random.Range(30f,43f);
                var s = Random.Range(3f,7f);
                Shape(PrimitiveType.Sphere,"Distant island",root,new Vector3(x,-.3f,z),new Vector3(s*2,s,s*1.5f),
                    new Color(.28f,.43f,.36f));
                if (i%3 == 0) Tree(root,new Vector3(x,s*.32f,z),Random.Range(.9f,1.7f));
            }
            for (int i = 0; i < 65; i++)
            {
                var x=Random.Range(-28f,28f); var z=Random.Range(1f,42f);
                if (Mathf.Abs(x)<8 && z<12) continue;
                Block(root,"Lake glint",new Vector3(x,-.065f,z), new Vector3(Random.Range(.3f,1.7f), .006f,.04f),
                    new Color(.28f,.68f,.71f));
            }
            Random.state = state;
            SetStorm(false);
        }
        static void Tree(Transform root, Vector3 p,float s)
        {
            Shape(PrimitiveType.Cylinder,"Tree trunk",root,p+Vector3.up*s, new Vector3(.34f*s,s,.34f*s),
                new Color(.37f,.23f,.14f));
            for(int j=0;j<3;j++)
            {
                float k=1-j*.19f;
                Shape(PrimitiveType.Sphere,"Willow canopy",root,p+Vector3.up*(1.7f+j*.62f)*s,
                    new Vector3(2.25f*k*s,1.65f*k*s,2.1f*k*s),new Color(.24f+j*.05f,.49f+j*.045f,.29f));
            }
        }
        public static bool Walkable(Vector3 p)
        {
            if (Mathf.Abs(p.x) <= 19 && p.z >= -10.8f && p.z <= -.12f) return true;
            if (Mathf.Abs(p.x) <= 1.75f && p.z >= -1 && p.z <= 4.2f) return true;
            return Mathf.Abs(p.x) <= 6.75f && p.z >= 3.8f && p.z <= 11.3f;
        }
        public static bool CanFish(Vector3 p) => p.z >= 6.0f && Mathf.Abs(p.x)<6.6f;
        public static Vector3 ClampToArena(Vector3 p) => new Vector3(Mathf.Clamp(p.x,-6.2f,6.2f),p.y,Mathf.Clamp(p.z,4.1f,10.8f));
        public static void SetStorm(bool storm)
        {
            RenderSettings.fogColor = storm ? new Color(.23f,.18f,.32f) : new Color(.64f,.79f,.84f);
            RenderSettings.fogDensity = storm ? .035f : .016f;
            RenderSettings.ambientLight = storm ? new Color(.34f,.30f,.42f) : new Color(.58f,.64f,.70f);
            if(sun) { sun.color = storm ? new Color(1f,.61f,.52f) : new Color(1f,.91f,.75f); sun.intensity=storm?.85f:1.2f; }
            if(water) water.color=storm?new Color(.19f,.18f,.34f):LakeColor;
        }
    }
}
