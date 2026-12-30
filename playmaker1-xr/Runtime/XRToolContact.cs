using HutongGames.PlayMaker;
using UnityEngine;

namespace Kitawolf.PlayMaker1.XR
{
    [ActionCategory("Kitawolf/XR")]
    [HutongGames.PlayMaker.Tooltip("Detect entry of a rotating spherical sweet spot into a moving ball. No forces are applied.")]
    public sealed class XRToolContact : FsmStateAction
    {
        [HutongGames.PlayMaker.Tooltip("Tracked controller")]
        public XRControllerHand hand;

        [RequiredField]
        [HutongGames.PlayMaker.Tooltip("Sweet spot in controller-local metres")]
        public FsmVector3 offset;

        [RequiredField]
        [HutongGames.PlayMaker.Tooltip("Current ball centre in tracking space")]
        public FsmVector3 ball;

        [RequiredField]
        [HutongGames.PlayMaker.Tooltip("Sweet spot radius in metres")]
        public FsmFloat toolRadius;

        [RequiredField]
        [HutongGames.PlayMaker.Tooltip("Ball radius in metres")]
        public FsmFloat ballRadius;

        [RequiredField, UIHint(UIHint.Variable)]
        [HutongGames.PlayMaker.Tooltip("Last contact on ball surface in tracking space")]
        public FsmVector3 point;

        [RequiredField, UIHint(UIHint.Variable)]
        [HutongGames.PlayMaker.Tooltip("Tool minus ball velocity at entry in metres per second")]
        public FsmVector3 relativeVelocity;

        [HutongGames.PlayMaker.Tooltip("First contact after separation")]
        public FsmEvent contact;

        private ToolSweep detector;
        private double lastTime;

        public override void Reset()
        {
            hand = XRControllerHand.Right;
            offset = new FsmVector3 { Value = Vector3.zero };
            ball = new FsmVector3 { Value = Vector3.zero };
            toolRadius = new FsmFloat { Value = 0.05f };
            ballRadius = new FsmFloat { Value = 0.033f };
            point = new FsmVector3 { UseVariable = true };
            relativeVelocity = new FsmVector3 { UseVariable = true };
            contact = null;
        }

        public override void OnEnter()
        {
            detector = new ToolSweep();
            lastTime = double.NegativeInfinity;
            OnUpdate();
        }

        public override void OnExit() => detector = null;

        public override void OnUpdate()
        {
            double now = Time.unscaledTimeAsDouble;
            if (detector == null || now == lastTime) return;
            lastTime = now;
            if (offset == null || offset.IsNone ||
                ball == null || ball.IsNone ||
                toolRadius == null || toolRadius.IsNone ||
                ballRadius == null || ballRadius.IsNone ||
                point == null || point.IsNone ||
                relativeVelocity == null || relativeVelocity.IsNone)
            {
                detector.Reset();
                return;
            }
            if (!Frame.Read(hand, now, out var frame))
            {
                detector.Reset();
                return;
            }
            if (detector.Step(frame, Frame.From(offset.Value), Frame.From(ball.Value), toolRadius.Value, ballRadius.Value,
                out var hit, out var velocity))
            {
                point.Value = Frame.To(hit);
                relativeVelocity.Value = Frame.To(velocity);
                if (contact != null) Fsm.Event(contact);
            }
        }
    }
}
