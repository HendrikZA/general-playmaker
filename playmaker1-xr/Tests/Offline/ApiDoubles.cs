// Test doubles ONLY: not the real Unity/PlayMaker APIs and not for import into Unity.
// They support deterministic tests of our action logic and documented API call shapes.
using System;
using System.Collections.Generic;

namespace UnityEngine
{
    public class SerializeField : Attribute { }
    public class TooltipAttribute : Attribute { public TooltipAttribute(string text) { } }
    public struct Vector3
    {
        public float x, y, z;
        public Vector3(float x, float y, float z) { this.x = x; this.y = y; this.z = z; }
        public static Vector3 zero => default;
    }
    public struct Quaternion
    {
        public float x, y, z, w;
        public Quaternion(float x, float y, float z, float w)
        { this.x = x; this.y = y; this.z = z; this.w = w; }
        public static Quaternion identity => new Quaternion(0, 0, 0, 1);
        public Quaternion normalized
        {
            get
            {
                var n = (float)Math.Sqrt(x*x+y*y+z*z+w*w);
                return n > 0 ? new Quaternion(x/n,y/n,z/n,w/n) : identity;
            }
        }
    }
    public static class Time { public static double unscaledTimeAsDouble; }
    public static class Mathf
    {
        public static float Clamp01(float a) => Math.Max(0, Math.Min(1, a));
        public static float Min(float a, float b) => Math.Min(a,b);
    }
}
namespace UnityEngine.XR
{
    [Flags] public enum InputTrackingState { None=0, Position=1, Rotation=2, Velocity=4, AngularVelocity=8 }
    [Flags] public enum InputDeviceCharacteristics { None=0, Controller=1 }
    public enum XRNode { LeftHand, RightHand }
    public struct HapticCapabilities { public bool supportsImpulse; public uint numChannels; }
    public struct InputDevice
    {
        public bool isValid;
        public InputDeviceCharacteristics characteristics;
        public HapticCapabilities Capabilities;
        public bool Accepts;
        public bool TryGetHapticCapabilities(out HapticCapabilities capabilities)
        { capabilities = Capabilities; return isValid; }
        public bool SendHapticImpulse(uint channel, float amplitude, float duration)
        { InputDevices.LastPulse = (channel, amplitude, duration); return Accepts; }
    }
    public static class InputDevices
    {
        public static InputDevice Left, Right;
        public static (uint channel, float amplitude, float duration)? LastPulse;
        public static InputDevice GetDeviceAtXRNode(XRNode node) => node == XRNode.LeftHand ? Left : Right;
    }
}
namespace UnityEngine.InputSystem.XR
{
    public class TestControl<T> { public T Value; public T ReadValue() => Value; }
    public class TestButton { public bool isPressed; }
    public class XRController
    {
        public static XRController leftHand, rightHand;
        public bool added = true, enabled = true;
        public int deviceId;
        public string displayName = "Test controller";
        public TestButton isTracked = new TestButton();
        public TestControl<int> trackingState = new TestControl<int>();
        public TestControl<UnityEngine.Vector3> devicePosition = new TestControl<UnityEngine.Vector3>();
        public TestControl<UnityEngine.Quaternion> deviceRotation = new TestControl<UnityEngine.Quaternion>();
    }
}
namespace HutongGames.PlayMaker
{
    public class TooltipAttribute : Attribute { public TooltipAttribute(string value) {} }
    public class ActionCategoryAttribute : Attribute { public ActionCategoryAttribute(string value) {} }
    public class RequiredFieldAttribute : Attribute {}
    public enum UIHint { Variable }
    public class UIHintAttribute : Attribute { public UIHintAttribute(UIHint value) {} }
    public class Variable<T> { public T Value; public bool UseVariable; public bool IsNone; }
    public class FsmBool : Variable<bool> {}
    public class FsmFloat : Variable<float> {}
    public class FsmString : Variable<string> {}
    public class FsmVector3 : Variable<UnityEngine.Vector3> {}
    public class FsmQuaternion : Variable<UnityEngine.Quaternion> {}
    public class FsmEvent { public string Name; }
    public sealed class TestFsm
    {
        public readonly List<string> Events = new List<string>();
        public void Event(FsmEvent evt) { if (evt != null) Events.Add(evt.Name); }
    }
    public abstract class FsmStateAction
    {
        public TestFsm Fsm { get; } = new TestFsm();
        public int FinishCount { get; private set; }
        public virtual void Reset() {}
        public virtual void OnEnter() {}
        public virtual void OnUpdate() {}
        public virtual void OnExit() {}
        protected void Finish() { FinishCount++; }
    }
}
