using HutongGames.PlayMaker;
using UnityEngine;

namespace Kitawolf.PlayMaker1.XR
{
    [ActionCategory("Kitawolf/XR")]
    [HutongGames.PlayMaker.Tooltip("Detect two directed speed crossings within one time window. Both controllers must slow down to rearm.")]
    public sealed class XRPairedGesture : FsmStateAction
    {
        [HutongGames.PlayMaker.Tooltip("Left controller direction")]
        public XRStrokeDirection leftDirection;

        [HutongGames.PlayMaker.Tooltip("Right controller direction")]
        public XRStrokeDirection rightDirection;

        [RequiredField]
        [HutongGames.PlayMaker.Tooltip("Minimum speed along each direction in metres per second")]
        public FsmFloat speed;

        [RequiredField]
        [HutongGames.PlayMaker.Tooltip("Maximum total speed to rearm")]
        public FsmFloat resetSpeed;

        [RequiredField]
        [HutongGames.PlayMaker.Tooltip("Maximum seconds between the two crossings")]
        public FsmFloat window;

        [RequiredField]
        [HutongGames.PlayMaker.Tooltip("Minimum seconds between events")]
        public FsmFloat cooldown;

        [HutongGames.PlayMaker.Tooltip("Both movements detected")]
        public FsmEvent gesture;

        private PairedStroke detector;
        private double lastTime;

        public override void Reset()
        {
            leftDirection = XRStrokeDirection.Right;
            rightDirection = XRStrokeDirection.Left;
            speed = new FsmFloat { Value = 0.6f };
            resetSpeed = new FsmFloat { Value = 0.2f };
            window = new FsmFloat { Value = 0.15f };
            cooldown = new FsmFloat { Value = 0.4f };
            gesture = null;
        }

        public override void OnEnter()
        {
            detector = new PairedStroke();
            lastTime = double.NegativeInfinity;
            OnUpdate();
        }

        public override void OnExit() => detector = null;

        public override void OnUpdate()
        {
            double now = Time.unscaledTimeAsDouble;
            if (detector == null || now == lastTime) return;
            lastTime = now;
            if (speed == null || speed.IsNone ||
                resetSpeed == null || resetSpeed.IsNone ||
                window == null || window.IsNone ||
                cooldown == null || cooldown.IsNone)
            {
                detector.Reset();
                return;
            }
            if (!Frame.Read(XRControllerHand.Left, now, out var left) ||
                !Frame.Read(XRControllerHand.Right, now, out var right))
            {
                detector.Reset();
                return;
            }
            if (detector.Step(left, right, Frame.Axis(leftDirection), Frame.Axis(rightDirection),
                speed.Value, resetSpeed.Value, window.Value, cooldown.Value))
            {
                if (gesture != null) Fsm.Event(gesture);
            }
        }
    }
}
