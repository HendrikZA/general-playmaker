using System;
using HutongGames.PlayMaker;
using UnityEngine;

namespace Kitawolf.PlayMaker1.XR
{
    [Serializable]
    [ActionCategory("Kitawolf/XR")]
    [HutongGames.PlayMaker.Tooltip("Read a tracked controller's position and rotation in tracking space.")]
    public sealed class XRGetControllerPose : FsmStateAction
    {
        public XRControllerHand hand;
        [RequiredField, UIHint(UIHint.Variable)]
        [HutongGames.PlayMaker.Tooltip("True only when both position and rotation are valid.")]
        public FsmBool poseValid;
        [RequiredField, UIHint(UIHint.Variable)]
        [HutongGames.PlayMaker.Tooltip("Tracking-space position (metres); zero if invalid.")]
        public FsmVector3 position;
        [RequiredField, UIHint(UIHint.Variable)]
        [HutongGames.PlayMaker.Tooltip("Tracking-space orientation; identity if invalid.")]
        public FsmQuaternion rotation;
        public bool everyFrame;

        public override void Reset()
        {
            hand = XRControllerHand.Right;
            poseValid = new FsmBool { UseVariable = true };
            position = new FsmVector3 { UseVariable = true };
            rotation = new FsmQuaternion { UseVariable = true };
            everyFrame = true;
        }
        public override void OnEnter() { Read(); if (!everyFrame) Finish(); }
        public override void OnUpdate() { if (everyFrame) Read(); }

        private void Read()
        {
            var valid = ControllerSource.TryPose(ControllerSource.Get(hand),
                out var p, out var q, out _, Time.unscaledTimeAsDouble);
            if (position != null && !position.IsNone) position.Value = p;
            if (rotation != null && !rotation.IsNone) rotation.Value = q;
            if (poseValid != null && !poseValid.IsNone) poseValid.Value = valid;
        }
    }
}
