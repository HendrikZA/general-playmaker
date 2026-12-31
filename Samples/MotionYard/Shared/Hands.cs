using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;

namespace Kitawolf.Yard
{
    public sealed partial class TrainingYard
    {
        // One point for the glowing nib, the live line and XRMotionPath.
        public static Vector3 InkTip=>Vector3.up*.24f;

        void Ink(Vector3 point)
        {
            // Reserve a moving endpoint so even tiny motions stay on the nib.
            int n=trace.positionCount;
            if(n<512 && (n<2 || Vector3.Distance(trace.GetPosition(n-2),previous)>.008f))
                trace.positionCount=++n;
            trace.SetPosition(n-1,point);
            previous=point;
        }

        readonly InputAction grip=new InputAction(type:InputActionType.Button,binding:"<XRController>{RightHand}/gripPressed");
        readonly InputAction second=new InputAction(type:InputActionType.Button,binding:"<XRController>{LeftHand}/gripPressed");
        readonly InputAction rightGrip=new InputAction(binding:"<XRController>{RightHand}/grip");
        readonly InputAction leftGrip=new InputAction(binding:"<XRController>{LeftHand}/grip");
        readonly InputAction rightIndex=new InputAction(binding:"<XRController>{RightHand}/trigger");
        readonly InputAction leftIndex=new InputAction(binding:"<XRController>{LeftHand}/trigger");
        YardGlove rightGlove,leftGlove;
        float rightCurl,leftCurl;
        void AnimateGloves()
        {
            if(!liveOpenXR){
                rightCurl=held?1:0;
                leftCurl=held && Pair?1:0;
            }
            rightGlove.Pose(rightCurl,liveOpenXR?rightIndex.ReadValue<float>():0);
            leftGlove.Pose(leftCurl,liveOpenXR?leftIndex.ReadValue<float>():0);
        }

        void Dock()
        {
            var a=Active;
            float eyeHeight=eye.transform.localPosition.y;
            float height=Mathf.Clamp(eyeHeight-.34f,.76f,1.42f);
            a.dock.localPosition=Vector3.up*height;
            if(a.bat){
                a.bat.localPosition=new Vector3(.17f,height,.46f);
                a.bat.localRotation=Quaternion.Euler(0,0,Station==2?73:42);
            }
            if(Pair)for(int j=0;j<2;j++)
                a.instruments[j].localPosition=new Vector3((j*2-1)*.18f,height,.46f);
            if(Station==7 && a.levers!=null)foreach(var lever in a.levers)lever.Align();
            if(Station==3)a.body.position=a.transform.TransformPoint(new Vector3(.16f,height,.48f));
            a.navigation.text=liveOpenXR?"X  Back     A  Next     L trigger  Reset":"1 to 8   Move      R   Reset";
        }
        bool held, waitForOpen, flying;
        float displayAt;
        int rune;
        Vector3 hitVelocity;
        bool Pair=>Station==5 || Station==7;
        static readonly string[] Shapes={"Square","Circle","Triangle"};
        static readonly string[] Instructions={"Paint while tracked","Left, then right","Hit after the bounce","Swing back, then roll","Trace the outline","Bring the drums close","Draw twice at 1.5 s","Pull both handles"};
        void Prepare()
        {
            held=flying=false;
            displayAt=0;
            Dock();
            if(Station==2) FeedBall(0);
            if(Station==4){
                var outline=Active.pattern;
                outline.positionCount=65;
                for(int i=0;i<=64;i++)outline.SetPosition(i,new Vector3(0,1.44f,1.64f)+Pattern(rune,i/64f)*1.62f);
            }
        }

        void Grasp(bool down)
        {
            if(!down) waitForOpen=false;
            if(liveOpenXR && !started && down && !waitForOpen && reader.Read("poseValid") is true &&
               (!Pair || XRController.leftHand?.isTracked.isPressed==true)){
                Practice(false);
                held=true;
            }
            if(!started || !held || down)return;
            held=false;
            mix?.Play(YardAudio.Cue.Release,right.position,.22f);
            if(Station==3 && Active.State=="Let go" && (last!="Let go" || age<.7f) && peak>.12f && reader.Read("poseValid") is true){
                Active.Send("RELEASE");
                return;
            }
            if(Active.State=="Practice" || Active.State=="Ready" || Active.State=="Let go" ||
                Active.State=="Repeat" || Active.State=="Meet"){
                Fresh();
                mix?.Play(YardAudio.Cue.Retry,right.position);
                note="Keep holding until the sign tells you to let go.";
            }
        }

