using System;
using HutongGames.PlayMaker;
using UnityEngine;

namespace Kitawolf.PlayMaker.XR
{
    [Serializable]
    [ActionCategory("Kitawolf/XR")]
    [ActionDescription("Detect two directed speed crossings within one time window. Both controllers must slow down to rearm.")]
    public sealed class XRPairedGesture : BaseAction
    {
        [SerializeField, BaseType(typeof(XRStrokeDirection)), DefaultValue(XRStrokeDirection.Right)]
        [Tooltip("Left controller direction")]
        private EnumVar _leftDirection = new EnumVar(typeof(XRStrokeDirection));

        [SerializeField, BaseType(typeof(XRStrokeDirection)), DefaultValue(XRStrokeDirection.Left)]
        [Tooltip("Right controller direction")]
        private EnumVar _rightDirection = new EnumVar(typeof(XRStrokeDirection));

        [SerializeField, DefaultValue(0.6f)]
        [Tooltip("Minimum speed along each direction in metres per second")]
        private FloatVar _speed;

        [SerializeField, DefaultValue(0.2f)]
        [Tooltip("Maximum total speed to rearm")]
        private FloatVar _resetSpeed;

        [SerializeField, DefaultValue(0.15f)]
        [Tooltip("Maximum seconds between the two crossings")]
        private FloatVar _window;

        [SerializeField, DefaultValue(0.4f)]
        [Tooltip("Minimum seconds between events")]
        private FloatVar _cooldown;

        [SerializeField]
        [Tooltip("Both movements detected")]
        private EventRef _gesture;

        private PairedStroke detector;
        private double lastTime;

        public override UpdateMode DefaultUpdateMode => UpdateMode.UpdateEveryFrame;
        public override UpdateMode RequiredUpdateModes => UpdateMode.EveryFrame;
        public override UpdateMode AllowedUpdateModes => UpdateMode.UpdateEveryFrame;
        public override bool CanExecute() => CheckParameters(_leftDirection, _rightDirection, _speed, _resetSpeed, _window, _cooldown);
        public override string GetSummary() => "XRPairedGesture";

        public override void OnStart()
        {
            detector = new PairedStroke();
            lastTime = double.NegativeInfinity;
        }

        public override void OnStop() => detector = null;

        public override void Execute()
        {
            double now = Time.unscaledTimeAsDouble;
            if (detector == null || now == lastTime) return;
            lastTime = now;
            if (!Frame.Read(XRControllerHand.Left, now, out var left) ||
                !Frame.Read(XRControllerHand.Right, now, out var right))
            {
                detector.Reset();
                return;
            }
            if (detector.Step(left, right, Frame.Axis(((XRStrokeDirection)_leftDirection.Value)), Frame.Axis(((XRStrokeDirection)_rightDirection.Value)),
                _speed.Value, _resetSpeed.Value, _window.Value, _cooldown.Value))
            {
                SendEvent(_gesture);
            }
        }
    }
}
