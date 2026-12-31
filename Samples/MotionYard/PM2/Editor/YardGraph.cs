using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using HutongGames.PlayMaker;
using Kitawolf.PlayMaker.XR;
using HutongGames.PlayMaker.FSM;
using HutongGames.PlayMaker.Editor;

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

        readonly FsmNode fsm;
        readonly Dictionary<string,StateNode> states=new Dictionary<string,StateNode>();
        readonly Dictionary<string,BaseEvent> events=new Dictionary<string,BaseEvent>();
        readonly Dictionary<string,IVariable> bindings=new Dictionary<string,IVariable>();
        BaseAction action;
        YardGraph(GameObject root)
        {
            link=root.AddComponent<YardLink>();
            link.graph=root.AddComponent<FsmComponent>();
            link.graph.Reset();
            fsm=link.graph.Fsm;
            fsm.InitializeInEditor();
        }
        public void State(string name)
        {
            var node=fsm.AddState(name);
            node.SetPosition(new Vector2(name=="Miss"?790:name=="Interrupted"?430:100+states.Count*220,name=="Miss"||name=="Interrupted"?385:180));
            if(states.Count==0) node.SetAsStartState();
            states.Add(name,node);
        }
        public void Action(string name,string state="Practice")
        {
            current=state;
            var type=Resolve(name);
            if(ActionCategories.GetCategory(type)?.Contains(type,true)!=true)
                throw new InvalidOperationException("Check that you imported the PM2 Runtime folder. PlayMaker couldn't find "+name);
            action=ActionFactory.CreateAction(type,link.graph);
            var list=states[state].ActionList;
            list.AddAction(action,list.Count);
            foreach(var fi in type.GetFields(BindingFlags.NonPublic|BindingFlags.Instance|BindingFlags.DeclaredOnly))
            {
                if(!fi.IsDefined(typeof(SerializeField)) || !fi.FieldType.Name.EndsWith("Ref") || fi.FieldType==typeof(EventRef)) continue;
                var key=fi.Name.Substring(1);
                var dataType=fi.FieldType.GetProperty("Value").PropertyType;
                if(!bindings.TryGetValue(key,out var variable))
                    bindings[key]=variable=fsm.Variables.AddVariable(VariableFactory.CreateVariableForDataType(dataType,key));
                fi.FieldType.GetMethod("SetToVariable").Invoke(fi.GetValue(action),new object[]{variable});
            }
        }
        object Field(string key)=>action.GetType().GetField("_"+key,BindingFlags.NonPublic|BindingFlags.Instance).GetValue(action);
        public void BindBall()
        {
            var centre=fsm.Variables.AddVariable(VariableFactory.CreateVariableForDataType(typeof(Vector3),"ball"));
            ((Vector3Var)Field("ball")).SetToVariable(centre);
        }
        public void Set(string key,object value)
        {
            var field=Field(key);
            if(field is EnumVar e) e.Value=(Enum)Enum.Parse(e.Value.GetType(),(string)value);
            else field.GetType().GetProperty("Value").SetValue(field,value);
        }
        public BaseEvent Edge(string from,string signal,string destination)
        {
            if(!events.TryGetValue(signal,out var e)) events[signal]=e=fsm.AddEvent(signal);
            states[from].AddTransition(states[destination],e);
            return e;
        }
        public void Route(string key,string signal,string destination)
            => ((EventRef)Field(key)).SetEvent(Edge(current,signal,destination));
        void Save() => EditorUtility.SetDirty(link);

    }
}
