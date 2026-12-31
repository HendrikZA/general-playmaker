using System;
using HutongGames.PlayMaker;
using Kitawolf.PlayMaker1.XR;
using UnityEngine;
using UnityEngine.InputSystem.XR;
using UnityEngine.XR;

internal static class Program
{
    private static int _assertions;
    private static void Assert(bool result, string name)
    {
        _assertions++;
        if (!result) throw new Exception("Failed: " + name);
    }

    private static bool Near(float actual, float expected, float tolerance = 0.001f) =>
        Math.Abs(actual - expected) < tolerance;

    private static PoseSample P(double t, float x=0, float qx=0, float qw=1, int id=1)
        => new PoseSample(id, t, x, 0, 0, qx, 0, 0, qw);

    private static XRController Controller(int id)
    {
        var controller = new XRController { deviceId = id };
        controller.isTracked.isPressed = true;
        controller.trackingState.Value = (int)(InputTrackingState.Position | InputTrackingState.Rotation);
        controller.deviceRotation.Value = Quaternion.identity;
        return controller;
    }

    private static void Pose(XRController controller, double t, float x)
    {
        Time.unscaledTimeAsDouble = t;
        controller.devicePosition.Value = new Vector3(x, 0, 0);
    }

    private static void MotionCases()
    {
        var right = XRController.rightHand = Controller(21);
        var left = XRController.leftHand = Controller(22);
        var tool = new XRToolContact();
        tool.Reset();
        tool.offset.Value = new Vector3(0, 0, 0.5f);
        var offset = tool.offset;
        tool.ball.Value = new Vector3(0.35355f, 0, 0.35355f);
        var ball = tool.ball;
        var hitPoint = tool.point;
        var relative = tool.relativeVelocity;
        tool.contact = new FsmEvent { Name = "contact" };
        void Turn(float degrees, double t)
        {
            float half = degrees * (float)Math.PI / 360;
            right.deviceRotation.Value = new Quaternion(0, (float)Math.Sin(half), 0, (float)Math.Cos(half));
            Time.unscaledTimeAsDouble = t;
            tool.OnUpdate();
        }
        Pose(right, 1, 0);
        tool.OnEnter();
        Turn(90, 1.05);
        Assert(tool.Fsm.Events.Count == 1, "stationary pivot rotating through a ball");
        Assert(hitPoint.Value.z > 0.35f && relative.Value.x > 0, "contact surface and relative motion");
        Turn(90, 1.1);
        Assert(tool.Fsm.Events.Count == 1, "no contact on a stationary miss");
        right.isTracked.isPressed = false;
        Turn(45, 1.15);
        right.isTracked.isPressed = true;
        Turn(0, 1.2);
        Assert(tool.Fsm.Events.Count == 1, "loss cannot bridge a sweep");
        Turn(90, 2.2);
        Assert(tool.Fsm.Events.Count == 1, "long gap cannot bridge a sweep");
        offset.Value = Vector3.zero;
        ball.Value = new Vector3(-0.2f, 0, 0);
        Turn(0, 2.25);
        ball.Value = new Vector3(0.2f, 0, 0);
        Turn(0, 2.3);
        Assert(tool.Fsm.Events.Count == 2 && Near(relative.Value.x, -8), "moving ball relative sweep");
        ball.Value = Vector3.zero;
        Turn(0, 2.35);
        Turn(0, 2.4);
        Assert(tool.Fsm.Events.Count == 3, "persistent overlap only enters once");
        tool.OnExit();

        var phases = new XRWatchSwingPhases();
        phases.Reset();
        phases.direction = XRStrokeDirection.Right;
        phases.timeout.Value = 0.3f;
        phases.backswing = new FsmEvent { Name = "back" };
        phases.forwardSwing = new FsmEvent { Name = "forward" };
        phases.followThrough = new FsmEvent { Name = "follow" };
        void StrokeAt(double t, float x) { Pose(right, t, x); phases.OnUpdate(); }
        Pose(right, 3, 0);
        phases.OnEnter();
        StrokeAt(3.05, -0.18f);
        StrokeAt(3.10, -0.17f);
        Assert(string.Join(",", phases.Fsm.Events) == "back", "jitter below reversal tolerance");
        StrokeAt(3.15, -0.08f);
        StrokeAt(3.20, 0.12f);
        Assert(string.Join(",", phases.Fsm.Events) == "back,forward,follow", "ordered phases");
        StrokeAt(3.25, 0);
        StrokeAt(3.30, -0.2f);
        right.deviceId++;
        StrokeAt(3.35, 0.1f);
        StrokeAt(3.40, 0.2f);
        Assert(phases.Fsm.Events.Count == 4, "device change cancels stroke");
        StrokeAt(3.45, -0.2f);
        StrokeAt(3.65, -0.2f);
        StrokeAt(3.85, 0.2f);
        Assert(phases.Fsm.Events.Count == 5, "phase timeout");
        phases.OnExit();

        left.deviceId = 33;
        var pair = new XRPairedGesture();
        pair.Reset();
        pair.gesture = new FsmEvent { Name = "gesture" };
        void Together(double t, float a, float b)
        {
            Pose(left, t, a);
            Pose(right, t, b);
            pair.OnUpdate();
        }
        Pose(left, 4, 0);
        Pose(right, 4, 0);
        pair.OnEnter();
        Together(4.05, 0, 0);
        Together(4.1, 0.1f, 0);
        Together(4.15, 0.1f, -0.1f);
        Assert(pair.Fsm.Events.Count == 1, "staggered pair inside window");
        Together(4.2, 0.1f, -0.1f);
        Together(4.25, 0.2f, -0.2f);
        Assert(pair.Fsm.Events.Count == 1, "pair cooldown");
        Together(4.45, 0.2f, -0.2f);
        Together(4.65, 0.2f, -0.2f);
        Together(4.70, 0.3f, -0.2f);
        Together(4.90, 0.3f, -0.4f);
        Assert(pair.Fsm.Events.Count == 1, "late second hand");
        Together(4.95, 0.3f, -0.4f);
        Together(5.0, 0.4f, -0.5f);
        Assert(pair.Fsm.Events.Count == 2, "simultaneous rearm");
        left.isTracked.isPressed = false;
        Together(5.1, 0, 0);
        left.isTracked.isPressed = true;
        Together(5.3, 0, 0);
        Together(5.5, 0.3f, -0.3f);
        Assert(pair.Fsm.Events.Count == 2, "both must rest after loss");
        pair.OnExit();

        var path = new XRMotionPath();
        path.Reset();
        path.duration.Value = 0.2f;
        var data = path.path;
        var marker = path.position;
        var error = path.errorMetres;
        path.completed = new FsmEvent { Name = "completed" };
        path.failed = new FsmEvent { Name = "failed" };
        void PathAt(double t, float x) { Pose(right, t, x); path.OnUpdate(); }
        Pose(right, 6, 0);
        path.OnEnter();
        PathAt(6.1, 0.2f);
        PathAt(6.2, 0.4f);
        PathAt(6.3, 0.6f);
        string saved = data.Value;
        Assert(saved.StartsWith("XR1;") && path.Fsm.Events.Count == 1, "bounded recording completes once");
        path.OnExit();
        path.mode = XRPathMode.Replay;
        right.isTracked.isPressed = false;
        Pose(right, 7, 0);
        path.OnEnter();
        PathAt(7.05, 0);
        Assert(Near(marker.Value.x, 0.1f), "interpolated replay without tracking");
        PathAt(7.25, 0);
        Assert(Near(marker.Value.x, 0.4f), "replay endpoint");
        path.OnExit();
        path.mode = XRPathMode.Compare;
        right.isTracked.isPressed = true;
        Pose(right, 8, 1);
        path.OnEnter();
        PathAt(8.1, 1.2f);
        PathAt(8.2, 1.4f);
        Assert(Near(error.Value, 0) && data.Value == saved, "comparison ignores translation");
        path.OnExit();
        Pose(right, 9, 0);
        path.OnEnter();
        PathAt(9.1, -0.2f);
        PathAt(9.2, -0.4f);
        Assert(error.Value > 0.3f, "opposite shape differs");
        path.OnExit();
        path.mode = XRPathMode.Record;
        Pose(right, 10, 0);
        path.OnEnter();
        right.isTracked.isPressed = false;
        PathAt(10.1, 0);
        Assert(data.Value == saved && path.Fsm.Events[4] == "failed", "loss preserves last complete recording");
        path.OnExit();
        // A stationary grip can still draw when the wrist rotates.
        right.isTracked.isPressed = true;
        right.deviceRotation.Value = Quaternion.identity;
        var tip = path.tipOffset;
        tip.Value = new Vector3(0, 0.24f, 0);
        path.mode = XRPathMode.Record;
        Pose(right, 11, 1);
        path.OnEnter();
        Assert(Near(marker.Value.y, 0.24f), "tip starts above grip");
        right.deviceRotation.Value = new Quaternion(0, 0, 0.7071068f, 0.7071068f);
        PathAt(11.1, 1);
        Assert(Near(marker.Value.x, 0.76f) && Near(marker.Value.y, 0), "wrist rotation moves the tip");
        PathAt(11.21, 1);
        path.OnExit();
        path.mode = XRPathMode.Replay;
        Pose(right, 12, 2);
        path.OnEnter();
        PathAt(12.1, 2);
        Assert(Near(marker.Value.x, 0.76f), "replay uses stored tip only once");
        path.OnExit();
        path.mode = XRPathMode.Compare;
        Pose(right, 13, 1);
        path.OnEnter();
        PathAt(13.1, 1);
        PathAt(13.21, 1);
        Assert(error.Value > 0.1f, "different wrist motion changes tip error");
        path.OnExit();
        right.deviceRotation.Value = Quaternion.identity;
        var clip = new TimedStroke();
        Assert(!clip.Decode("XR1;0,0,0,0;0.1,NaN,0,0"), "reject nonfinite path");
        Assert(!clip.Decode("XR1;0,0,0,0;0,1,2,3"), "reject duplicate timestamps");
        Assert(!clip.Decode(new string('x', 20001)), "reject oversized input");
        bool complete = false;
        for (int i = 0; i <= 8000; i++)
            if (!clip.Append(new Frame(XRControllerHand.Right, P(i / 1000.0)), 8, out complete))
                throw new Exception("failed bounded recording");
        Assert(complete && clip.Encode().Split(';').Length <= 257, "bounded at 1000 Hz");
    }

