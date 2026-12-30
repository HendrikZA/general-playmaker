using HutongGames.PlayMaker;
using UnityEngine;

namespace Kitawolf.PlayMaker1.XR
{
    [ActionCategory("Kitawolf/XR")]
    [HutongGames.PlayMaker.Tooltip("Watch a stroke along a tracking-space axis. Remain in this state through the stroke.")]
    public sealed class XRWatchSwingPhases : FsmStateAction
    {
        [HutongGames.PlayMaker.Tooltip("Tracked controller")]
        public XRControllerHand hand;

        [HutongGames.PlayMaker.Tooltip("Positive stroke direction in tracking space")]
        public XRStrokeDirection direction;

        [RequiredField]
        [HutongGames.PlayMaker.Tooltip("Metres behind the starting position")]
        public FsmFloat backDistance;

        [RequiredField]
        [HutongGames.PlayMaker.Tooltip("Forward travel from the furthest back point")]
        public FsmFloat reversal;

        [RequiredField]
        [HutongGames.PlayMaker.Tooltip("Metres beyond the starting position")]
        public FsmFloat followDistance;

        [RequiredField]
        [HutongGames.PlayMaker.Tooltip("Seconds allowed after backswing")]
        public FsmFloat timeout;

        [HutongGames.PlayMaker.Tooltip("Back distance reached")]
        public FsmEvent backswing;

        [HutongGames.PlayMaker.Tooltip("Forward reversal detected")]
        public FsmEvent forwardSwing;

        [HutongGames.PlayMaker.Tooltip("Forward finish reached")]
        public FsmEvent followThrough;

        private Stroke detector;
        private double lastTime;

        public override void Reset()
        {
            hand = XRControllerHand.Right;
            direction = XRStrokeDirection.Forward;
            backDistance = new FsmFloat { Value = 0.15f };
            reversal = new FsmFloat { Value = 0.04f };
            followDistance = new FsmFloat { Value = 0.1f };
            timeout = new FsmFloat { Value = 2f };
            backswing = null;
            forwardSwing = null;
            followThrough = null;
        }

        public override void OnEnter()
        {
            detector = new Stroke();
            lastTime = double.NegativeInfinity;
            OnUpdate();
        }

        public override void OnExit() => detector = null;

        public override void OnUpdate()
        {
            double now = Time.unscaledTimeAsDouble;
            if (detector == null || now == lastTime) return;
            lastTime = now;
            if (backDistance == null || backDistance.IsNone ||
                reversal == null || reversal.IsNone ||
                followDistance == null || followDistance.IsNone ||
                timeout == null || timeout.IsNone)
            {
                detector.Reset();
                return;
            }
            if (!Frame.Read(hand, now, out var frame))
            {
                detector.Reset();
                return;
            }
            int phase = detector.Step(frame, Frame.Axis(direction), backDistance.Value, reversal.Value, followDistance.Value, timeout.Value);
            switch (phase)
            {
                case 1: if (backswing != null) Fsm.Event(backswing); break;
                case 2: if (forwardSwing != null) Fsm.Event(forwardSwing); break;
                case 3: if (followThrough != null) Fsm.Event(followThrough); break;
            }
        }
    }
}
