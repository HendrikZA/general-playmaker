using UnityEngine;

namespace Kitawolf.Yard
{
    // Added to the live ball and pins only. The lane and backstop are static.
    public sealed class LaneSound : MonoBehaviour
    {
        public YardAudio mix;
        public Rigidbody ball;
        public bool isBall;

        void OnCollisionEnter(Collision hit)
        {
            if (!isBall) mix.Pin(transform.position, hit.relativeVelocity.magnitude, hit.rigidbody == ball);
            else if (!hit.rigidbody && hit.contactCount > 0 && hit.GetContact(0).normal.y > .6f)
                mix.Lane(transform.position, Mathf.Abs(hit.relativeVelocity.y));
        }

        void OnCollisionStay(Collision hit)
        {
            if (isBall && !hit.rigidbody && hit.contactCount > 0 && hit.GetContact(0).normal.y > .6f)
                mix.Lane(transform.position, 0);
        }
    }
}
