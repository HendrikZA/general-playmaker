using System;
using HutongGames.PlayMaker;
using UnityEngine.XR;

namespace Kitawolf.PlayMaker1.XR
{
    [Serializable]
    [ActionCategory("Kitawolf/XR")]
    [HutongGames.PlayMaker.Tooltip("Read connection and positional/rotational tracking status for one XR controller.")]
    public sealed class XRGetControllerStatus : FsmStateAction
    {
        [HutongGames.PlayMaker.Tooltip("Controller to observe.")]
        public XRControllerHand hand;
        [RequiredField, UIHint(UIHint.Variable)]
        [HutongGames.PlayMaker.Tooltip("A matching enabled controller is present.")]
        public FsmBool connected;
        [RequiredField, UIHint(UIHint.Variable)]
        [HutongGames.PlayMaker.Tooltip("The runtime reports position tracking.")]
        public FsmBool positionTracked;
        [RequiredField, UIHint(UIHint.Variable)]
        [HutongGames.PlayMaker.Tooltip("The runtime reports rotation tracking.")]
        public FsmBool rotationTracked;
        [UIHint(UIHint.Variable)]
        [HutongGames.PlayMaker.Tooltip("Device display name, or empty if unavailable.")]
        public FsmString deviceName;
        public bool everyFrame;

        public override void Reset()
        {
            hand = XRControllerHand.Right;
            connected = new FsmBool { UseVariable = true };
            positionTracked = new FsmBool { UseVariable = true };
            rotationTracked = new FsmBool { UseVariable = true };
            deviceName = new FsmString { UseVariable = true };
            everyFrame = true;
        }
        public override void OnEnter() { Read(); if (!everyFrame) Finish(); }
        public override void OnUpdate() { if (everyFrame) Read(); }

        private void Read()
        {
            var device = ControllerSource.Get(hand);
            var tracking = ControllerSource.TrackingState(device);
            if (connected != null && !connected.IsNone) connected.Value = device != null;
            if (positionTracked != null && !positionTracked.IsNone)
                positionTracked.Value = (tracking & InputTrackingState.Position) != 0;
            if (rotationTracked != null && !rotationTracked.IsNone)
                rotationTracked.Value = (tracking & InputTrackingState.Rotation) != 0;
            if (deviceName != null && !deviceName.IsNone)
                deviceName.Value = device != null ? device.displayName : string.Empty;
        }
    }
}
