using System;
using HutongGames.PlayMaker;
using UnityEngine;

namespace Kitawolf.PlayMaker.XR
{
    [Serializable]
    [ActionCategory("Kitawolf/XR")]
    [ActionDescription("Detect entry of a rotating spherical sweet spot into a moving ball. No forces are applied.")]
    public sealed class XRToolContact : BaseAction
    {
        [SerializeField, BaseType(typeof(XRControllerHand)), DefaultValue(XRControllerHand.Right)]
        [Tooltip("Tracked controller")]
        private EnumVar _hand = new EnumVar(typeof(XRControllerHand));

        [SerializeField]
        [Tooltip("Sweet spot in controller-local metres")]
        private Vector3Var _offset;

        [SerializeField]
        [Tooltip("Current ball centre in tracking space")]
        private Vector3Var _ball;

        [SerializeField, DefaultValue(0.05f)]
        [Tooltip("Sweet spot radius in metres")]
        private FloatVar _toolRadius;

        [SerializeField, DefaultValue(0.033f)]
        [Tooltip("Ball radius in metres")]
        private FloatVar _ballRadius;

        [SerializeField, WriteOnly]
        [Tooltip("Last contact on ball surface in tracking space")]
        private Vector3Ref _point;

        [SerializeField, WriteOnly]
        [Tooltip("Tool minus ball velocity at entry in metres per second")]
        private Vector3Ref _relativeVelocity;

        [SerializeField]
        [Tooltip("First contact after separation")]
        private EventRef _contact;

        private ToolSweep detector;
        private double lastTime;

        public override UpdateMode DefaultUpdateMode => UpdateMode.UpdateEveryFrame;
        public override UpdateMode RequiredUpdateModes => UpdateMode.EveryFrame;
        public override UpdateMode AllowedUpdateModes => UpdateMode.UpdateEveryFrame;
        public override bool CanExecute() => CheckParameters(_hand, _offset, _ball, _toolRadius, _ballRadius, _point, _relativeVelocity);
        public override string GetSummary() => "XRToolContact";

        public override void OnStart()
        {
            detector = new ToolSweep();
            lastTime = double.NegativeInfinity;
        }

        public override void OnStop() => detector = null;

        public override void Execute()
        {
            double now = Time.unscaledTimeAsDouble;
            if (detector == null || now == lastTime) return;
            lastTime = now;
            if (!Frame.Read(((XRControllerHand)_hand.Value), now, out var frame))
            {
                detector.Reset();
                return;
            }
            if (detector.Step(frame, Frame.From(_offset.Value), Frame.From(_ball.Value), _toolRadius.Value, _ballRadius.Value,
                out var hit, out var velocity))
            {
                _point.Value = Frame.To(hit);
                _relativeVelocity.Value = Frame.To(velocity);
                SendEvent(_contact);
            }
        }
    }
}
