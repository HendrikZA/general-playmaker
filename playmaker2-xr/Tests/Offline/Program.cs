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

    private static void MotionCases()
    {
        var right = XRController.rightHand = Controller(21);
        var left = XRController.leftHand = Controller(22);
        var tool = new XRToolContact();
        Bind(tool, "_hand", new EnumVar { Value = XRControllerHand.Right });
        var offset = Bind(tool, "_offset", new Vector3Var { Value = new Vector3(0, 0, 0.5f) });
        var ball = Bind(tool, "_ball", new Vector3Var { Value = new Vector3(0.35355f, 0, 0.35355f) });
        Bind(tool, "_toolRadius", new FloatVar { Value = 0.05f });
        Bind(tool, "_ballRadius", new FloatVar { Value = 0.033f });
        var hitPoint = Bind(tool, "_point", new Vector3Ref());
        var relative = Bind(tool, "_relativeVelocity", new Vector3Ref());
        Bind(tool, "_contact", new EventRef { Name = "contact" });
        void Turn(float degrees, double t)
        {
            float half = degrees * (float)Math.PI / 360;
            right.deviceRotation.Value = new Quaternion(0, (float)Math.Sin(half), 0, (float)Math.Cos(half));
            Time.unscaledTimeAsDouble = t;
            tool.Execute();
        }
        Pose(right, 1, 0);
        tool.OnStart(); tool.Execute();
        Turn(90, 1.05);
        Assert(tool.Events.Count == 1, "stationary pivot rotating through a ball");
        Assert(hitPoint.Value.z > 0.35f && relative.Value.x > 0, "contact surface and relative motion");
        Turn(90, 1.1);
        Assert(tool.Events.Count == 1, "no contact on a stationary miss");
        right.isTracked.isPressed = false;
        Turn(45, 1.15);
        right.isTracked.isPressed = true;
        Turn(0, 1.2);
        Assert(tool.Events.Count == 1, "loss cannot bridge a sweep");
        Turn(90, 2.2);
        Assert(tool.Events.Count == 1, "long gap cannot bridge a sweep");
        offset.Value = Vector3.zero;
        ball.Value = new Vector3(-0.2f, 0, 0);
        Turn(0, 2.25);
        ball.Value = new Vector3(0.2f, 0, 0);
        Turn(0, 2.3);
        Assert(tool.Events.Count == 2 && Near(relative.Value.x, -8), "moving ball relative sweep");
        ball.Value = Vector3.zero;
        Turn(0, 2.35);
        Turn(0, 2.4);
        Assert(tool.Events.Count == 3, "persistent overlap only enters once");
        tool.OnStop();

        var phases = new XRWatchSwingPhases();
        Bind(phases, "_hand", new EnumVar { Value = XRControllerHand.Right });
        Bind(phases, "_direction", new EnumVar { Value = XRStrokeDirection.Right });
        Bind(phases, "_backDistance", new FloatVar { Value = 0.15f });
        Bind(phases, "_reversal", new FloatVar { Value = 0.04f });
        Bind(phases, "_followDistance", new FloatVar { Value = 0.1f });
        Bind(phases, "_timeout", new FloatVar { Value = 0.3f });
        Bind(phases, "_backswing", new EventRef { Name = "back" });
        Bind(phases, "_forwardSwing", new EventRef { Name = "forward" });
        Bind(phases, "_followThrough", new EventRef { Name = "follow" });
        void StrokeAt(double t, float x) { Pose(right, t, x); phases.Execute(); }
        Pose(right, 3, 0);
        phases.OnStart(); phases.Execute();
        StrokeAt(3.05, -0.18f);
        StrokeAt(3.10, -0.17f);
        Assert(string.Join(",", phases.Events) == "back", "jitter below reversal tolerance");
        StrokeAt(3.15, -0.08f);
        StrokeAt(3.20, 0.12f);
        Assert(string.Join(",", phases.Events) == "back,forward,follow", "ordered phases");
        StrokeAt(3.25, 0);
        StrokeAt(3.30, -0.2f);
        right.deviceId++;
        StrokeAt(3.35, 0.1f);
        StrokeAt(3.40, 0.2f);
        Assert(phases.Events.Count == 4, "device change cancels stroke");
        StrokeAt(3.45, -0.2f);
        StrokeAt(3.65, -0.2f);
        StrokeAt(3.85, 0.2f);
        Assert(phases.Events.Count == 5, "phase timeout");
        phases.OnStop();

        left.deviceId = 33;
        var pair = new XRPairedGesture();
        Bind(pair, "_leftDirection", new EnumVar { Value = XRStrokeDirection.Right });
        Bind(pair, "_rightDirection", new EnumVar { Value = XRStrokeDirection.Left });
        Bind(pair, "_speed", new FloatVar { Value = 0.6f });
        Bind(pair, "_resetSpeed", new FloatVar { Value = 0.2f });
        Bind(pair, "_window", new FloatVar { Value = 0.15f });
        Bind(pair, "_cooldown", new FloatVar { Value = 0.4f });
        Bind(pair, "_gesture", new EventRef { Name = "gesture" });
        void Together(double t, float a, float b)
        {
            Pose(left, t, a);
            Pose(right, t, b);
            pair.Execute();
        }
        Pose(left, 4, 0);
        Pose(right, 4, 0);
        pair.OnStart(); pair.Execute();
        Together(4.05, 0, 0);
        Together(4.1, 0.1f, 0);
        Together(4.15, 0.1f, -0.1f);
        Assert(pair.Events.Count == 1, "staggered pair inside window");
        Together(4.2, 0.1f, -0.1f);
        Together(4.25, 0.2f, -0.2f);
        Assert(pair.Events.Count == 1, "pair cooldown");
        Together(4.45, 0.2f, -0.2f);
        Together(4.65, 0.2f, -0.2f);
        Together(4.70, 0.3f, -0.2f);
        Together(4.90, 0.3f, -0.4f);
        Assert(pair.Events.Count == 1, "late second hand");
        Together(4.95, 0.3f, -0.4f);
        Together(5.0, 0.4f, -0.5f);
        Assert(pair.Events.Count == 2, "simultaneous rearm");
        left.isTracked.isPressed = false;
        Together(5.1, 0, 0);
        left.isTracked.isPressed = true;
        Together(5.3, 0, 0);
        Together(5.5, 0.3f, -0.3f);
        Assert(pair.Events.Count == 2, "both must rest after loss");
        pair.OnStop();

        var path = new XRMotionPath();
        Bind(path, "_hand", new EnumVar { Value = XRControllerHand.Right });
        var mode = Bind(path, "_mode", new EnumVar { Value = XRPathMode.Record });
        Bind(path, "_duration", new FloatVar { Value = 0.2f });
        var data = Bind(path, "_path", new StringRef());
        var marker = Bind(path, "_position", new Vector3Ref());
        var error = Bind(path, "_errorMetres", new FloatRef());
        Bind(path, "_completed", new EventRef { Name = "completed" });
        Bind(path, "_failed", new EventRef { Name = "failed" });
        void PathAt(double t, float x) { Pose(right, t, x); path.Execute(); }
        Pose(right, 6, 0);
        path.OnStart(); path.Execute();
        PathAt(6.1, 0.2f);
        PathAt(6.2, 0.4f);
        PathAt(6.3, 0.6f);
        string saved = data.Value;
        Assert(saved.StartsWith("XR1;") && path.Events.Count == 1, "bounded recording completes once");
        path.OnStop();
        mode.Value = XRPathMode.Replay;
        right.isTracked.isPressed = false;
        Pose(right, 7, 0);
        path.OnStart(); path.Execute();
        PathAt(7.05, 0);
        Assert(Near(marker.Value.x, 0.1f), "interpolated replay without tracking");
        PathAt(7.25, 0);
        Assert(Near(marker.Value.x, 0.4f), "replay endpoint");
        path.OnStop();
        mode.Value = XRPathMode.Compare;
        right.isTracked.isPressed = true;
        Pose(right, 8, 1);
        path.OnStart(); path.Execute();
        PathAt(8.1, 1.2f);
        PathAt(8.2, 1.4f);
        Assert(Near(error.Value, 0) && data.Value == saved, "comparison ignores translation");
        path.OnStop();
        Pose(right, 9, 0);
        path.OnStart(); path.Execute();
        PathAt(9.1, -0.2f);
        PathAt(9.2, -0.4f);
        Assert(error.Value > 0.3f, "opposite shape differs");
        path.OnStop();
        mode.Value = XRPathMode.Record;
        Pose(right, 10, 0);
        path.OnStart(); path.Execute();
        right.isTracked.isPressed = false;
        PathAt(10.1, 0);
        Assert(data.Value == saved && path.Events[4] == "failed", "loss preserves last complete recording");
        path.OnStop();
        // A stationary grip can still draw when the wrist rotates.
        right.isTracked.isPressed = true;
        right.deviceRotation.Value = Quaternion.identity;
        var tip = Bind(path, "_tipOffset", new Vector3Var());
        tip.Value = new Vector3(0, 0.24f, 0);
        mode.Value = XRPathMode.Record;
        Pose(right, 11, 1);
        path.OnStart(); path.Execute();
        Assert(Near(marker.Value.y, 0.24f), "tip starts above grip");
        right.deviceRotation.Value = new Quaternion(0, 0, 0.7071068f, 0.7071068f);
        PathAt(11.1, 1);
        Assert(Near(marker.Value.x, 0.76f) && Near(marker.Value.y, 0), "wrist rotation moves the tip");
        PathAt(11.21, 1);
        path.OnStop();
        mode.Value = XRPathMode.Replay;
        Pose(right, 12, 2);
        path.OnStart(); path.Execute();
        PathAt(12.1, 2);
        Assert(Near(marker.Value.x, 0.76f), "replay uses stored tip only once");
        path.OnStop();
        mode.Value = XRPathMode.Compare;
        Pose(right, 13, 1);
        path.OnStart(); path.Execute();
        PathAt(13.1, 1);
        PathAt(13.21, 1);
        Assert(error.Value > 0.1f, "different wrist motion changes tip error");
        path.OnStop();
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

    private static void EnumDefaults()
    {
        int count = 0;
        foreach (var type in typeof(XRGetControllerStatus).Assembly.GetTypes())
        {
            if (type.IsAbstract || !typeof(BaseAction).IsAssignableFrom(type)) continue;
            var action = Activator.CreateInstance(type);
            foreach (var field in type.GetFields(BindingFlags.Instance | BindingFlags.NonPublic))
            {
                if (field.FieldType != typeof(EnumVar)) continue;
                var parameter = (EnumVar)field.GetValue(action);
                var value = field.GetCustomAttribute<DefaultValueAttribute>()?.Value;
                Assert(value is Enum && parameter?.SubType == value.GetType(), type.Name + field.Name + " typed default");
                count++;
            }
        }
        Assert(count == 13, "all controller, direction and path defaults covered");
    }
    private static void Main()
    {
        EnumDefaults();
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

        MotionCases();
        Console.WriteLine($"PASS: {_assertions} deterministic assertions (core + API doubles).");
        Console.WriteLine("Unity/PlayMaker integration and real headset runtime are not tested by this harness.");
    }
}
