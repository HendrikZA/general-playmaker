using System;
using HutongGames.PlayMaker;
using UnityEngine.XR;

namespace Kitawolf.PlayMaker1.XR
{
    [Serializable]
    [ActionCategory("Kitawolf/XR")]
    [HutongGames.PlayMaker.Tooltip("Send events when a controller gains or loses full pose tracking.")]
    public sealed class XROnTrackingChanged : FsmStateAction
    {
        public XRControllerHand hand;
        [HutongGames.PlayMaker.Tooltip("Event sent when position and rotation tracking return.")]
        public FsmEvent acquired;
        [HutongGames.PlayMaker.Tooltip("Event sent when either position or rotation tracking is lost.")]
        public FsmEvent lost;
        private bool _hasBaseline, _wasTracked;
        private XRControllerHand _previousHand;

        public override void Reset() { hand = XRControllerHand.Right; acquired = null; lost = null; }
        public override void OnEnter() { _hasBaseline = false; Observe(); }
        public override void OnExit() => _hasBaseline = false;
        public override void OnUpdate() => Observe();

        private void Observe()
        {
            const InputTrackingState fullPose = InputTrackingState.Position | InputTrackingState.Rotation;
            var tracked = (ControllerSource.TrackingState(ControllerSource.Get(hand)) & fullPose) == fullPose;
            if (!_hasBaseline || hand != _previousHand)
            {
                _previousHand = hand;
                _wasTracked = tracked;
                _hasBaseline = true;
                return;
            }
            if (tracked == _wasTracked) return;
            _wasTracked = tracked;
            var evt = tracked ? acquired : lost;
            if (evt != null) Fsm.Event(evt);
        }
    }
}
