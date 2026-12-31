using System;
using V = System.Numerics.Vector3;
using Q = System.Numerics.Quaternion;

namespace Kitawolf.PlayMaker1.XR
{
    public enum XRStrokeDirection { Forward, Back, Right, Left, Up, Down }
    public enum XRPathMode { Record, Replay, Compare }

    // Keep a single clock and tracking origin for all inputs in an action.
    internal readonly struct Frame
    {
        internal readonly V P;
        internal readonly Q Rotation;
        internal readonly double T;
        internal readonly int Id;
        internal readonly XRControllerHand Hand;

        internal Frame(XRControllerHand hand, PoseSample sample, V offset = default)
        {
            P = new V(sample.X, sample.Y, sample.Z);
            Rotation = Q.Normalize(new Q(sample.Qx, sample.Qy, sample.Qz, sample.Qw));
            if (offset != V.Zero) P += V.Transform(offset, Rotation);
            Id = sample.DeviceId;
            Hand = hand;
            T = sample.Time;
        }

        internal static bool Read(XRControllerHand hand, double now, out Frame frame, V offset = default)
        {
            frame = default;
            if (!ControllerSource.TryPose(ControllerSource.Get(hand), out _, out _, out var s, now))
                return false;
            if (!(offset.LengthSquared() <= 9)) return false;
            frame = new Frame(hand, s, offset);
            return true;
        }

        internal bool Continues(Frame old) =>
            Id == old.Id && Hand == old.Hand && T > old.T && T - old.T <= 0.25 &&
            V.DistanceSquared(P, old.P) <= 0.65f * 0.65f &&
            Math.Abs(Q.Dot(Rotation, old.Rotation)) >= 0.5f;

        internal static V Axis(XRStrokeDirection d) => d switch
        {
            XRStrokeDirection.Forward => V.UnitZ,
            XRStrokeDirection.Back => -V.UnitZ,
            XRStrokeDirection.Right => V.UnitX,
            XRStrokeDirection.Left => -V.UnitX,
            XRStrokeDirection.Up => V.UnitY,
            XRStrokeDirection.Down => -V.UnitY,
            _ => V.Zero
        };

        internal static V From(UnityEngine.Vector3 v) => new V(v.x, v.y, v.z);
        internal static UnityEngine.Vector3 To(V v) => new UnityEngine.Vector3(v.X, v.Y, v.Z);
    }

    internal sealed class ToolSweep
    {
        Frame previous;
        V lastBall, lastOffset;
        float lastRadius, lastBallRadius;
        bool ready;

        internal void Reset() => previous = default;

        internal bool Step(Frame f, V offset, V ball, float toolRadius, float ballRadius,
            out V point, out V relative)
        {
            point = relative = default;
            if (!(toolRadius > 0 && toolRadius <= 1 && ballRadius > 0 && ballRadius <= 1 &&
                offset.LengthSquared() <= 9 && ball.LengthSquared() < 1e8f))
            {
                previous = default;
                return false;
            }
            var old = previous;
            var start = lastBall;
            bool continuous = f.Continues(old) && offset == lastOffset && toolRadius == lastRadius &&
                ballRadius == lastBallRadius && V.DistanceSquared(start, ball) <= 4;
            previous = f;
            lastBall = ball;
            lastOffset = offset;
            lastRadius = toolRadius;
            lastBallRadius = ballRadius;
            float radius = toolRadius + ballRadius;
            V end = f.P + V.Transform(offset, f.Rotation) - ball;
            if (!continuous || !ready)
            {
                ready = end.Length() > radius + 0.002f;
                return false;
            }

            // Solve the first sphere entry along each relative-motion chord.
            double angle = 2 * Math.Acos(Math.Min(1, Math.Abs(Q.Dot(old.Rotation, f.Rotation))));
            int steps = Math.Max(1, (int)Math.Ceiling(angle * 36 / Math.PI));
            V a = old.P + V.Transform(offset, old.Rotation) - start;
            for (int i = 1; i <= steps; ++i)
            {
                float t = (float)i / steps;
                V b = V.Lerp(old.P, f.P, t) + V.Transform(offset, Q.Slerp(old.Rotation, f.Rotation, t))
                    - V.Lerp(start, ball, t);
                V d = b - a;
                double length2 = d.LengthSquared();
                double dot = V.Dot(a, d);
                double disc = dot * dot - length2 * (a.LengthSquared() - radius * radius);
                if (length2 > 1e-14 && dot < 0 && disc >= 0)
                {
                    double along = (-dot - Math.Sqrt(disc)) / length2;
                    if (along >= 0 && along <= 1)
                    {
                        float u = (float)along;
                        point = V.Lerp(start, ball, (i - 1 + u) / steps) + (a + d * u) * (ballRadius / radius);
                        relative = d * (float)(steps / (f.T - old.T));
                        ready = end.Length() > radius + 0.002f;
                        return true;
                    }
                }
                a = b;
            }
            return false;
        }
    }

