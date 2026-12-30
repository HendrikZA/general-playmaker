using System;
using HutongGames.PlayMaker;
using UnityEngine;

namespace Kitawolf.PlayMaker.XR
{
    [Serializable]
    [ActionCategory("Kitawolf/XR")]
    [ActionDescription("Read a tracked controller's position and rotation in tracking space.")]
    public sealed class XRGetControllerPose : BaseAction
    {
        [SerializeField, BaseType(typeof(XRControllerHand)), DefaultValue(XRControllerHand.Right)]
        [Tooltip("Controller to observe.")]
        private EnumVar _hand = new EnumVar(typeof(XRControllerHand));
        [SerializeField, WriteOnly, Tooltip("True only when both position and rotation are valid.")]
        private BoolRef _poseValid;
        [SerializeField, WriteOnly, Tooltip("Tracking-space position (metres); zero if invalid.")]
        private Vector3Ref _position;
        [SerializeField, WriteOnly, Tooltip("Tracking-space orientation; identity if invalid.")]
        private QuaternionRef _rotation;

        public override UpdateMode DefaultUpdateMode => UpdateMode.UpdateEveryFrame;
        public override bool CanExecute() => CheckParameters(_hand, _poseValid, _position, _rotation);
        public override string GetSummary() => "Read {_hand} pose -> {_position}, {_rotation}";

        public override void Execute()
        {
            var valid = ControllerSource.TryPose(ControllerSource.Get((XRControllerHand)_hand.Value),
                out var position, out var rotation, out _, Time.unscaledTimeAsDouble);
            _position.Value = position;
            _rotation.Value = rotation;
            _poseValid.Value = valid;
        }
    }
}
