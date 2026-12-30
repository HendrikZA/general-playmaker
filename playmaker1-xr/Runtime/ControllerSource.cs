using UnityEngine;
using UnityEngine.InputSystem.XR;
using UnityEngine.XR;

namespace Kitawolf.PlayMaker1.XR
{
    public enum XRControllerHand { Left, Right }

    internal static class ControllerSource
    {
        internal static XRController Get(XRControllerHand hand)
        {
            XRController controller;
            switch (hand)
            {
                case XRControllerHand.Left: controller = XRController.leftHand; break;
                case XRControllerHand.Right: controller = XRController.rightHand; break;
                default: return null;
            }
            return controller != null && controller.added && controller.enabled ? controller : null;
        }

        internal static InputTrackingState TrackingState(XRController controller)
        {
            if (controller == null || !controller.isTracked.isPressed)
                return InputTrackingState.None;
            return (InputTrackingState)controller.trackingState.ReadValue();
        }

        internal static bool TryPose(XRController controller, out Vector3 position,
            out Quaternion rotation, out PoseSample sample, double time)
        {
            position = Vector3.zero;
            rotation = Quaternion.identity;
            sample = default;
            const InputTrackingState required = InputTrackingState.Position | InputTrackingState.Rotation;
            if ((TrackingState(controller) & required) != required) return false;

            var p = controller.devicePosition.ReadValue();
            var q = controller.deviceRotation.ReadValue();
            var candidate = new PoseSample(controller.deviceId, time, p.x, p.y, p.z, q.x, q.y, q.z, q.w);
            if (!candidate.IsValid) return false;

            position = p;
            rotation = q.normalized;
            sample = candidate;
            return true;
        }

        internal static bool TryHaptic(XRControllerHand hand, float amplitude, float duration)
        {
            if (Get(hand) == null || !PoseSample.Finite(amplitude) ||
                !PoseSample.Finite(duration) || amplitude <= 0 || duration <= 0)
                return false;

            // The XR subsystem exposes a capability-checked impulse API. It may reject
            // the request on runtimes without device-based haptics.
            var node = hand == XRControllerHand.Left ? XRNode.LeftHand : XRNode.RightHand;
            var device = InputDevices.GetDeviceAtXRNode(node);
            if (!device.isValid ||
                (device.characteristics & InputDeviceCharacteristics.Controller) == 0 ||
                !device.TryGetHapticCapabilities(out var capabilities) ||
                !capabilities.supportsImpulse || capabilities.numChannels == 0)
                return false;
            return device.SendHapticImpulse(0, Mathf.Clamp01(amplitude), Mathf.Min(duration, 2f));
        }
    }
}