    internal sealed class Stroke
    {
        Frame previous;
        V axis, origin;
        float minimum;
        double started;
        int phase;

        internal void Reset() => previous = default;

        internal int Step(Frame frame, V direction, float back, float reversal, float follow, float timeout)
        {
            bool valid = direction != V.Zero && back > 0 && back <= 5 && reversal > 0 &&
                reversal <= back && follow > 0 && follow <= 5 && timeout > 0 && timeout <= 30;
            if (!valid || !frame.Continues(previous) || axis != direction ||
                (phase != 0 && frame.T - started > timeout))
            {
                origin = frame.P;
                axis = direction;
                previous = valid ? frame : default;
                phase = 0;
                return 0;
            }
            previous = frame;
            float x = V.Dot(frame.P - origin, axis);
            if (phase == 0 && x <= -back)
            {
                started = frame.T;
                minimum = x;
                return phase = 1;
            }
            if (phase == 1)
            {
                minimum = Math.Min(x, minimum);
                if (x - minimum >= reversal) return phase = 2;
            }
            if (phase == 2 && x >= follow)
            {
                previous = default;
                phase = 0;
                return 3;
            }
            return 0;
        }
    }

    internal sealed class PairedStroke
    {
        Frame left, right;
        V leftAxis, rightAxis;
        double firstTime, nextTime;
        int first;
        bool armed;

        internal void Reset() => left = default;

        internal bool Step(Frame l, Frame r, V a, V b, float speed, float reset, float window, float cooldown)
        {
            if (!(a != V.Zero && b != V.Zero && l.Id != r.Id && speed > reset && reset >= 0 &&
                speed <= 100 && window >= 0 && window <= 2 && cooldown >= 0 && cooldown <= 30))
            {
                left = default;
                return false;
            }
            var oldL = left;
            var oldR = right;
            left = l;
            right = r;
            if (!l.Continues(oldL) || !r.Continues(oldR) || a != leftAxis || b != rightAxis)
            {
                leftAxis = a;
                rightAxis = b;
                armed = false;
                first = 0;
                return false;
            }
            V vl = (l.P - oldL.P) / (float)(l.T - oldL.T);
            V vr = (r.P - oldR.P) / (float)(r.T - oldR.T);
            if (vl.Length() <= reset && vr.Length() <= reset)
            {
                first = 0;
                armed = true;
                return false;
            }
            if (!armed) return false;
            if (first != 0 && l.T - firstTime > window)
            {
                armed = false;
                return false;
            }
            int flags = (V.Dot(vl, a) >= speed ? 1 : 0) | (V.Dot(vr, b) >= speed ? 2 : 0);
            if (flags == 0) return false;
            if (first == 0) firstTime = l.T;
            first |= flags;
            if (first != 3) return false;
            armed = false;
            if (l.T < nextTime) return false;
            nextTime = l.T + cooldown;
            return true;
        }
    }
}
