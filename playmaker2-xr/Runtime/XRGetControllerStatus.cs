using System;
using HutongGames.PlayMaker;
using UnityEngine;
using UnityEngine.XR;

namespace Kitawolf.PlayMaker.XR
{
    [Serializable]
    [ActionCategory("Kitawolf/XR")]
    [ActionDescription("Read connection and positional/rotational tracking status for one XR controller.")]
    public sealed class XRGetControllerStatus : BaseAction
    {
        [SerializeField, BaseType(typeof(XRControllerHand)), DefaultValue(XRControllerHand.Right)]
        [Tooltip("Controller to observe.")]
        private EnumVar _hand = new EnumVar(typeof(XRControllerHand));
        [SerializeField, WriteOnly, Tooltip("A matching, enabled controller is present.")]
        private BoolRef _connected;
        [SerializeField, WriteOnly, Tooltip("The runtime reports position tracking.")]
        private BoolRef _positionTracked;
        [SerializeField, WriteOnly, Tooltip("The runtime reports rotation tracking.")]
        private BoolRef _rotationTracked;
        [SerializeField, OptionalField, WriteOnly, Tooltip("Device display name, or empty if unavailable.")]
        private StringRef _deviceName;

        public override UpdateMode DefaultUpdateMode => UpdateMode.UpdateEveryFrame;
        public override bool CanExecute() => CheckParameters(_hand, _connected, _positionTracked, _rotationTracked);
        public override string GetSummary() => "Read {_hand} controller status -> {_connected}";

        public override void Execute()
        {
            var controller = ControllerSource.Get((XRControllerHand)_hand.Value);
            var tracking = ControllerSource.TrackingState(controller);
            _connected.Value = controller != null;
            _positionTracked.Value = (tracking & InputTrackingState.Position) != 0;
            _rotationTracked.Value = (tracking & InputTrackingState.Rotation) != 0;
            if (_deviceName.IsAssigned) _deviceName.Value = controller != null ? controller.displayName : string.Empty;
        }
    }
}
