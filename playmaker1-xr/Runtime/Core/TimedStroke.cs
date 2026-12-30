using System;
using System.Globalization;
using System.Text;
using V = System.Numerics.Vector3;

namespace Kitawolf.PlayMaker1.XR
{
    // One short stroke, retained in an FSM string. No file I/O or global recorder.
    internal sealed class TimedStroke
    {
        const int Limit = 256;
        static CultureInfo Culture => CultureInfo.InvariantCulture;
        readonly V[] positions = new V[Limit];
        readonly float[] times = new float[Limit];
        int count;
        double start;
        Frame previous;

        internal float Duration => count > 0 ? times[count - 1] : 0;

        internal bool Append(Frame frame, float duration, out bool complete)
        {
            complete = false;
            if (!(duration >= 0.1f && duration <= 8) || count == Limit) return false;
            if (count == 0) start = frame.T;
            else if (!frame.Continues(previous)) return false;
            previous = frame;
            float elapsed = (float)(frame.T - start);
            complete = elapsed >= duration;
            if (!complete && count > 0 && elapsed - Duration < 1f / 30f) return true;
            positions[count] = frame.P;
            times[count++] = elapsed;
            return true;
        }

        internal string Encode()
        {
            var text = new StringBuilder("XR1");
            for (int i = 0; i < count; i++)
            {
                var p = positions[i];
                text.AppendFormat(Culture, ";{0:R},{1:R},{2:R},{3:R}", times[i], p.X, p.Y, p.Z);
            }
            return text.ToString();
        }

        internal bool Decode(string text)
        {
            count = 0;
            if (string.IsNullOrEmpty(text) || text.Length > 20000) return false;
            var rows = text.Split(';');
            if (rows.Length < 3 || rows.Length > Limit + 1 || rows[0] != "XR1") return false;
            int parsed = 0;
            var values = new float[4];
            for (int i = 1; i < rows.Length; ++i)
            {
                var parts = rows[i].Split(',');
                if (parts.Length != 4) return false;
                for (int j = 0; j < 4; ++j)
                    if (!float.TryParse(parts[j], NumberStyles.Float, Culture, out values[j]) ||
                        !(Math.Abs(values[j]) <= 10000)) return false;
                float t = values[0];
                if (t > 8.25f || (parsed == 0 ? t != 0 : t <= times[parsed - 1])) return false;
                positions[parsed] = new V(values[1], values[2], values[3]);
                times[parsed++] = t;
            }
            if (times[parsed - 1] < 0.1f) return false;
            count = parsed;
            return true;
        }

        internal V At(float seconds)
        {
            for (int i = 1; i < count; i++)
                if (seconds <= times[i])
                    return V.Lerp(positions[i - 1], positions[i],
                        (seconds - times[i - 1]) / (times[i] - times[i - 1]));
            return positions[count - 1];
        }

        // Translation-independent RMS distance at 33 normalized timestamps.
        internal float Error(TimedStroke other)
        {
            double sum = 0;
            for (int i = 0; i <= 32; ++i)
            {
                float t = i / 32f;
                sum += V.DistanceSquared(At(t * Duration) - positions[0],
                    other.At(t * other.Duration) - other.positions[0]);
            }
            return (float)Math.Sqrt(sum / 33);
        }
    }
}