        void Gear(YardBridge a,string state,bool valid)
        {
            if(!started && liveOpenXR && Mathf.Abs(a.dock.localPosition.y-Mathf.Clamp(eye.transform.localPosition.y-.34f,.76f,1.42f))>.025f)Dock();
            if(Station==3)a.dock.gameObject.SetActive(!started);
            bool show=held && valid && (!Pair || left.gameObject.activeSelf);
            if(a.bat){
                a.bat.gameObject.SetActive((show || !started) && !(Station==4 && started && state!="Ready" && state!="Practice"));
                if(show)a.bat.SetPositionAndRotation(right.position,right.rotation);
            }
            if(Pair)for(int j=0;j<2;j++){
                var obj=a.instruments[j];
                var glove=j==0?left:right;
                // Leave the oars resting in the rowlocks between release and reset.
                obj.gameObject.SetActive(show || !started || Station==7);
                if(show)obj.SetPositionAndRotation(glove.position,glove.rotation);
                else if(!started && liveOpenXR && glove.gameObject.activeSelf && (j==0?leftCurl:rightCurl)>.55f)
                    obj.SetPositionAndRotation(glove.position,glove.rotation);
                else if(!started){
                    obj.localPosition=new Vector3((j*2-1)*.18f,a.dock.localPosition.y,.46f);
                    obj.localRotation=Quaternion.identity;
                }
                if(Station==7 && a.levers!=null)a.levers[j].Align();
            }
            if(Station==0 || Station==1){
                if(Station==0 && show && state=="Practice"){
                    Ink(a.bat.TransformPoint(InkTip));
                }
                if(state=="Paused")trace.positionCount=0;
                for(int j=0;j<5;j++){
                    bool on=valid && (Station==0 || state=="Success" || right.localPosition.x>(j-2)*.15f);
                    var mark=a.lights[j];
                    var p=mark.localPosition;
                    p.y=Station==0?1.4f+(j-2)*.34f:1.05f;
                    if(on)p.y+=state=="Success"?.36f:.12f;
                    mark.localPosition=p;
                }
            }
            if(Station==3 && a.body.isKinematic && state!="Rolling" && state!="Success" && state!="Miss"){
                if(show)a.ball.SetPositionAndRotation(right.TransformPoint(new Vector3(-.057f,-.051f,.055f)),right.rotation);
                if(state=="Let go" && age>.7f){Fresh();waitForOpen=true;mix?.Play(YardAudio.Cue.Retry,right.position);note="Let go at the end of your swing.";return;}
            }
            if(Station==5 && state=="Meet"){
                if(show && Vector3.Distance(right.position,left.position)<.33f)a.Send("TOUCH");
                else if(age>.55f)a.Send("APART");
            }
            if(Station==2){
                if(state=="Practice")FeedBall(age);
                if(state=="Success"){
                    if(!flying){
                        var hit=(Vector3)a.Read("relativeVelocity");
                        hitVelocity=new Vector3(Mathf.Clamp(hit.x*.7f,-2,2),Mathf.Clamp(3.25f+hit.y*.2f,2,5),Mathf.Clamp(hit.magnitude*1.5f,3,8));
                        flying=true;
                    }
                    float dt=Time.deltaTime;
                    var pos=a.ball.localPosition+hitVelocity*dt;
                    hitVelocity.y-=9.81f*dt;
                    if(pos.y<.11f){
                        if(hitVelocity.y < -1.2f)mix?.Play(YardAudio.Cue.Bounce,a.ball.position,.35f,.23f);
                        pos.y=.11f;hitVelocity.y=Mathf.Abs(hitVelocity.y)*.56f;}
                    if(pos.z>3.2f && pos.z<3.55f && pos.y<.94f && Mathf.Abs(pos.x)<1.28f && hitVelocity.z>0)
                        hitVelocity.z*=-.31f;
                    a.ball.localPosition=pos;
                }
            }
        }

