using UnityEngine;

namespace Kitawolf.Yard.Editor
{
    // Each recipe builds ordinary PlayMaker states. See the selected version's YardGraph.
    internal static class Plan
    {
        public static void Wire(YardGraph g,int station)
        {
            if(station<0)
            {
                g.State("Read both pose and speed");
                g.Action("XRGetControllerStatus","Read both pose and speed");
                g.Action("XRGetControllerPose","Read both pose and speed");
                g.Action("XRGetControllerMotion","Read both pose and speed");
                return;
            }

            g.State("Ready");
            g.State("Practice");
            if(station==0) g.State("Paused");
            if(station==4) g.State("Replay");
            g.State("Success");
            g.Edge("Ready","PRACTICE","Practice");
            switch(station)
            {
                case 0:
                    g.Action("XROnTrackingChanged","Practice");
                    g.Route("lost","LOST","Paused");
                    g.Action("XROnTrackingChanged","Paused");
                    g.Route("acquired","FOUND","Success");
                    break;
                case 1:
                    // Stay in one state through the first two phases to preserve the detector.
                    g.Action("XRWatchSwingPhases");
                    g.Set("direction","Right");
                    g.Route("followThrough","FOLLOW THROUGH","Success");
                    break;
                case 2:
                    g.Action("XRToolContact");
                    g.Set("offset",Vector3.up*.1f);
                    g.Set("ball",Vector3.up*.1f);
                    g.Set("ballRadius",.06f);
                    g.Set("toolRadius",.04f);
                    g.Route("contact","HIT","Success");
                    g.Action("XRSendHapticPulse","Success");
                    g.Set("amplitude",0f); // Exercise the unavailable branch without vibrating hardware.
                    break;
                case 3:
                    g.Action("XROnSwing");
                    g.Set("triggerSpeed",1.2f);
                    g.Set("resetSpeed",.35f);
                    g.Route("swing","ROLL","Success");
                    break;
                case 4:
                    g.State("Interrupted");
                    g.Action("XRMotionPath");
                    g.Set("duration",1.5f);
                    g.Route("completed","DRAWN","Replay");
                    g.Route("failed","INTERRUPTED","Interrupted");
                    g.Action("XRMotionPath","Replay");
                    g.Set("mode","Replay");
                    g.Route("completed","CAST","Success");
                    g.Route("failed","INTERRUPTED","Interrupted");
                    break;
                case 5:
                    g.Action("XRPairedGesture");
                    g.Route("gesture","CLAP","Success");
                    break;
            }
        }
    }
}
