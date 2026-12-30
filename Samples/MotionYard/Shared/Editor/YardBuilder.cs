using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Kitawolf.Yard;

namespace Kitawolf.Yard.Editor
{
    public static class YardBuilder
    {
        const string Folder = "Assets/MotionYardGenerated";
        public const string ScenePath = Folder + "/Motion Yard.unity";

        [MenuItem("Tools/Kitawolf/Build Motion Yard")]
        public static void Build()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || Directory.Exists(Folder))
                throw new InvalidOperationException("Stop Play Mode and move any existing MotionYardGenerated folder before building.");
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            AssetDatabase.CreateFolder("Assets", "MotionYardGenerated");
            var camera = new GameObject("Gallery camera").AddComponent<Camera>();
            camera.tag = "MainCamera";
            camera.orthographic = true;
            camera.orthographicSize = 3.9f;
            camera.transform.rotation = Quaternion.Euler(23, -13, 0);
            camera.transform.position = new Vector3(0, 1.24f, 1) - camera.transform.forward * 15;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Ink("102036");
            var sun = new GameObject("Key light").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.transform.rotation = Quaternion.Euler(48, -35, 0);
            sun.intensity = UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline ? 1.25f : .72f;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = Ink("A1B7CF");
            RenderSettings.skybox = null;
            var yard = new GameObject("Motion Yard").AddComponent<TrainingYard>();
            yard.plinth = Paint("Deck", "2B4760");
            yard.trim = Paint("Mint", "46E3BD");
            yard.warm = Paint("Orange", "FF8951");
            yard.chalk = Paint("Ivory", "F4ECD2");
            Box(yard.transform, "Practice deck", 0,-.16f,1, 7,.3f,6,yard.plinth);
            for (int i = -3; i <= 3; i++)
                Box(yard.transform, "Court line", i,0,1,.012f,.01f,5.6f,yard.chalk);
            foreach (int side in new[]{-1,1})
                Box(yard.transform, "Boundary", side*3.44f,0,1,.08f,.08f,6,yard.trim);
            // Back rail, corner beacons and distance ticks frame the playing area.
            Box(yard.transform,"Back rail",0,.19f,3.94f,7,.38f,.12f,yard.plinth);
            Box(yard.transform,"Light strip",0,.4f,3.94f,7,.04f,.14f,yard.trim);
            foreach(int side in new[]{-1,1})
            {
                Box(yard.transform,"Corner post",side*3.38f,.65f,3.86f,.22f,1.3f,.22f,yard.plinth);
                Box(yard.transform,"Beacon",side*3.38f,1.4f,3.86f,.19f,.18f,.19f,yard.warm);
                for(int j=0;j<11;j++)
                    Box(yard.transform,"Half metre tick",side*3.25f,.018f,-1.5f+j*.5f,.2f,.025f,.042f,yard.trim);
            }
            var reader = new GameObject("Controller readings");
            yard.reader = YardGraph.Create(reader, -1);
            yard.stations = new YardBridge[6];
            for (int i=0; i<6; i++)
            {
                var root = new GameObject(TrainingYard.Names[i]);
                var bridge = YardGraph.Create(root,i);
                for(int j=0;j<=i;j++)
                    Box(root.transform,"Station stripe", -3.15f+j*.21f,.02f,-1.72f,.11f,.04f,.32f,yard.warm);
                if(i==0)
                {
                    for(int j=0;j<4;j++)
                    {
                        float height=.42f+j*.36f;
                        Box(root.transform,"Signal bar",j*.42f-.63f,height/2,2,.26f,height,.28f,yard.trim);
                    }
                }
                if(i==2 || i==3)
                {
                    bridge.ball = Orb(root.transform,"Ball",0,i==2?1.3f:.25f,i==2?0:-1,.48f,yard.warm);
                    if(i==2)
                    {
                        bridge.bat=Box(root.transform,"Handle",0,1,0,.1f,.77f,.13f,yard.trim);
                        Orb(bridge.bat,"Paddle face",0,0,0,1,yard.chalk).localScale=new Vector3(2,.64f,3.4f);
                    }
                    else
                    {
                        bridge.pins = new Transform[6];
                        int k=0;
                        for(int row=0;row<3;row++)
                            for(int col=0;col<=row;col++)
                            {
                                var pin=Orb(root.transform,"Pin", (col-row*.5f)*.57f,.42f,1.85f+row*.56f,1,yard.chalk);
                                pin.localScale=new Vector3(.36f,.83f,.36f);
                                Orb(pin,"Band",0,.19f,0,.98f,yard.warm).localScale=new Vector3(.98f,.13f,.98f);
                                bridge.pins[k++]=pin;
                            }
                    }
                }
                if(i==5)
                {
                    foreach(int side in new[]{-1,1})
                        Box(root.transform,"Guide rail",side*1.62f,1.75f,2,.18f,3.5f,.26f,yard.chalk);
                    bridge.gate=Box(root.transform,"Lift gate",0,.75f,2,3,1.5f,.18f,yard.warm);
                }
                if(i==1)
                    for(int j=-1;j<=1;j++) Box(root.transform,"Stroke marker",j*1.2f,.04f,0,.1f,.06f,1.4f,j==0?yard.chalk:yard.trim);
                var prefab=PrefabUtility.SaveAsPrefabAsset(root,Folder+"/"+root.name+".prefab");
                yard.stations[i]=prefab.GetComponent<YardBridge>();
                UnityEngine.Object.DestroyImmediate(root);
            }
            yard.right=Orb(yard.transform,"Right hand",0,1,0,.29f,yard.trim);
            yard.left=Orb(yard.transform,"Left hand",0,1,0,.29f,yard.chalk);
            yard.trace=yard.gameObject.AddComponent<LineRenderer>();
            yard.trace.sharedMaterial=yard.trim;
            yard.trace.widthMultiplier=.055f;
            yard.trace.positionCount=0;
            yard.trace.numCapVertices=5;
            if(!EditorSceneManager.SaveScene(scene,ScenePath)) throw new IOException(ScenePath);
            AssetDatabase.SaveAssets();
            EditorSceneManager.OpenScene(ScenePath);
            Debug.Log("YARD built six stations and telemetry");
        }

        static Color Ink(string hex){ ColorUtility.TryParseHtmlString("#"+hex,out var c); return c; }
        static Material Paint(string name,string hex)
        {
            var shader = UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline
                ? Shader.Find("Universal Render Pipeline/Lit") : Shader.Find("Standard");
            var mat=new Material(shader){color=Ink(hex)};
            AssetDatabase.CreateAsset(mat,Folder+"/"+name+".mat");
            return mat;
        }
        static Transform Box(Transform parent,string name,float x,float y,float z,float w,float h,float d,Material m)
            => Shape(parent,name,new Vector3(x,y,z),new Vector3(w,h,d),m,PrimitiveType.Cube);
        static Transform Orb(Transform parent,string name,float x,float y,float z,float size,Material m)
            => Shape(parent,name,new Vector3(x,y,z),Vector3.one*size,m,PrimitiveType.Sphere);
        static Transform Shape(Transform parent,string name,Vector3 pos,Vector3 scale,Material mat,PrimitiveType type)
        {
            var go=GameObject.CreatePrimitive(type);
            go.name=name;
            UnityEngine.Object.DestroyImmediate(go.GetComponent<Collider>());
            go.transform.SetParent(parent,false);
            go.transform.localPosition=pos;
            go.transform.localScale=scale;
            go.GetComponent<Renderer>().sharedMaterial=mat;
            return go.transform;
        }
    }
}
