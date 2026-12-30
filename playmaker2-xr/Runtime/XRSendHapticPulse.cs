using System;
using HutongGames.PlayMaker;
using UnityEngine;

namespace Kitawolf.PlayMaker.XR
{
    [Serializable]
    [ActionCategory("Kitawolf/XR")]
    [ActionDescription("Request one bounded controller vibration using the XR device haptic capability.")]
    public sealed class XRSendHapticPulse : BaseAction
    {
        [SerializeField, BaseType(typeof(XRControllerHand)), DefaultValue(XRControllerHand.Right)]
        [Tooltip("Controller to vibrate.")]
        private EnumVar _hand = new EnumVar(typeof(XRControllerHand));
        [SerializeField, DefaultValue(0.5f), VarRange(0, 1), Tooltip("Normalized amplitude, clamped to 0–1.")]
        private FloatVar _amplitude;
        [SerializeField, DefaultValue(0.1f), VarRange(0, 2), Tooltip("Requested pulse in seconds, capped at 2.")]
        private FloatVar _duration;
        [SerializeField, WriteOnly, Tooltip("True if the XR subsystem accepted the impulse request.")]
        private BoolRef _sent;

        public override UpdateMode AllowedUpdateModes => UpdateMode.Update;
        public override bool CanExecute() => CheckParameters(_hand, _amplitude, _duration, _sent);
        public override string GetSummary() => "Pulse {_hand} controller for {_duration}s";

        public override void Execute()
        {
            _sent.Value = ControllerSource.TryHaptic((XRControllerHand)_hand.Value, _amplitude.Value, _duration.Value);
        }
    }
}
