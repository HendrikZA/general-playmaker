using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Kitawolf.Yard;

namespace Kitawolf.Yard.Editor
{
    public static partial class YardBuilder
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
            camera.orthographicSize = 4.05f;
            camera.transform.rotation = Quaternion.Euler(23, -9, 0);
            camera.transform.position = new Vector3(-1.12f, 1.01f, 1) - camera.transform.forward * 15;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Ink("102036");
            var yard = new GameObject("Motion Yard").AddComponent<TrainingYard>();
            var studio = new Studio(yard,camera);
            var reader = new GameObject("Controller readings");
            yard.reader = YardGraph.Create(reader, -1);
            yard.stations = new YardBridge[6];
            for (int i=0; i<6; i++)
            {
                var root = new GameObject(TrainingYard.Names[i]);
                var bridge = YardGraph.Create(root,i);
                var accent=studio.Station(root.transform,i);
                if(i==0)
                {
                    for(int j=0;j<4;j++)
                    {
                        float height=.42f+j*.36f;
                        Box(root.transform,"Signal bar",j*.42f-.63f,height/2,2,.26f,height,.28f,yard.plinth);
                        Box(root.transform,"Signal strength",j*.42f-.63f,height,2,.27f,.14f,.29f,accent);
                    }
                }
                if(i==2 || i==3)
                {
                    bridge.ball = Orb(root.transform,"Ball",0,i==2?1.3f:.25f,i==2?0:-1,.48f,yard.warm);
                    if(i==2)
                    {
                        bridge.bat=Box(root.transform,"Handle",0,1,0,.1f,.77f,.13f,yard.trim);
                        Orb(bridge.bat,"Paddle face",0,0,0,1,yard.chalk).localScale=new Vector3(3,.74f,3.7f);
                        Orb(bridge.bat,"Rubber",0,0,-.52f,1,accent).localScale=new Vector3(2.7f,.68f,3.3f);
                        bridge.bat.Rotate(0,42,0);
                    }
                    else
                    {
                        bridge.pins = new Transform[6];
                        int k=0;
                        for(int row=0;row<3;row++)
                            for(int col=0;col<=row;col++)
                            {
                                bridge.pins[k++]=studio.Pin(root.transform,(col-row*.5f)*.57f,1.85f+row*.56f);
                            }
                    }
                }
                if(i==5)
                {
                    foreach(int side in new[]{-1,1})
                        Box(root.transform,"Guide rail",side*1.62f,1.55f,2,.18f,3.1f,.26f,yard.chalk);
                    bridge.gate=Box(root.transform,"Lift gate",0,.75f,2,3,1.5f,.18f,accent);
                }
                if(i==1)
                    for(int j=-1;j<=1;j++) Box(root.transform,"Stroke marker",j*1.2f,.04f,0,.1f,.06f,1.4f,j==0?yard.chalk:accent);
                studio.Detail(bridge,i,accent);
                var prefab=PrefabUtility.SaveAsPrefabAsset(root,Folder+"/"+root.name+".prefab");
                yard.stations[i]=prefab.GetComponent<YardBridge>();
                UnityEngine.Object.DestroyImmediate(root);
            }
            yard.right=Orb(yard.transform,"Right hand",0,1,0,.29f,yard.trim);
            yard.left=Orb(yard.transform,"Left hand",0,1,0,.29f,yard.chalk);
            yard.trace=yard.gameObject.AddComponent<LineRenderer>();
            yard.trace.sharedMaterial=yard.trim;
            yard.trace.widthMultiplier=.075f;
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
            var shader = Shader.Find("Kitawolf/Yard Finish");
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
