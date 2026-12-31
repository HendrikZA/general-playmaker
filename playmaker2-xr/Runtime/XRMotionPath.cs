using System;
using HutongGames.PlayMaker;
using UnityEngine;

namespace Kitawolf.PlayMaker.XR
{
    [Serializable]
    [ActionCategory("Kitawolf/XR")]
    [ActionDescription("Record a short tracked path, replay it or compare a new motion to a saved path.")]
    public sealed class XRMotionPath : BaseAction
    {
        [SerializeField, BaseType(typeof(XRControllerHand)), DefaultValue(XRControllerHand.Right)]
        [Tooltip("Tracked controller for recording or comparison")]
        private EnumVar _hand = new EnumVar(typeof(XRControllerHand));

        [SerializeField, BaseType(typeof(XRPathMode)), DefaultValue(XRPathMode.Record)]
        [Tooltip("Operation for this state")]
        private EnumVar _mode = new EnumVar(typeof(XRPathMode));

        [SerializeField, DefaultValue(1f)]
        [Tooltip("Record or compare for 0.1 to 8 seconds")]
        private FloatVar _duration;

        [SerializeField]
        [Tooltip("FSM string holding one complete XR1 path")]
        private StringRef _path;

        [SerializeField, WriteOnly]
        [Tooltip("Current live or replayed tracking-space position")]
        private Vector3Ref _position;

        [SerializeField, WriteOnly]
        [Tooltip("Comparison RMS distance in metres or minus one when unavailable")]
        private FloatRef _errorMetres;

        [SerializeField]
        [Tooltip("Successful end of operation")]
        private EventRef _completed;

        [SerializeField]
        [Tooltip("Invalid path or settings or tracking interrupted")]
        private EventRef _failed;

        [SerializeField]
        [Tooltip("Tool tip in controller-local metres (up to 3 m). Zero uses the controller origin. Replay uses the saved points.")]
        private Vector3Var _tipOffset;

        private TimedStroke detector;
        private double lastTime;
        private TimedStroke reference;
        private bool done;
        private double begin;
        private XRPathMode operation;

        private void Fail()
        {
            done = true;
            SendEvent(_failed);
        }

        public override UpdateMode DefaultUpdateMode => UpdateMode.UpdateEveryFrame;
        public override UpdateMode RequiredUpdateModes => UpdateMode.EveryFrame;
        public override UpdateMode AllowedUpdateModes => UpdateMode.UpdateEveryFrame;
        public override bool CanExecute() => CheckParameters(_hand, _mode, _duration, _path, _position, _errorMetres);
        public override string GetSummary() => "XRMotionPath";

        public override void OnStart()
        {
            detector = new TimedStroke();
            lastTime = double.NegativeInfinity;
            reference = null;
            done = false;
        }

        public override void OnStop() => detector = null;

        public override void Execute()
        {
            double now = Time.unscaledTimeAsDouble;
            if (detector == null || now == lastTime) return;
            lastTime = now;
            if (done) return;
            if (reference == null)
            {
                begin = now;
                operation = ((XRPathMode)_mode.Value);
                reference = new TimedStroke();
                _errorMetres.Value = -1;
                _position.Value = Vector3.zero;
                if (operation != XRPathMode.Record && !reference.Decode(_path.Value))
                {
                    Fail();
                    return;
                }
            }
            if (operation != ((XRPathMode)_mode.Value))
            {
                Fail();
                return;
            }
            if (operation == XRPathMode.Replay)
            {
                float elapsed = (float)(now - begin);
                _position.Value = Frame.To(reference.At(elapsed));
                if (elapsed < reference.Duration) return;
            }
            else
            {
                if ((operation != XRPathMode.Record && operation != XRPathMode.Compare) ||
                    !Frame.Read(((XRControllerHand)_hand.Value), now, out var frame,
                        _tipOffset is null ? default : Frame.From(_tipOffset.Value)) ||
                    !detector.Append(frame, _duration.Value, out bool complete))
                {
                    Fail();
                    return;
                }
                _position.Value = Frame.To(frame.P);
                if (!complete) return;
                if (operation == XRPathMode.Record) _path.Value = detector.Encode();
                else _errorMetres.Value = detector.Error(reference);
            }
            done = true;
            SendEvent(_completed);
        }
    }
}