    private static void Main()
    {
        var e = new MotionEstimator();
        Assert(!e.TrySample(P(0), out _), "first sample primes");
        Assert(!e.TrySample(P(0), out _), "duplicate sample rejected");
        Assert(e.TrySample(P(0.1, 0.1f), out var m) && Near(m.Speed, 1) && Near(m.X,1), "known linear speed");
        Assert(e.TrySample(P(0.2, 0.1f, 0, -1), out m) && Near(m.DegreesPerSecond,0), "quaternion sign invariance");
        var s = (float)Math.Sin(Math.PI/8); var c = (float)Math.Cos(Math.PI/8);
        Assert(e.TrySample(P(0.3, 0.1f, s, c), out m) && Near(m.DegreesPerSecond,450,0.01f), "45 degree angular speed");
        Assert(!e.TrySample(P(1, 0.15f), out _), "long gap rejected");
        Assert(e.TrySample(P(1.1, 0.25f), out m) && Near(m.Speed,1), "resumes after gap");
        Assert(!e.TrySample(P(1.2, 3), out _), "recenter jump rejected");
        Assert(!e.TrySample(P(1.3, 3, id:2), out _), "device change re-primes");
        Assert(e.TrySample(P(1.4, 3.1f, id:2), out m) && Near(m.Speed,1), "new device valid");
        Assert(!e.TrySample(P(1.5, float.NaN), out _), "non-finite sample rejected");
        Assert(!e.TrySample(P(1.6, 0), out _), "invalidity clears baseline");
        Assert(!e.TrySample(P(1.7, 0, 0, 0), out _), "zero quaternion rejected");
        Assert(!e.TrySample(P(1.8, 0), out _), "re-prime after bad quaternion");
        Assert(!e.TrySample(P(1.0, 0), out _), "clock reversal rejected");
        Assert(e.TrySample(P(1.1, 0.1f), out m) && Near(m.Speed,1), "clock reversal re-primes");

        var g = new SwingGate();
        Assert(!g.TryTrigger(4,0,2.5f,0.8f,0.3f), "no trigger at state entry when already moving");
        Assert(!g.TryTrigger(0.1f,0.1,2.5f,0.8f,0.3f), "arm below reset");
        Assert(g.TryTrigger(3,0.2,2.5f,0.8f,0.3f), "threshold crossing");
        Assert(!g.TryTrigger(4,0.3,2.5f,0.8f,0.3f), "no repeated held swing");
        Assert(!g.TryTrigger(0.3f,0.31,2.5f,0.8f,0.3f), "rearm");
        Assert(!g.TryTrigger(3,0.32,2.5f,0.8f,0.3f), "cooldown blocks");
        Assert(!g.TryTrigger(4,0.8,2.5f,0.8f,0.3f), "no delayed trigger while held");
        Assert(!g.TryTrigger(0.3f,0.9,2.5f,0.8f,0.3f), "fresh crossing needed");
        Assert(g.TryTrigger(3,1.0,2.5f,0.8f,0.3f), "second swing");
        g.Invalidate();
        Assert(!g.TryTrigger(3,1.5,2.5f,0.8f,0.3f), "tracking loss disarms");
        Assert(!g.TryTrigger(0,1.6,2.5f,0.8f,0.3f), "rearms when stationary");
        Assert(!g.TryTrigger(3,1.7,2.5f,3f,0.3f), "invalid threshold fails closed");

        var right = XRController.rightHand = Controller(10);
        var left = XRController.leftHand = Controller(20);
        Pose(right, 0, 0.25f);
        Pose(left, 0, 0.75f);
        Assert(ControllerSource.Get(XRControllerHand.Right) == right, "explicit right controller");
        Assert(ControllerSource.Get(XRControllerHand.Left) == left, "explicit left controller");
        left.enabled = false;
        Assert(ControllerSource.Get(XRControllerHand.Left) == null, "disabled left not used");
        Assert(ControllerSource.Get((XRControllerHand)42) == null, "invalid hand safe");


        var status = new XRGetControllerStatus();
        status.Reset();
        Assert(status.hand==XRControllerHand.Right && status.everyFrame, "status defaults");
        status.connected = new FsmBool(); status.positionTracked = new FsmBool();
        status.rotationTracked = new FsmBool(); status.deviceName = new FsmString();
        status.OnEnter();
        Assert(status.connected.Value && status.positionTracked.Value && status.rotationTracked.Value &&
             status.deviceName.Value == "Test controller", "status read");
        right.isTracked.isPressed=false; status.OnUpdate();
        Assert(status.connected.Value && !status.positionTracked.Value && !status.rotationTracked.Value, "connected but tracking lost");
        right.isTracked.isPressed=true;

        var oneShot = new XRGetControllerStatus();
        oneShot.Reset(); oneShot.everyFrame=false; oneShot.OnEnter();
        Assert(oneShot.FinishCount == 1,"status optional one-shot completes");

        var pose = new XRGetControllerPose();
        pose.Reset();
        pose.poseValid = new FsmBool(); pose.position = new FsmVector3(); pose.rotation = new FsmQuaternion();
        pose.OnEnter();
        Assert(pose.poseValid.Value && Near(pose.position.Value.x,.25f), "tracked pose");
        right.isTracked.isPressed=false; pose.OnUpdate();
        Assert(!pose.poseValid.Value && Near(pose.position.Value.x,0) && Near(pose.rotation.Value.w,1), "pose cleared on tracking loss");
        right.isTracked.isPressed=true; right.trackingState.Value=(int)InputTrackingState.Rotation;
        pose.OnUpdate();
        Assert(!pose.poseValid.Value,"partial tracking invalidates 6DOF pose");
        right.trackingState.Value=3;
        pose.position.IsNone=true; pose.position.Value=new Vector3(77,0,0); pose.OnUpdate();
        Assert(Near(pose.position.Value.x,77),"unassigned output is not written");

        var tracking = new XROnTrackingChanged();
        tracking.Reset();
        tracking.acquired=new FsmEvent { Name="ACQUIRED" };
        tracking.lost=new FsmEvent { Name="LOST" };
        tracking.OnEnter();
        Assert(tracking.Fsm.Events.Count==0,"no event on initial baseline");
        right.isTracked.isPressed=false; tracking.OnUpdate(); tracking.OnUpdate();
        Assert(tracking.Fsm.Events.Count==1 && tracking.Fsm.Events[0]=="LOST","only one lost event");
        right.isTracked.isPressed=true; tracking.OnUpdate();
        Assert(tracking.Fsm.Events.Count==2 && tracking.Fsm.Events[1]=="ACQUIRED","one acquired event");
        tracking.OnExit(); tracking.OnEnter(); tracking.OnUpdate();
        Assert(tracking.Fsm.Events.Count==2,"no stale tracking event on re-entry");

        var motion = new XRGetControllerMotion();
        motion.Reset(); motion.valid=new FsmBool(); motion.velocity=new FsmVector3();
        motion.speed=new FsmFloat(); motion.angularSpeed=new FsmFloat();
        motion.OnEnter(); Pose(right,0,0); motion.OnUpdate();
        Assert(!motion.valid.Value,"action primes");
        Pose(right,.1,.2f); motion.OnUpdate();
        Assert(motion.valid.Value && Near(motion.speed.Value,2) && Near(motion.velocity.Value.x,2),"action speed");
        right.isTracked.isPressed=false; motion.OnUpdate();
        Assert(!motion.valid.Value && Near(motion.speed.Value,0) && Near(motion.velocity.Value.x,0),"clear motion on loss");
        right.isTracked.isPressed=true; Pose(right,.2,.5f); motion.OnUpdate();
        Assert(!motion.valid.Value,"no stale velocity on reconnection");
        motion.OnExit(); motion.OnEnter(); Pose(right,.3,.9f); motion.OnUpdate();
        Assert(!motion.valid.Value, "no old sample on re-entry");

        var swing = new XROnSwing();
        swing.Reset(); swing.swing=new FsmEvent {Name="SWING"}; swing.speed=new FsmFloat();
        swing.OnEnter(); Pose(right,0,0); swing.OnUpdate();
        Pose(right,.1,.01f); swing.OnUpdate();
        Pose(right,.2,.31f); swing.OnUpdate();
        Assert(swing.Fsm.Events.Count==1 && swing.Fsm.Events[0]=="SWING","action emits swing");
        Pose(right,.3,.61f); swing.OnUpdate();
        Assert(swing.Fsm.Events.Count==1,"action no repeat");
        right.isTracked.isPressed=false; swing.OnUpdate();
        right.isTracked.isPressed=true; Pose(right,.7,2); swing.OnUpdate();
        Assert(swing.Fsm.Events.Count==1,"no false reconnect gesture");

        var haptic = new XRSendHapticPulse();
        haptic.Reset(); haptic.amplitude.Value=2; haptic.duration.Value=8; haptic.sent=new FsmBool();
        InputDevices.Right = new InputDevice {isValid=true, characteristics=InputDeviceCharacteristics.Controller,
            Capabilities=new HapticCapabilities {supportsImpulse=true,numChannels=1}, Accepts=true};
        haptic.OnEnter();
        Assert(haptic.sent.Value && InputDevices.LastPulse.Value.amplitude==1 &&
            InputDevices.LastPulse.Value.duration==2 && haptic.FinishCount==1,"bounded one-shot haptic");
        InputDevices.Right=default; InputDevices.LastPulse=null;
        haptic.OnUpdate();
        Assert(InputDevices.LastPulse==null,"no haptic in update");
        haptic.OnEnter();
        Assert(!haptic.sent.Value && InputDevices.LastPulse==null,"unsupported haptic returns false");
        InputDevices.Right = new InputDevice {isValid=true, characteristics=InputDeviceCharacteristics.Controller,
            Capabilities=new HapticCapabilities {supportsImpulse=true,numChannels=1}, Accepts=false};
        haptic.OnEnter();
        Assert(!haptic.sent.Value,"runtime rejection surfaced");
        MotionCases();
        Console.WriteLine($"PASS: {_assertions} deterministic assertions (core + PM1 API doubles).");
        Console.WriteLine("Actual Unity/PlayMaker integration and headset runtime not tested by this harness.");
    }
}
