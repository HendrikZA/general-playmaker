using System;

namespace Kitawolf.PlayMaker1.XR
{
    // No dependency on the Unity or PlayMaker runtime so the math can be tested separately.
    internal readonly struct PoseSample
    {
        public readonly int DeviceId;
        public readonly double Time;
        public readonly float X, Y, Z, Qx, Qy, Qz, Qw;

        public PoseSample(int deviceId, double time, float x, float y, float z,
            float qx, float qy, float qz, float qw)
        {
            DeviceId = deviceId; Time = time;
            X = x; Y = y; Z = z;
            Qx = qx; Qy = qy; Qz = qz; Qw = qw;
        }

        public double RotationNormSquared =>
            (double)Qx * Qx + (double)Qy * Qy + (double)Qz * Qz + (double)Qw * Qw;

        public bool IsValid =>
            DeviceId > 0 && !double.IsNaN(Time) && !double.IsInfinity(Time) &&
            Finite(X) && Finite(Y) && Finite(Z) &&
            Finite(Qx) && Finite(Qy) && Finite(Qz) && Finite(Qw) &&
            RotationNormSquared > 1e-8 && RotationNormSquared < 4.0;

        internal static bool Finite(float value) =>
            !float.IsNaN(value) && !float.IsInfinity(value);
    }

    internal readonly struct MotionReading
    {
        public readonly float X, Y, Z, Speed, DegreesPerSecond;
        public MotionReading(float x, float y, float z, float speed, float degreesPerSecond)
        {
            X = x; Y = y; Z = z; Speed = speed; DegreesPerSecond = degreesPerSecond;
        }
    }

    internal sealed class MotionEstimator
    {
        // Reject suspended frames and implausible discontinuities (e.g. recentering).
        private const double MinimumInterval = 0.001;
        private const double MaximumInterval = 0.25;
        private const double MaximumDisplacement = 0.65;
        private const double MaximumAngleDegrees = 120.0;
        private PoseSample _previous;
        private bool _hasPrevious;

        public void Reset() => _hasPrevious = false;

        public bool TrySample(PoseSample sample, out MotionReading reading)
        {
            reading = default;
            if (!sample.IsValid) { Reset(); return false; }

            if (!_hasPrevious || sample.DeviceId != _previous.DeviceId)
            {
                _previous = sample;
                _hasPrevious = true;
                return false;
            }

            var dt = sample.Time - _previous.Time;
            // Same-frame calls should not erase the baseline. A backward clock resets it.
            if (dt >= 0 && dt < MinimumInterval) return false;
            var previous = _previous;
            _previous = sample;
            if (dt < 0 || dt > MaximumInterval) return false;

            double dx = (double)sample.X - previous.X;
            double dy = (double)sample.Y - previous.Y;
            double dz = (double)sample.Z - previous.Z;
            var displacement = Math.Sqrt(dx * dx + dy * dy + dz * dz);
            if (displacement > MaximumDisplacement) return false;

            // q and -q encode the same orientation. Normalize the dot before acos.
            double dot = (double)previous.Qx * sample.Qx + (double)previous.Qy * sample.Qy +
                         (double)previous.Qz * sample.Qz + (double)previous.Qw * sample.Qw;
            dot = Math.Abs(dot) / Math.Sqrt(previous.RotationNormSquared * sample.RotationNormSquared);
            var degrees = 2.0 * Math.Acos(Math.Min(1.0, dot)) * (180.0 / Math.PI);
            if (degrees > MaximumAngleDegrees) return false;

            reading = new MotionReading((float)(dx / dt), (float)(dy / dt),
                (float)(dz / dt), (float)(displacement / dt), (float)(degrees / dt));
            return true;
        }
    }
}
