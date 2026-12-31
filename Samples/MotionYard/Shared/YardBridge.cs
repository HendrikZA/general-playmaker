using UnityEngine;

namespace Kitawolf.Yard
{
    public abstract class YardBridge : MonoBehaviour
    {
        public Material accent;
        public TextMesh meter, navigation;
        public Transform dock;
        public Transform[] lights, instruments;
        public LineRenderer pattern;
        public abstract void SetBall(Vector3 centre);
        public Transform ballShadow, ball, bat, gate;
        public Transform[] pins;
        public abstract string State { get; }
        public void Begin()=>Send("PRACTICE");
        public abstract void Send(string signal);
        public TextMesh sign;
        public Transform[] oars;
        public YardOar[] levers;
        public Transform replayDot;
        public Rigidbody body;
        public abstract object Read(string variable);
    }
}
