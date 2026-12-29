using System;
using System.Reflection;
using HutongGames.PlayMaker;
using Kitawolf.PlayMaker.XR;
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

    private static T Bind<T>(BaseAction action, string field, T value)
    {
        var f = action.GetType().GetField(field, BindingFlags.Instance | BindingFlags.NonPublic);
        if (f == null) throw new Exception("Field not found: " + field);
        f.SetValue(action, value);
        return value;
    }

    private static void RightHand(BaseAction action) =>
        Bind(action, "_hand", new EnumVar { Value = XRControllerHand.Right });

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
        RightHand(status);
        var connected = Bind(status,"_connected",new BoolRef());
        var posTracked = Bind(status,"_positionTracked",new BoolRef());
        var rotTracked = Bind(status,"_rotationTracked",new BoolRef());
        var deviceName = Bind(status,"_deviceName",new StringRef());
        status.Execute();
        Assert(connected.Value && posTracked.Value && rotTracked.Value && deviceName.Value == "Test controller", "status read");

        var pose = new XRGetControllerPose();
        RightHand(pose);
        var valid = Bind(pose,"_poseValid",new BoolRef());
        var position = Bind(pose,"_position",new Vector3Ref());
        var rotation = Bind(pose,"_rotation",new QuaternionRef());
        pose.Execute();
        Assert(valid.Value && Near(position.Value.x,.25f), "tracked pose");
        right.isTracked.isPressed = false;
        pose.Execute();
        Assert(!valid.Value && Near(position.Value.x,0) && Near(rotation.Value.w,1), "pose cleared on tracking loss");
        right.isTracked.isPressed = true;
        right.trackingState.Value = (int)InputTrackingState.Rotation;
        pose.Execute();
        Assert(!valid.Value, "partial tracking invalidates 6DOF pose");
        right.trackingState.Value = 3;

        var tracking = new XROnTrackingChanged();
        RightHand(tracking);
        Bind(tracking,"_acquired",new EventRef { Name="ACQUIRED" });
        Bind(tracking,"_lost",new EventRef { Name="LOST" });
        tracking.OnStart(); tracking.Execute();
        Assert(tracking.Events.Count == 0, "no event on initial baseline");
        right.isTracked.isPressed = false; tracking.Execute(); tracking.Execute();
        Assert(tracking.Events.Count == 1 && tracking.Events[0] == "LOST", "one lost event");
        right.isTracked.isPressed = true; tracking.Execute();
        Assert(tracking.Events.Count == 2 && tracking.Events[1] == "ACQUIRED", "one acquired event");
        tracking.OnStop(); tracking.OnStart(); tracking.Execute();
        Assert(tracking.Events.Count == 2, "no stale tracking state on re-entry");

        var motion = new XRGetControllerMotion();
        RightHand(motion);
        var motionValid=Bind(motion,"_valid",new BoolRef());
        var velocity=Bind(motion,"_velocity",new Vector3Ref());
        var speed=Bind(motion,"_speed",new FloatRef());
        Bind(motion,"_angularSpeed",new FloatRef());
        motion.OnStart(); Pose(right,0,0); motion.Execute();
        Assert(!motionValid.Value,"action primes");
        Pose(right,0.1,0.2f); motion.Execute();
        Assert(motionValid.Value && Near(speed.Value,2) && Near(velocity.Value.x,2),"action speed");
        right.isTracked.isPressed=false; motion.Execute();
        Assert(!motionValid.Value && Near(speed.Value,0) && Near(velocity.Value.x,0),"clear motion on tracking loss");
        right.isTracked.isPressed=true; Pose(right,.2,0.5f); motion.Execute();
        Assert(!motionValid.Value,"no stale velocity on reconnection");

        var swing = new XROnSwing();
        RightHand(swing);
        Bind(swing,"_triggerSpeed",new FloatVar { Value=2.5f });
        Bind(swing,"_resetSpeed",new FloatVar { Value=0.8f });
        Bind(swing,"_cooldown",new FloatVar { Value=0.3f });
        Bind(swing,"_swing",new EventRef { Name="SWING" });
        Bind(swing,"_speed",new FloatRef());
        swing.OnStart(); Pose(right,0,0); swing.Execute();
        Pose(right,.1,0.01f); swing.Execute();
        Pose(right,.2,.31f); swing.Execute();
        Assert(swing.Events.Count == 1 && swing.Events[0]=="SWING","action emits swing");
        Pose(right,.3,.61f); swing.Execute();
        Assert(swing.Events.Count==1,"action no repeat");
        right.isTracked.isPressed=false; swing.Execute();
        right.isTracked.isPressed=true; Pose(right,.7,2); swing.Execute();
        Assert(swing.Events.Count==1,"action no false reconnect gesture");

        var haptic = new XRSendHapticPulse();
        RightHand(haptic);
        Bind(haptic,"_amplitude",new FloatVar {Value=2});
        Bind(haptic,"_duration",new FloatVar {Value=8});
        var sent = Bind(haptic,"_sent",new BoolRef());
        InputDevices.Right = new InputDevice {isValid=true, characteristics=InputDeviceCharacteristics.Controller,
            Capabilities=new HapticCapabilities {supportsImpulse=true,numChannels=1}, Accepts=true};
        haptic.Execute();
        Assert(sent.Value && InputDevices.LastPulse.Value.amplitude==1 && InputDevices.LastPulse.Value.duration==2, "bounded haptic");
        InputDevices.Right = default; InputDevices.LastPulse=null; haptic.Execute();
        Assert(!sent.Value && InputDevices.LastPulse==null,"unsupported haptic returns false");
        InputDevices.Right = new InputDevice {isValid=true, characteristics=InputDeviceCharacteristics.Controller,
            Capabilities=new HapticCapabilities {supportsImpulse=true,numChannels=1}, Accepts=false};
        haptic.Execute();
        Assert(!sent.Value, "runtime rejection surfaced");

        Console.WriteLine($"PASS: {_assertions} deterministic assertions (core + API doubles).");
        Console.WriteLine("Unity/PlayMaker integration and real headset runtime are not tested by this harness.");
    }
}
