using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using HutongGames.PlayMaker;
using Kitawolf.PlayMaker1.XR;

namespace Kitawolf.Yard.Editor
{
    internal sealed class YardGraph
    {
        readonly YardLink link;
        string current;
        public static YardLink Create(GameObject root,int station)
        {
            var graph=new YardGraph(root);
            Plan.Wire(graph,station);
            graph.Save();
            EditorUtility.SetDirty(graph.link.graph);
            return graph.link;
        }

        static Type Resolve(string name)
        {
            var sample=typeof(XRGetControllerPose);
            return sample.Assembly.GetType(sample.Namespace+"."+name,true);
        }

        readonly Fsm fsm;
        readonly Dictionary<string,FsmState> states=new Dictionary<string,FsmState>();
        readonly Dictionary<string,NamedVariable> bindings=new Dictionary<string,NamedVariable>();
        readonly List<FsmEvent> events=new List<FsmEvent>();
        FsmStateAction action;
        YardGraph(GameObject root)
        {
            link=root.AddComponent<YardLink>();
            link.graph=root.AddComponent<PlayMakerFSM>();
            PlayMakerFSM.InitInEditor();
            fsm=link.graph.Fsm;
            fsm.InitData();
        }
        public void State(string name)
        {
            if(states.Count==0) fsm.StartState=name;
            states[name]=new FsmState(fsm){
                Name=name,Position=new Rect(name=="Miss"?695:name=="Interrupted"?365:70+states.Count*200,name=="Miss"||name=="Interrupted"?285:120,144,52),
                Actions=Array.Empty<FsmStateAction>(),Transitions=Array.Empty<FsmTransition>()};
        }
        public void Action(string name,string state="Practice")
        {
            current=state;
            var node=states[state];
            action=(FsmStateAction)Activator.CreateInstance(Resolve(name));
            action.Init(node);
            action.Reset();
            foreach(var field in action.GetType().GetFields(BindingFlags.Public|BindingFlags.Instance|BindingFlags.DeclaredOnly))
            {
                if(!(field.GetValue(action) is NamedVariable v) || !v.UseVariable) continue;
                v.SetName(field.Name);
                var target=(NamedVariable)Activator.CreateInstance(field.FieldType);
                target.SetName(field.Name);
                // PM1 flags RequiredField strings with empty initial values in the editor.
                // Record replaces this label before DRAWN can enter Replay.
                if(field.Name=="path" && target is FsmString path)
                {
                    path.Value="Awaiting recording";
                    ((FsmString)v).Value=path.Value;
                }
                bindings[field.Name]=target;
            }
            node.Actions=node.Actions.Append(action).ToArray();
        }
        public void BindBall()
        {
            var input=((XRToolContact)action).ball;
            input.UseVariable=true;
            input.SetName("ball");
            var centre=new FsmVector3();
            centre.SetName("ball");
            bindings["ball"]=centre;
        }
        public void Set(string key,object value)
        {
            var field=action.GetType().GetField(key);
            if(field.FieldType.IsEnum) field.SetValue(action,Enum.Parse(field.FieldType,(string)value));
            else field.FieldType.GetProperty("Value").SetValue(field.GetValue(action),value);
        }
        public FsmEvent Edge(string from,string signal,string destination)
        {
            var e=FsmEvent.GetFsmEvent(signal);
            if(!events.Contains(e)) events.Add(e);
            var node=states[from];
            node.Transitions=node.Transitions.Append(new FsmTransition{FsmEvent=e,ToState=destination}).ToArray();
            return e;
        }
        public void Route(string key,string signal,string destination)
            => action.GetType().GetField(key).SetValue(action,Edge(current,signal,destination));
        void Save()
        {
            var v=fsm.Variables;
            v.BoolVariables=bindings.Values.OfType<FsmBool>().ToArray();
            v.FloatVariables=bindings.Values.OfType<FsmFloat>().ToArray();
            v.Vector3Variables=bindings.Values.OfType<FsmVector3>().ToArray();
            v.QuaternionVariables=bindings.Values.OfType<FsmQuaternion>().ToArray();
            v.StringVariables=bindings.Values.OfType<FsmString>().ToArray();
            fsm.Events=events.ToArray();
            fsm.States=states.Values.ToArray();
            foreach(var state in fsm.States) state.SaveActions();
        }
    }
}
