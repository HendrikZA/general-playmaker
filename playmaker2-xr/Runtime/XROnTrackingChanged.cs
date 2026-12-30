using System;
using HutongGames.PlayMaker;
using UnityEngine;
using UnityEngine.XR;

namespace Kitawolf.PlayMaker.XR
{
    [Serializable]
    [ActionCategory("Kitawolf/XR")]
    [ActionDescription("Send an event when a controller gains or loses full pose tracking.")]
    public sealed class XROnTrackingChanged : BaseAction
    {
        [SerializeField, BaseType(typeof(XRControllerHand)), DefaultValue(XRControllerHand.Right)]
        [Tooltip("Controller to observe.")]
        private EnumVar _hand = new EnumVar(typeof(XRControllerHand));
        [SerializeField, Tooltip("Event sent when position and rotation tracking return.")]
        private EventRef _acquired;
        [SerializeField, Tooltip("Event sent when either position or rotation tracking is lost.")]
        private EventRef _lost;
        private bool _hasBaseline, _wasTracked;
        private XRControllerHand _previousHand;

        public override UpdateMode DefaultUpdateMode => UpdateMode.UpdateEveryFrame;
        public override UpdateMode RequiredUpdateModes => UpdateMode.EveryFrame;
        public override UpdateMode AllowedUpdateModes => UpdateMode.UpdateEveryFrame;
        public override bool CanExecute() => CheckParameters(_hand);
        public override string GetSummary() => "Watch {_hand} tracking";
        public override void OnStart() => _hasBaseline = false;
        public override void OnStop() => _hasBaseline = false;

        public override void Execute()
        {
            var hand = (XRControllerHand)_hand.Value;
            const InputTrackingState fullPose = InputTrackingState.Position | InputTrackingState.Rotation;
            var tracked = (ControllerSource.TrackingState(ControllerSource.Get(hand)) & fullPose) == fullPose;

            // Establish the baseline on state entry (or hand change) without a false event.
            if (!_hasBaseline || hand != _previousHand)
            {
                _previousHand = hand;
                _wasTracked = tracked;
                _hasBaseline = true;
                return;
            }
            if (tracked == _wasTracked) return;
            _wasTracked = tracked;
            if (tracked) SendEvent(_acquired);
            else SendEvent(_lost);
        }
    }
}
