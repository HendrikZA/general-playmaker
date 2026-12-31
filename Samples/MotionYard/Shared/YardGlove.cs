using UnityEngine;

namespace Kitawolf.Yard
{
    // Controller animation, not optical hand tracking. The anchor stays at the grip pose.
    public sealed class YardGlove : MonoBehaviour
    {
        public Transform[] joints = new Transform[12];
        public Transform thumb, tip;
        public int side;
        float curl, point;

        public void Pose(float squeeze, float trigger)
        {
            float step = 10 * Time.unscaledDeltaTime;
            curl = Mathf.MoveTowards(curl, Mathf.Clamp01(squeeze), step);
            point = Mathf.MoveTowards(point, Mathf.Clamp01(Mathf.Max(trigger, squeeze)), step);
            for (int finger = 0; finger < 4; finger++)
            {
                float amount = finger == 0 ? point : curl;
                float spread = (finger - 1.4f) * 4 * (1 - amount);
                int i = finger * 3;
                float baseAngle = Mathf.Lerp(8 + finger * 4, 64 + finger * 3, amount);
                joints[i].localRotation = Quaternion.Euler(spread, -side * baseAngle, 0);
                joints[i+1].localRotation = Quaternion.Euler(0, -side * Mathf.Lerp(14, 77, amount), 0);
                joints[i+2].localRotation = Quaternion.Euler(0, -side * Mathf.Lerp(9, 50, amount), 0);
            }
            thumb.localRotation = Quaternion.Euler(Mathf.Lerp(-28, 22, curl), -side * 52, 0);
            tip.localRotation = Quaternion.Euler(Mathf.Lerp(8, 31, curl), side * 24, 0);
        }
    }
}
