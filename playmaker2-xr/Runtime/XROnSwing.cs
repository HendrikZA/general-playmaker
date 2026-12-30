using System;
using HutongGames.PlayMaker;
using UnityEngine;

namespace Kitawolf.PlayMaker.XR
{
    [Serializable]
    [ActionCategory("Kitawolf/XR")]
    [ActionDescription("Send one event when controller linear speed crosses a threshold after slowing down.")]
    public sealed class XROnSwing : BaseAction
    {
        [SerializeField, BaseType(typeof(XRControllerHand)), DefaultValue(XRControllerHand.Right)]
        [Tooltip("Controller to observe.")]
        private EnumVar _hand = new EnumVar(typeof(XRControllerHand));
        [SerializeField, DefaultValue(2.5f), Tooltip("Minimum crossing speed in metres/second.")]
        private FloatVar _triggerSpeed;
        [SerializeField, DefaultValue(0.8f), Tooltip("Speed at or below which the gesture re-arms.")]
        private FloatVar _resetSpeed;
        [SerializeField, DefaultValue(0.3f), Tooltip("Minimum unscaled seconds between events.")]
        private FloatVar _cooldown;
        [SerializeField, Tooltip("Event sent once per detected speed crossing.")]
        private EventRef _swing;
        [SerializeField, OptionalField, WriteOnly, Tooltip("Latest valid estimated speed, zero if unavailable.")]
        private FloatRef _speed;
        private MotionEstimator _estimator;
        private SwingGate _gate;

        public override UpdateMode DefaultUpdateMode => UpdateMode.UpdateEveryFrame;
        public override UpdateMode RequiredUpdateModes => UpdateMode.EveryFrame;
        public override UpdateMode AllowedUpdateModes => UpdateMode.UpdateEveryFrame;
        public override bool CanExecute() => CheckParameters(_hand, _triggerSpeed, _resetSpeed, _cooldown);
        public override string GetSummary() => "Detect {_hand} swing above {_triggerSpeed}";
        public override void OnStart()
        {
            _estimator = new MotionEstimator();
            _gate = new SwingGate();
        }
        public override void OnStop()
        {
            _estimator?.Reset();
            _gate?.Reset();
        }

        public override void Execute()
        {
            if (_estimator == null || _gate == null) OnStart();
            var now = Time.unscaledTimeAsDouble;
            var available = ControllerSource.TryPose(ControllerSource.Get((XRControllerHand)_hand.Value),
                out _, out _, out var sample, now);
            if (!available) _estimator.Reset();
            if (!available || !_estimator.TrySample(sample, out var motion))
            {
                _gate.Invalidate();
                if (_speed.IsAssigned) _speed.Value = 0f;
                return;
            }
            if (_speed.IsAssigned) _speed.Value = motion.Speed;
            if (_gate.TryTrigger(motion.Speed, now, _triggerSpeed.Value, _resetSpeed.Value, _cooldown.Value))
                SendEvent(_swing);
        }
    }
}
