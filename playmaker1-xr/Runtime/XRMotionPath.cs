using HutongGames.PlayMaker;
using UnityEngine;

namespace Kitawolf.PlayMaker1.XR
{
    [ActionCategory("Kitawolf/XR")]
    [HutongGames.PlayMaker.Tooltip("Record a short tracked path, replay it or compare a new motion to a saved path.")]
    public sealed class XRMotionPath : FsmStateAction
    {
        [HutongGames.PlayMaker.Tooltip("Tracked controller for recording or comparison")]
        public XRControllerHand hand;

        [HutongGames.PlayMaker.Tooltip("Operation for this state")]
        public XRPathMode mode;

        [RequiredField]
        [HutongGames.PlayMaker.Tooltip("Record or compare for 0.1 to 8 seconds")]
        public FsmFloat duration;

        [RequiredField, UIHint(UIHint.Variable)]
        [HutongGames.PlayMaker.Tooltip("FSM string holding one complete XR1 path")]
        public FsmString path;

        [RequiredField, UIHint(UIHint.Variable)]
        [HutongGames.PlayMaker.Tooltip("Current live or replayed tracking-space position")]
        public FsmVector3 position;

        [RequiredField, UIHint(UIHint.Variable)]
        [HutongGames.PlayMaker.Tooltip("Comparison RMS distance in metres or minus one when unavailable")]
        public FsmFloat errorMetres;

        [HutongGames.PlayMaker.Tooltip("Successful end of operation")]
        public FsmEvent completed;

        [HutongGames.PlayMaker.Tooltip("Invalid path or settings or tracking interrupted")]
        public FsmEvent failed;

        [HutongGames.PlayMaker.Tooltip("Tool tip in controller-local metres (up to 3 m). Zero uses the controller origin. Replay uses the saved points.")]
        public FsmVector3 tipOffset;

        private TimedStroke detector;
        private double lastTime;
        private TimedStroke reference;
        private bool done;
        private double begin;
        private XRPathMode operation;

        private void Fail()
        {
            done = true;
            if (failed != null) Fsm.Event(failed);
        }

        public override void Reset()
        {
            hand = XRControllerHand.Right;
            mode = XRPathMode.Record;
            tipOffset = new FsmVector3 { Value = Vector3.zero };
            duration = new FsmFloat { Value = 1f };
            path = new FsmString { UseVariable = true };
            position = new FsmVector3 { UseVariable = true };
            errorMetres = new FsmFloat { UseVariable = true };
            completed = null;
            failed = null;
        }

        public override void OnEnter()
        {
            detector = new TimedStroke();
            lastTime = double.NegativeInfinity;
            reference = null;
            done = false;
            OnUpdate();
        }

        public override void OnExit() => detector = null;

        public override void OnUpdate()
        {
            double now = Time.unscaledTimeAsDouble;
            if (detector == null || now == lastTime) return;
            lastTime = now;
            if (duration == null || duration.IsNone ||
                path == null || path.IsNone ||
                position == null || position.IsNone ||
                errorMetres == null || errorMetres.IsNone)
            {
                if (!done) Fail();
                return;
            }
            if (done) return;
            if (reference == null)
            {
                begin = now;
                operation = mode;
                reference = new TimedStroke();
                errorMetres.Value = -1;
                position.Value = Vector3.zero;
                if (operation != XRPathMode.Record && !reference.Decode(path.Value))
                {
                    Fail();
                    return;
                }
            }
            if (operation != mode)
            {
                Fail();
                return;
            }
            if (operation == XRPathMode.Replay)
            {
                float elapsed = (float)(now - begin);
                position.Value = Frame.To(reference.At(elapsed));
                if (elapsed < reference.Duration) return;
            }
            else
            {
                if ((operation != XRPathMode.Record && operation != XRPathMode.Compare) ||
                    !Frame.Read(hand, now, out var frame,
                        tipOffset == null || tipOffset.IsNone ? default : Frame.From(tipOffset.Value)) ||
                    !detector.Append(frame, duration.Value, out bool complete))
                {
                    Fail();
                    return;
                }
                position.Value = Frame.To(frame.P);
                if (!complete) return;
                if (operation == XRPathMode.Record) path.Value = detector.Encode();
                else errorMetres.Value = detector.Error(reference);
            }
            done = true;
            if (completed != null) Fsm.Event(completed);
        }
    }
}
