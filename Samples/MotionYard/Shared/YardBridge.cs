using UnityEngine;

namespace Kitawolf.Yard
{
    public abstract class YardBridge : MonoBehaviour
    {
        public Transform ball, bat, gate;
        public Transform[] pins;
        public abstract string State { get; }
        public abstract void Begin();
        public abstract object Read(string variable);
    }
}
