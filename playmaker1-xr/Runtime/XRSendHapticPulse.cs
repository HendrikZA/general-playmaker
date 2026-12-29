using System;
using HutongGames.PlayMaker;

namespace Kitawolf.PlayMaker1.XR
{
    [Serializable]
    [ActionCategory("Kitawolf/XR")]
    [HutongGames.PlayMaker.Tooltip("Request a single bounded controller vibration.")]
    public sealed class XRSendHapticPulse : FsmStateAction
    {
        public XRControllerHand hand;
        [RequiredField]
        [HutongGames.PlayMaker.Tooltip("Normalized amplitude, clamped to 0–1.")]
        public FsmFloat amplitude;
        [RequiredField]
        [HutongGames.PlayMaker.Tooltip("Requested pulse in seconds, capped at 2.")]
        public FsmFloat duration;
        [RequiredField, UIHint(UIHint.Variable)]
        [HutongGames.PlayMaker.Tooltip("True if the XR subsystem accepted the impulse request.")]
        public FsmBool sent;

        public override void Reset()
        {
            hand = XRControllerHand.Right;
            amplitude = new FsmFloat { Value = 0.5f };
            duration = new FsmFloat { Value = 0.1f };
            sent = new FsmBool { UseVariable = true };
        }
        public override void OnEnter()
        {
            var accepted = amplitude != null && !amplitude.IsNone && duration != null && !duration.IsNone &&
                ControllerSource.TryHaptic(hand, amplitude.Value, duration.Value);
            if (sent != null && !sent.IsNone) sent.Value = accepted;
            Finish();
        }
    }
}
