using UnityEngine;
using HutongGames.PlayMaker;

namespace Kitawolf.Yard
{
    public sealed class YardLink : YardBridge
    {
        public FsmComponent graph;
        public override string State => graph.Fsm.GetPrimaryActiveLeafState()?.Name;
        public override void Send(string signal) => graph.SendEvent(signal);
        public override object Read(string variable) => graph.Fsm.Variables.FindVariableByName(variable)?.GetValue();
    }
}
