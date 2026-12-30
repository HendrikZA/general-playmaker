using UnityEngine;
using HutongGames.PlayMaker;

namespace Kitawolf.Yard
{
    public sealed class YardLink : YardBridge
    {
        public PlayMakerFSM graph;
        public override string State => graph.ActiveStateName;
        public override void Begin() => graph.SendEvent("PRACTICE");
        public override object Read(string variable) => graph.FsmVariables.GetVariable(variable)?.RawValue;
    }
}
