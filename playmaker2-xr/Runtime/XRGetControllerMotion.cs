using System;
using HutongGames.PlayMaker;
using UnityEngine;

namespace Kitawolf.PlayMaker.XR
{
    [Serializable]
    [ActionCategory("Kitawolf/XR")]
    [ActionDescription("Estimate tracking-space linear and angular motion from successive valid controller poses.")]
    public sealed class XRGetControllerMotion : BaseAction
    {
        [SerializeField, BaseType(typeof(XRControllerHand)), DefaultValue(XRControllerHand.Right)]
        [Tooltip("Controller to observe.")]
        private EnumVar _hand = new EnumVar(typeof(XRControllerHand));
        [SerializeField, WriteOnly, Tooltip("True when a fresh, continuous motion sample is available.")]
        private BoolRef _valid;
        [SerializeField, WriteOnly, Tooltip("Estimated linear velocity in tracking-space metres/second.")]
        private Vector3Ref _velocity;
        [SerializeField, WriteOnly, Tooltip("Estimated speed in metres/second.")]
        private FloatRef _speed;
        [SerializeField, OptionalField, WriteOnly, Tooltip("Estimated rotational speed in degrees/second.")]
        private FloatRef _angularSpeed;
        private MotionEstimator _estimator;

        public override UpdateMode DefaultUpdateMode => UpdateMode.UpdateEveryFrame;
        public override UpdateMode RequiredUpdateModes => UpdateMode.EveryFrame;
        public override UpdateMode AllowedUpdateModes => UpdateMode.UpdateEveryFrame;
        public override bool CanExecute() => CheckParameters(_hand, _valid, _velocity, _speed);
        public override string GetSummary() => "Read {_hand} motion -> {_speed}";
        public override void OnStart() => _estimator = new MotionEstimator();
        public override void OnStop() => _estimator?.Reset();

        public override void Execute()
        {
            if (_estimator == null) _estimator = new MotionEstimator();
            var available = ControllerSource.TryPose(ControllerSource.Get((XRControllerHand)_hand.Value),
                out _, out _, out var sample, Time.unscaledTimeAsDouble);
            MotionReading motion = default;
            if (!available) _estimator.Reset();
            var valid = available && _estimator.TrySample(sample, out motion);
            _velocity.Value = valid ? new Vector3(motion.X, motion.Y, motion.Z) : Vector3.zero;
            _speed.Value = valid ? motion.Speed : 0f;
            if (_angularSpeed.IsAssigned) _angularSpeed.Value = valid ? motion.DegreesPerSecond : 0f;
            _valid.Value = valid;
        }
    }
}
