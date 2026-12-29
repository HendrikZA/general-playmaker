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
        Console.WriteLine($"PASS: {_assertions} deterministic assertions (core + PM1 API doubles).");
        Console.WriteLine("Actual Unity/PlayMaker integration and headset runtime not tested by this harness.");
    }
}
