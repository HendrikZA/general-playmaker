using UnityEngine;

namespace Kitawolf.Yard
{
    public abstract class YardBridge : MonoBehaviour
    {
        public Material accent;
        public Transform ballShadow, ball, bat, gate;
        public Transform[] pins;
        public abstract string State { get; }
        public void Begin()=>Send("PRACTICE");
        public abstract void Send(string signal);
        public TextMesh sign;
        public Transform[] oars;
        public Rigidbody body;
        public abstract object Read(string variable);
    }
}
