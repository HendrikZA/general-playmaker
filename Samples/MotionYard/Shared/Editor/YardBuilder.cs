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
                throw new InvalidOperationException("Stop Play Mode first. If you already have a MotionYardGenerated folder, back it up and move it outside Assets before building again.");
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            AssetDatabase.CreateFolder("Assets", "MotionYardGenerated");
            var camera = new GameObject("Gallery camera").AddComponent<Camera>();
            camera.tag = "MainCamera";
            camera.nearClipPlane=.035f;
            camera.farClipPlane=420;
            camera.fieldOfView=68;
            camera.clearFlags=CameraClearFlags.SolidColor;
            camera.transform.position=new Vector3(0,1.65f,0);
            var yard=new GameObject("Motion Yard").AddComponent<TrainingYard>();
            yard.rig=new GameObject("Tracking origin").transform;
            camera.transform.SetParent(yard.rig,true);
            yard.eye=camera;
            camera.gameObject.AddComponent<AudioListener>();
            var mix=yard.gameObject.AddComponent<YardAudio>();
            var cues=(YardAudio.Cue[])Enum.GetValues(typeof(YardAudio.Cue));
            mix.clips=new AudioClip[cues.Length];
            foreach(var cue in cues){
                string path="Assets/MotionYard/Shared/Audio/"+cue+".ogg";
                mix.clips[(int)cue]=AssetDatabase.LoadAssetAtPath<AudioClip>(path);
                if(!mix.clips[(int)cue])throw new InvalidOperationException("Missing audio. Check "+path);
            }
            var studio=new Studio(yard,camera);
            yard.reader=YardGraph.Create(new GameObject("Controller readings"),-1);
            yard.stations=new YardBridge[8];
            for(int i=0;i<8;i++)
            {
                var root=new GameObject(TrainingYard.Names[i]);
                var bridge=YardGraph.Create(root,i);
                studio.Station(bridge,i);
                var prefab=PrefabUtility.SaveAsPrefabAsset(root,Folder+"/"+root.name+".prefab");
                UnityEngine.Object.DestroyImmediate(root);
                var instance=(GameObject)PrefabUtility.InstantiatePrefab(prefab);
                instance.transform.SetPositionAndRotation(TrainingYard.Site(i),TrainingYard.Facing(i));
                yard.stations[i]=instance.GetComponent<YardBridge>();
            }
            yard.right=studio.Glove(1);
            yard.left=studio.Glove(-1);
            yard.trace=yard.gameObject.AddComponent<LineRenderer>();
            yard.trace.sharedMaterial=yard.trim;
            yard.trace.widthMultiplier=.024f;
            yard.trace.positionCount=0;
            yard.trace.numCapVertices=5;
            if(!EditorSceneManager.SaveScene(scene,ScenePath)) throw new IOException(ScenePath);
            AssetDatabase.SaveAssets();
            EditorSceneManager.OpenScene(ScenePath);
            Debug.Log("Motion Yard is ready. Press Play and tap Space to watch the bowling demo.");
        }

        [MenuItem("Tools/Kitawolf/Inspect active station")]
        static void Inspect(){
            var y=UnityEngine.Object.FindFirstObjectByType<TrainingYard>();
            if(y && y.Active) Selection.activeGameObject=y.Active.gameObject;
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
