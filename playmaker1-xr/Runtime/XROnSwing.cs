using System;
using HutongGames.PlayMaker;
using UnityEngine;

namespace Kitawolf.PlayMaker1.XR
{
    [Serializable]
    [ActionCategory("Kitawolf/XR")]
    [HutongGames.PlayMaker.Tooltip("Send one event when controller linear speed crosses a threshold after slowing down.")]
    public sealed class XROnSwing : FsmStateAction
    {
        public XRControllerHand hand;
        [RequiredField]
        [HutongGames.PlayMaker.Tooltip("Minimum crossing speed in metres/second.")]
        public FsmFloat triggerSpeed;
        [RequiredField]
        [HutongGames.PlayMaker.Tooltip("Speed at or below which the gesture re-arms.")]
        public FsmFloat resetSpeed;
        [RequiredField]
        [HutongGames.PlayMaker.Tooltip("Minimum unscaled seconds between events.")]
        public FsmFloat cooldown;
        [HutongGames.PlayMaker.Tooltip("Event sent once per detected speed crossing.")]
        public FsmEvent swing;
        [UIHint(UIHint.Variable)]
        [HutongGames.PlayMaker.Tooltip("Latest valid estimated speed, zero if unavailable.")]
        public FsmFloat speed;
        private MotionEstimator _estimator;
        private SwingGate _gate;

        public override void Reset()
        {
            hand = XRControllerHand.Right;
            triggerSpeed = new FsmFloat { Value = 2.5f };
            resetSpeed = new FsmFloat { Value = 0.8f };
            cooldown = new FsmFloat { Value = 0.3f };
            swing = null;
            speed = new FsmFloat { UseVariable = true };
        }
        public override void OnEnter()
        {
            _estimator = new MotionEstimator();
            _gate = new SwingGate();
            StoreSpeed(0f);
        }
        public override void OnExit()
        {
            _estimator?.Reset();
            _gate?.Reset();
            // Preserve the last valid crossing speed for the next FSM state to consume.
        }

        public override void OnUpdate()
        {
            if (_estimator == null || _gate == null) OnEnter();
            var now = Time.unscaledTimeAsDouble;
            var available = ControllerSource.TryPose(ControllerSource.Get(hand),
                out _, out _, out var sample, now);
            if (!available) _estimator.Reset();
            if (!available || !_estimator.TrySample(sample, out var motion))
            {
                _gate.Invalidate();
                StoreSpeed(0f);
                return;
            }
            StoreSpeed(motion.Speed);
            if (triggerSpeed == null || triggerSpeed.IsNone || resetSpeed == null || resetSpeed.IsNone ||
                cooldown == null || cooldown.IsNone) { _gate.Invalidate(); return; }
            if (_gate.TryTrigger(motion.Speed, now, triggerSpeed.Value, resetSpeed.Value, cooldown.Value) && swing != null)
                Fsm.Event(swing);
        }

        private void StoreSpeed(float value)
        {
            if (speed != null && !speed.IsNone) speed.Value = value;
        }
    }
}
