using System;
using HutongGames.PlayMaker;
using UnityEngine;

namespace Kitawolf.PlayMaker.XR
{
    [Serializable]
    [ActionCategory("Kitawolf/XR")]
    [ActionDescription("Watch a stroke along a tracking-space axis. Remain in this state through the stroke.")]
    public sealed class XRWatchSwingPhases : BaseAction
    {
        [SerializeField, BaseType(typeof(XRControllerHand)), DefaultValue(XRControllerHand.Right)]
        [Tooltip("Tracked controller")]
        private EnumVar _hand = new EnumVar(typeof(XRControllerHand));

        [SerializeField, BaseType(typeof(XRStrokeDirection)), DefaultValue(XRStrokeDirection.Forward)]
        [Tooltip("Positive stroke direction in tracking space")]
        private EnumVar _direction = new EnumVar(typeof(XRStrokeDirection));

        [SerializeField, DefaultValue(0.15f)]
        [Tooltip("Metres behind the starting position")]
        private FloatVar _backDistance;

        [SerializeField, DefaultValue(0.04f)]
        [Tooltip("Forward travel from the furthest back point")]
        private FloatVar _reversal;

        [SerializeField, DefaultValue(0.1f)]
        [Tooltip("Metres beyond the starting position")]
        private FloatVar _followDistance;

        [SerializeField, DefaultValue(2f)]
        [Tooltip("Seconds allowed after backswing")]
        private FloatVar _timeout;

        [SerializeField]
        [Tooltip("Back distance reached")]
        private EventRef _backswing;

        [SerializeField]
        [Tooltip("Forward reversal detected")]
        private EventRef _forwardSwing;

        [SerializeField]
        [Tooltip("Forward finish reached")]
        private EventRef _followThrough;

        private Stroke detector;
        private double lastTime;

        public override UpdateMode DefaultUpdateMode => UpdateMode.UpdateEveryFrame;
        public override UpdateMode RequiredUpdateModes => UpdateMode.EveryFrame;
        public override UpdateMode AllowedUpdateModes => UpdateMode.UpdateEveryFrame;
        public override bool CanExecute() => CheckParameters(_hand, _direction, _backDistance, _reversal, _followDistance, _timeout);
        public override string GetSummary() => "XRWatchSwingPhases";

        public override void OnStart()
        {
            detector = new Stroke();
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
            int phase = detector.Step(frame, Frame.Axis(((XRStrokeDirection)_direction.Value)), _backDistance.Value, _reversal.Value, _followDistance.Value, _timeout.Value);
            switch (phase)
            {
                case 1: SendEvent(_backswing); break;
                case 2: SendEvent(_forwardSwing); break;
                case 3: SendEvent(_followThrough); break;
            }
        }
    }
}
