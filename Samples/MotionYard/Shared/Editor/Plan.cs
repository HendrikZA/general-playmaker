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
            if(station==4 || station==6) g.State(station==4?"Replay":"Repeat");
            if(station==3){g.State("Let go");g.State("Rolling");}
            if(station==5) g.State("Meet");
            if(station==4 || station==6) g.State("Check");
            if(station==4) g.State("Cast");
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
                    g.Action("XROnSwing");
                    g.Set("triggerSpeed",1.1f);
                    g.Action("XRWatchSwingPhases");
                    g.Set("direction","Right");
                    g.Route("followThrough","FOLLOW THROUGH","Success");
                    break;
                case 2:
                    g.Action("XRToolContact");
                    g.Set("offset",Vector3.up*.26f);
                    g.BindBall();
                    g.Set("ballRadius",.06f);
                    g.Set("toolRadius",.135f);
                    g.Route("contact","HIT","Success");
                    g.Action("XRSendHapticPulse","Success");
                    g.Set("amplitude",0f); // Exercise the unavailable branch without vibrating hardware.
                    break;
                case 3:
                    g.Action("XRWatchSwingPhases");
                    g.Set("direction","Forward");
                    g.Route("followThrough","FOLLOW THROUGH","Let go");
                    g.Edge("Let go","RELEASE","Rolling");
                    g.Edge("Rolling","HIT","Success");
                    g.State("Miss");
                    g.Edge("Rolling","MISS","Miss");
                    break;
                case 4:
                case 6:
                    bool spell=station==4;
                    string second=spell?"Replay":"Repeat";
                    g.State("Interrupted");
                    g.Action("XRMotionPath");
                    g.Set("duration",1.5f);
                    g.Set("tipOffset",TrainingYard.InkTip);
                    g.Route("completed","DRAWN",second);
                    g.Route("failed","INTERRUPTED","Interrupted");
                    g.Action("XRMotionPath",second);
                    g.Set("duration",1.5f);
                    g.Set("tipOffset",TrainingYard.InkTip);
                    g.Set("mode",spell?"Replay":"Compare");
                    g.Route("completed","DONE","Check");
                    g.Edge("Check","VALID",spell?"Cast":"Success");
                    g.Edge("Check","RETRY","Interrupted");
                    if(spell){
                        g.State("Miss");
                        g.Edge("Cast","HIT","Success");
                        g.Edge("Cast","MISS","Miss");
                    }
                    g.Route("failed","INTERRUPTED","Interrupted");
                    break;
                case 7:
                    g.Action("XRPairedGesture");
                    g.Set("leftDirection","Back");
                    g.Set("rightDirection","Back");
                    g.Route("gesture","PULL","Success");
                    break;
                case 5:
                    g.Action("XRPairedGesture");
                    g.Route("gesture","CLAP","Meet");
                    g.Edge("Meet","TOUCH","Success");
                    g.Edge("Meet","APART","Practice");
                    break;
            }
        }
    }
}
