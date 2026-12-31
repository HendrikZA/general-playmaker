using UnityEngine;
using HutongGames.PlayMaker;

namespace Kitawolf.Yard
{
    public sealed class YardLink : YardBridge
    {
        public PlayMakerFSM graph;
        public override string State => graph.ActiveStateName;
        public override void Send(string signal) => graph.SendEvent(signal);
        public override void SetBall(Vector3 centre) => graph.FsmVariables.GetFsmVector3("ball").Value=centre;
        public override object Read(string variable) => graph.FsmVariables.GetVariable(variable)?.RawValue;
    }
}
