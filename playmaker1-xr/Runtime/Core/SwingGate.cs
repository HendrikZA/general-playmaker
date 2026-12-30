using System;

namespace Kitawolf.PlayMaker1.XR
{
    // A gesture must start with a low-speed sample, cross the upper threshold once,
    // and return to the lower threshold before it can trigger again.
    internal sealed class SwingGate
    {
        private bool _armed;
        private double _nextAllowed = double.NegativeInfinity;
        private double _lastTime = double.NegativeInfinity;

        public void Reset()
        {
            _armed = false;
            _nextAllowed = double.NegativeInfinity;
            _lastTime = double.NegativeInfinity;
        }

        public void Invalidate() => _armed = false;

        public bool TryTrigger(float speed, double time, float triggerSpeed,
            float resetSpeed, float cooldown)
        {
            if (!PoseSample.Finite(speed) || !PoseSample.Finite(triggerSpeed) ||
                !PoseSample.Finite(resetSpeed) || !PoseSample.Finite(cooldown) ||
                double.IsNaN(time) || double.IsInfinity(time) || speed < 0 ||
                triggerSpeed <= 0 || resetSpeed < 0 || resetSpeed >= triggerSpeed || cooldown < 0)
            {
                Invalidate();
                return false;
            }

            if (time < _lastTime) Reset();
            _lastTime = time;

            if (speed <= resetSpeed)
            {
                _armed = true;
                return false;
            }
            if (!_armed || speed < triggerSpeed) return false;
            _armed = false;
            if (time < _nextAllowed) return false;
            _nextAllowed = time + cooldown;
            return true;
        }
    }
}