        // Feed from the machine, bounce at 0.52 s, then cross the player's reach.
        void FeedBall(float seconds)
        {
            float t=seconds%2.55f;
            float b=t-.52f;
            float height=b<0?.49f+1.82f*t-4.905f*t*t:.11f+5.05f*b-4.905f*b*b;
            var centre=new Vector3(.44f*(1-t),Mathf.Max(.11f,height),2.44f-1.9f*t);
            // Return outside arm's reach, without sweeping through the player.
            if(t>1.25f){
                float u=(t-1.25f)/1.30f;
                centre=Vector3.Lerp(new Vector3(-.11f,1.18f,.065f),new Vector3(.44f,.49f,2.44f),u);
                centre.x+=1.38f*Mathf.Sin(Mathf.PI*u);
                centre.y=.11f+Mathf.Max(0,Mathf.Max(1.07f-4*u,.38f-2*(1-u)));
            }
            if(b>=0 && b<Time.deltaTime && seconds>0)
                mix?.Play(YardAudio.Cue.Bounce,Active.ball.position,.4f,.23f);
            Active.ball.localPosition=centre;
            if(seconds>0)Active.SetBall(rig.InverseTransformPoint(Active.ball.position));
        }

        void Display(YardBridge a,string state,bool valid)
        {
            if(Time.unscaledTime<displayAt)return;
            displayAt=Time.unscaledTime+.075f;
            string line=reader.Read("valid") is true ? $"{reader.Read("speed"):0.00} m/s    {reader.Read("angularSpeed"):0} deg/s":"Speed unavailable";
            string result=valid?"Right hand tracked":"No right pose";
            if(Station==1 || Station==3)result=state=="Let go"?"FOLLOW THROUGH":state=="Success"?(Station==1?"FOLLOW THROUGH":"HIT"):reader.Read("velocity") is Vector3 vel && reader.Read("valid") is true?
                (Station==1?$"Right {vel.x:0.00} m/s":$"Forward {vel.z:0.00} m/s"):"No velocity";
            if(Station==2)result=state=="Success"?$"HIT  {((Vector3)a.Read("relativeVelocity")).magnitude:0.00} m/s relative":"Waiting for HIT";
            if(Station==3 && (state=="Rolling" || state=="Success"))result=$"Peak {peak:0.00} m/s";
            if(Station==4)result=$"{rune+1}/3  {Shapes[rune]}  "+(score<0?"":$"fit {score:0.00}");
            if(Station==6)result=(state=="Success"||state=="Interrupted") && a.Read("errorMetres") is float rms && rms>=0?$"RMS error {rms:0.000} m":"Match your first loop";
            if(Pair)result=state=="Success"?(Station==5?"CLAP + TOUCH":"PULL"):valid && left.gameObject.activeSelf?$"Hand gap {Vector3.Distance(right.position,left.position):0.00} m":"Need both hands";
            a.meter.text=(liveOpenXR?"XR":"Desktop")+"   /   "+state+"\n"+line+"\n"+result+"\n"+(held?"Holding":state=="Rolling"?"Ball in play":liveOpenXR?"Squeeze grip"+(Pair?"s":""):"Enter to try");
            string cue=Instructions[Station];
            if(!started)cue=liveOpenXR?(Pair?"Both grips to lift":"Right grip to lift"):"Enter to try";
            if(state=="Let go")cue="Release now";
            if(state=="Rolling")cue="Watch the pins";
            if(state=="Success")cue="Nicely done";
            if(Station==4 && started)cue=state=="Success" && rune==2?"Set complete":Shapes[rune]+"   1.5 seconds";
            if(Station==4 && state=="Replay")cue="Watch the white dot";
            if(Station==4 && state=="Cast")cue="Spell away!";
            if(state=="Success" && liveOpenXR && held && !(Station==4 && rune==2))cue="Release to reset";
            if(state=="Interrupted"||state=="Miss")cue=liveOpenXR?"Release to retry":"Enter to retry";
            a.sign.text=(Station==4 && state=="Replay"?"Replay only":state)+"\n"+cue;
        }
    }
}
