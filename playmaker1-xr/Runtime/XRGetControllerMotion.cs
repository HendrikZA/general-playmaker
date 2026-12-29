using System;
using HutongGames.PlayMaker;
using UnityEngine;

namespace Kitawolf.PlayMaker1.XR
{
    [Serializable]
    [ActionCategory("Kitawolf/XR")]
    [HutongGames.PlayMaker.Tooltip("Estimate tracking-space linear and angular motion from successive valid controller poses.")]
    public sealed class XRGetControllerMotion : FsmStateAction
    {
        public XRControllerHand hand;
        [RequiredField, UIHint(UIHint.Variable)]
        [HutongGames.PlayMaker.Tooltip("True when a fresh continuous motion sample is available.")]
        public FsmBool valid;
        [RequiredField, UIHint(UIHint.Variable)]
        [HutongGames.PlayMaker.Tooltip("Estimated linear velocity in tracking-space metres/second.")]
        public FsmVector3 velocity;
        [RequiredField, UIHint(UIHint.Variable)]
        [HutongGames.PlayMaker.Tooltip("Estimated speed in metres/second.")]
        public FsmFloat speed;
        [UIHint(UIHint.Variable)]
        [HutongGames.PlayMaker.Tooltip("Estimated rotational speed in degrees/second.")]
        public FsmFloat angularSpeed;
        private MotionEstimator _estimator;

        public override void Reset()
        {
            hand = XRControllerHand.Right;
            valid = new FsmBool { UseVariable = true };
            velocity = new FsmVector3 { UseVariable = true };
            speed = new FsmFloat { UseVariable = true };
            angularSpeed = new FsmFloat { UseVariable = true };
        }
        public override void OnEnter() { _estimator = new MotionEstimator(); Write(false, default); }
        public override void OnExit() => _estimator?.Reset();

        public override void OnUpdate()
        {
            if (_estimator == null) _estimator = new MotionEstimator();
            var available = ControllerSource.TryPose(ControllerSource.Get(hand),
                out _, out _, out var sample, Time.unscaledTimeAsDouble);
            MotionReading motion = default;
            if (!available) _estimator.Reset();
            Write(available && _estimator.TrySample(sample, out motion), motion);
        }

        private void Write(bool isValid, MotionReading motion)
        {
            if (velocity != null && !velocity.IsNone)
                velocity.Value = isValid ? new Vector3(motion.X, motion.Y, motion.Z) : Vector3.zero;
            if (speed != null && !speed.IsNone) speed.Value = isValid ? motion.Speed : 0f;
            if (angularSpeed != null && !angularSpeed.IsNone)
                angularSpeed.Value = isValid ? motion.DegreesPerSecond : 0f;
            if (valid != null && !valid.IsNone) valid.Value = isValid;
        }
    }
}
