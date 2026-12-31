using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.InputSystem.XR;
using UnityEngine.XR;
using XRController=UnityEngine.InputSystem.XR.XRController;
using CommonUsages=UnityEngine.InputSystem.CommonUsages;
using System.Collections.Generic;

namespace Kitawolf.Yard
{
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public sealed partial class TrainingYard : MonoBehaviour
    {
        public static readonly string[] Names={"Signal","Stroke","Paddle","Bowling","Air ink","Clap","Echo","Row"};
        public static readonly string[] Palette={"63EDCE","FFD06B","FF9377","7EDFFF","FFAB46","BEF37D","DAA4FF","58F5FF"};
        public static readonly string[] Actions={"XROnTrackingChanged","XRWatchSwingPhases","XRToolContact","XRWatchSwingPhases","XRMotionPath","XRPairedGesture","XRMotionPath","XRPairedGesture"};
        readonly string[] tips={"Drag to paint. Tap T to pause, then T again to recover.","Sweep left, then right to lift all five markers.","Wait for the bounce, then drag across the ball.","Hold left mouse, drag down, sweep up and let go.","Trace the shape in 1.5 seconds. Close it, then try the next one.","Hold C to clap and open the gate.","Draw a loop, then copy it. Take 1.5 seconds each time.","Hold C to pull both oars back together."};
        public YardBridge[] stations;
        public YardBridge reader;
        public Transform rig,right,left;
        public Camera eye;
        public LineRenderer trace;
        public Material warm,trim,chalk;
        public bool liveOpenXR;
        public YardBridge Active=>stations[Station];
        public int Station{get;private set;}
        public static Quaternion Facing(int i)=>Quaternion.Euler(0,(i-3)*45,0);
        public static Vector3 Site(int i)=>Facing(i)*Vector3.forward*8;
        readonly YardBridge[] templates=new YardBridge[8];
        XRController r,l;
        XRHMD head;
        InputAction next,prev,reset;
        bool blocked,started,guided,missing;
        float clock,yaw,pitch,age,pathLength,peak;
        int pending=-1;
        string last="",note="";
        Vector3 hand,other,pointer,previous,release,first,aim;
        bool floorReady;
        Vector3 Home=>new Vector3(0,Station==7?1.01f:Station==2?1.13f:Station==4||Station==6?1.18f:1.31f,.54f);
        static bool Foreign(XRController a,XRController own)=>a!=null && a!=own;
        YardAudio mix;
        Vector3 lastTip;
        bool drawing;
        void Start(){
            mix=GetComponent<YardAudio>();
            rightGlove=right.GetComponent<YardGlove>();
            leftGlove=left.GetComponent<YardGlove>();
            for(int i=0;i<8;i++){
                var source=stations[i];
                source.gameObject.SetActive(false);
                templates[i]=Instantiate(source);
                templates[i].name=Names[i]+" / reset template";
                source.gameObject.SetActive(true);
            }
            if(liveOpenXR){
                next=new InputAction(binding:"<XRController>{RightHand}/primaryButton");
                prev=new InputAction(binding:"<XRController>{LeftHand}/primaryButton");
                reset=new InputAction(binding:"<XRController>{LeftHand}/triggerPressed");
                rightGrip.Enable();leftGrip.Enable();rightIndex.Enable();leftIndex.Enable();
                grip.Enable();second.Enable();next.Enable();prev.Enable();reset.Enable();
                var systems=new List<XRInputSubsystem>();
                SubsystemManager.GetSubsystems(systems);
                foreach(var system in systems) if(system.running)
                    system.TrySetTrackingOriginMode(TrackingOriginModeFlags.Floor);
                Application.onBeforeRender+=TrackEye;
            }else{
                if(InputSystem.GetDevice<XRHMD>()!=null || XRSettings.isDeviceActive || XRController.leftHand!=null || XRController.rightHand!=null){
                    blocked=true;return;
                }
                r=InputSystem.AddDevice<XRController>();InputSystem.SetDeviceUsage(r,CommonUsages.RightHand);
                l=InputSystem.AddDevice<XRController>();InputSystem.SetDeviceUsage(l,CommonUsages.LeftHand);
            }
            Visit(3);
        }
        void OnDestroy(){
            Application.onBeforeRender-=TrackEye;
            ReleaseDevices();
            rightGrip.Dispose();leftGrip.Dispose();rightIndex.Dispose();leftIndex.Dispose();
            grip.Dispose();second.Dispose();next?.Dispose();prev?.Dispose();reset?.Dispose();

        }
        void ReleaseDevices(){
            if(r!=null && r.added)InputSystem.RemoveDevice(r);
            if(l!=null && l.added)InputSystem.RemoveDevice(l);
        }
        void Fresh(){
            mix?.Clear();drawing=false;
            int i=Station;
            var old=Active;
            old.gameObject.SetActive(false);
            Destroy(old.gameObject);
            var copy=stations[i]=Instantiate(templates[i],Site(i),Facing(i));
            copy.name=Names[i]+" / inspect my FSM";
            copy.gameObject.SetActive(true);
            pointer=hand=Home+Vector3.right*(i==2?-.36f:i==4 && rune!=1?-.2f:i==5||i==7?.31f:0);
            other=Home+Vector3.left*.31f;
            last=note="";
            trace.sharedMaterial=copy.accent;
            trace.positionCount=0;
            release=Vector3.zero;
            age=pathLength=clock=peak=0;
            guided=started=missing=false;
            score=-1;
            Prepare();
        }
        void Visit(int i){
            if(Station!=i){Fresh();rune=0;}
            Station=i;
            yaw=(i-3)*45;pitch=i==7?9:16;
            if(!liveOpenXR){
                eye.fieldOfView=78;
                eye.transform.localPosition=new Vector3(0,i==7?1.28f:1.65f,i==7?-.09f:-.055f);
            }
            rig.SetPositionAndRotation(Site(i),Facing(i));
            if(liveOpenXR && head!=null){
                var offset=rig.rotation*head.centerEyePosition.ReadValue();
                rig.position-=new Vector3(offset.x,0,offset.z);
            }
            Fresh();
        }
        void Practice(bool guide){
            if(!liveOpenXR)Visit(Station);
            started=true;guided=guide;held=true;
            mix?.Play(YardAudio.Cue.Grip,Active.dock.position,.34f);
        }
        void Walk(Keyboard kb,Mouse m){
            if(m!=null && m.rightButton.isPressed){
                var delta=m.delta.ReadValue();
                yaw+=delta.x*.15f;
                pitch=Mathf.Clamp(pitch-delta.y*.15f,-70,76);
            }
            eye.transform.rotation=Quaternion.Euler(pitch,yaw,0);
            if(kb==null)return;
            var axis=new Vector3(kb.dKey.ReadValue()-kb.aKey.ReadValue(),0,kb.wKey.ReadValue()-kb.sKey.ReadValue());
            var target=Vector3.ClampMagnitude(new Vector3(eye.transform.position.x,0,eye.transform.position.z)+Quaternion.Euler(0,yaw,0)*axis.normalized*2.7f*Time.unscaledDeltaTime,8.45f);
            // Keep walkers on the clear inner promenade, outside the equipment.
            for(int i=0;i<8;i++){
                var point=Site(i)+Facing(i)*new Vector3(-1.39f,0,2.41f);
                if((target-point).sqrMagnitude<1.15f)return;
            }
            rig.position=target-rig.rotation*new Vector3(0,0,eye.transform.localPosition.z);
            if(kb.eKey.wasPressedThisFrame){
                int best=0;
                for(int i=1;i<8;i++)if((target-Site(i)).sqrMagnitude<(target-Site(best)).sqrMagnitude)best=i;
                Visit(best);
            }
        }
        void TrackEye(){
            if(head==null || !head.added || !head.isTracked.isPressed)return;
            eye.transform.localPosition=head.centerEyePosition.ReadValue();
            eye.transform.localRotation=head.centerEyeRotation.ReadValue();
        }
        void XR(){
            head=InputSystem.GetDevice<XRHMD>();
            if(head==null || !head.isTracked.isPressed || !XRSettings.isDeviceActive){
                if(floorReady){floorReady=false;Fresh();waitForOpen=true;right.gameObject.SetActive(false);left.gameObject.SetActive(false);}
                Active.sign.text="Waiting for your headset";return;
            }
            TrackEye();
            if(!floorReady){
                var systems=new List<XRInputSubsystem>();
                SubsystemManager.GetSubsystems(systems);
                foreach(var system in systems)if(system.running && (system.GetTrackingOriginMode() & TrackingOriginModeFlags.Floor)!=0)floorReady=true;
                if(!floorReady){Active.sign.text="Use floor tracking";return;}
                Visit(Station);
            }
            if(next.WasPressedThisFrame()){Visit((Station+1)%8);waitForOpen=true;}
            if(prev.WasPressedThisFrame()){Visit((Station+7)%8);waitForOpen=true;}
            if(reset.WasPressedThisFrame()){rune=0;Fresh();waitForOpen=true;mix?.Play(YardAudio.Cue.Reset,eye.transform.position);}
            rightCurl=rightGrip.ReadValue<float>();
            leftCurl=leftGrip.ReadValue<float>();
            if(rightCurl<=0 && grip.IsPressed())rightCurl=1;
            if(leftCurl<=0 && second.IsPressed())leftCurl=1;
            float threshold=held?.35f:.55f;
            Grasp((rightCurl>=threshold || grip.WasPressedThisFrame()) &&
                (!Pair || leftCurl>=threshold || second.WasPressedThisFrame()));
        }
        void Update(){
            if(blocked)return;
            var kb=Keyboard.current;
            var m=Mouse.current;
            if(liveOpenXR){XR();if(!floorReady)return;}
            else{
                if(InputSystem.GetDevice<XRHMD>()!=null || XRSettings.isDeviceActive || Foreign(XRController.rightHand,r)||Foreign(XRController.leftHand,l)){
                    blocked=true;ReleaseDevices();return;
                }
                int key=pending;pending=-1;
                if(kb!=null){
                    for(int i=0;i<8;i++)if(kb[(Key)((int)Key.Digit1+i)].wasPressedThisFrame)key=i;
                    if(kb.rKey.wasPressedThisFrame)key=8;
                    if(kb.spaceKey.wasPressedThisFrame)key=9;
                    if(kb.enterKey.wasPressedThisFrame)key=10;
                    if(kb.tKey.wasPressedThisFrame)missing=!missing;
                }
                if(key>=0 && key<8)Visit(key);
                if(key==8){rune=0;Visit(Station);mix?.Play(YardAudio.Cue.Reset,eye.transform.position);}
                if(key==9||key==10)Practice(key==9);
                Walk(kb,m);
            }
            if(started){
                float before=clock;
                clock+=Mathf.Min(Time.unscaledDeltaTime,.055f);
                if(before<.35f && clock>=.35f)Active.Begin();
                if(!liveOpenXR && clock>.35f){
                    if(guided){if(clock>.51f)Guide(clock-.51f);}else Manual(kb,m);
                }
            }
            if(!liveOpenXR && started && Station==3){
                if(guided && last=="Let go" && age>.08f)Grasp(false);
                if(!guided && m!=null && m.leftButton.wasReleasedThisFrame)Grasp(false);
            }
            if(!liveOpenXR){
                var rest=new Vector3(.33f,eye.transform.localPosition.y-.315f,.415f);
                Feed(r,started?hand:rest,!missing);
                Feed(l,started && Pair?other:new Vector3(started?-.435f:-rest.x,rest.y,rest.z),true);
            }
        }
        void Manual(Keyboard kb,Mouse m){
            if(m!=null && m.leftButton.isPressed){
                var p=m.position.ReadValue();
                float x=Mathf.Clamp((p.x/Screen.width-.5f)*1.6f,-.6f,.6f);
                float y=Mathf.Clamp((p.y/Screen.height-.5f)*1.45f,-.39f,.49f);
                pointer=Home+(Station==3?new Vector3(x*.35f,0,y):new Vector3(x,y,0));
            }
            if(Station==5||Station==7){
                bool pull=kb!=null && kb.cKey.isPressed;
                pointer=Home+new Vector3(Station==5 && pull?.13f:.31f,0,Station==7 && pull?-.24f:0);
                other=Vector3.MoveTowards(other,new Vector3(-pointer.x,pointer.y,pointer.z),Time.unscaledDeltaTime*1.6f);
            }
            hand=Vector3.MoveTowards(hand,pointer,Time.unscaledDeltaTime*3);
        }
        void Guide(float t){
            float stroke=t<.55f?Mathf.Lerp(0,-.29f,t/.55f):Mathf.Lerp(-.29f,.38f,(t-.55f)/.39f);
            switch(Station){
                case 0:hand.x=Mathf.Sin(t*4)*.22f;missing=t>.35f && t<1.25f;break;
                case 1:hand.x=stroke;break;
                case 2:hand.x=Mathf.Lerp(-.36f,.36f,(t-.55f)/.58f);break;
                case 3:hand.z=Home.z+stroke;break;
                case 4:if(last=="Practice")hand=Home+Pattern(rune,Mathf.Clamp01((age-.2f)/1.12f));break;
                case 6:
                    float a=Mathf.Clamp01((age-.2f)/1.12f)*Mathf.PI*2;
                    hand=Home+new Vector3(.21f*Mathf.Sin(a),.21f-.21f*Mathf.Cos(a),0);break;
                case 5: hand.x=Mathf.Lerp(.31f,.13f,t/.22f);other.x=-hand.x;break;
                case 7: hand.z=other.z=Mathf.Lerp(.54f,.30f,t/.23f);break;
            }
        }
        static void Feed(XRController device,Vector3 position,bool valid)
        {
            using(StateEvent.From(device,out var e))
            {
                device.isTracked.WriteValueIntoEvent(valid?1f:0f,e);
                device.trackingState.WriteValueIntoEvent(valid?3:0,e);
                device.devicePosition.WriteValueIntoEvent(position,e);
                device.deviceRotation.WriteValueIntoEvent(Quaternion.identity,e);
                InputSystem.QueueEvent(e);
            }
        }

        void Launch(){
            var ball=Active.body;
            if(mix){
                var sound=ball.gameObject.AddComponent<LaneSound>();
                sound.mix=mix;sound.isBall=true;
                foreach(var pin in Active.pins){
                    var contact=pin.gameObject.AddComponent<LaneSound>();
                    contact.mix=mix;contact.ball=ball;
                }
            }
            ball.position=Active.ball.position;
            foreach(var pin in Active.pins)pin.GetComponent<Rigidbody>().isKinematic=false;
            ball.isKinematic=false;
            ball.maxAngularVelocity=110;
            float speed=Mathf.Clamp(peak*3.8f,4.7f,10);
            var direction=Active.transform.TransformDirection(new Vector3(Mathf.Clamp(release.x/Mathf.Max(peak,.2f),-.22f,.22f),0,1).normalized);
            ball.linearVelocity=direction*speed;
            ball.angularVelocity=Vector3.Cross(Vector3.up,direction)*(speed/.11f);
        }
        void LateUpdate(){
            if(blocked || !Active || liveOpenXR && !floorReady)return;
            bool valid=reader.Read("poseValid") is true;
            right.gameObject.SetActive(valid);
            if(valid){
                right.localPosition=(Vector3)reader.Read("position");
                right.localRotation=(Quaternion)reader.Read("rotation");
            }
            var lc=XRController.leftHand;
            left.gameObject.SetActive(lc!=null && lc.isTracked.isPressed);
            if(lc!=null){left.localPosition=lc.devicePosition.ReadValue();left.localRotation=lc.deviceRotation.ReadValue();}
            AnimateGloves();
            var a=Active;
            string state=a.State??"Ready";
            bool entered=state!=last;
            if(entered){
                Debug.Log("YARD "+Names[Station]+" -> "+state);
                age=0;last=state;
                mix?.Enter(Station,state,right.position,a);
                if(state=="Repeat"){trace.positionCount=0;previous=first;}
                if(Station==4 && state=="Replay"){
                    // Keep the player's line. Only the white dot follows the saved positions.
                    score=Fit(trace,rune);
                    aim=rig.InverseTransformDirection(previous-first);
                    aim.z=0;
                    a.pattern.enabled=false;
                }
            }
            age+=Time.deltaTime;
            if(liveOpenXR && held && Station!=0 && (!valid || Pair && !left.gameObject.activeSelf)){
                Fresh();waitForOpen=true;return;
            }
            Gear(a,state,valid);
            if(a!=Active)return;
            Display(a,state,valid);
            if(mix && Station==3)
                mix.Motion(YardAudio.Cue.Roll,a.ball.position,state=="Rolling"?a.body.linearVelocity.magnitude:0);
            if(mix && (Station==0||Station==4||Station==6)){
                bool paint=valid && held && (state=="Practice"||state=="Repeat");
                var tip=a.bat.TransformPoint(InkTip);
                float speed=paint && drawing?Vector3.Distance(lastTip,tip)/Mathf.Max(Time.deltaTime,.001f):0;
                mix.Motion(YardAudio.Cue.Brush,tip,speed);
                lastTip=tip;drawing=paint;
            }
            if((state=="Success" || state=="Miss" || state=="Interrupted") && age>2.1f && (!liveOpenXR || !held)){
                if(Station==4 && state=="Success")rune=(rune+1)%3;
                if(liveOpenXR || Station==2 || Station==3 || Station==4){
                    if(guided && Station==4 && state=="Success" && rune!=0) Practice(true);
                    else Fresh();
                    return;
                }
            }
            if(a.ballShadow && a.ball){
                var pos=a.ball.localPosition;
                a.ballShadow.localPosition=new Vector3(pos.x,.047f,pos.z);
                a.ballShadow.gameObject.SetActive(pos.y>0);
            }
            if(Station==3){
                if((state=="Practice" || state=="Let go") && reader.Read("velocity") is Vector3 velocity && velocity.z>peak){
                    peak=velocity.z;release=velocity;
                }
                if(a.body.position.y<-2 && !a.body.isKinematic)a.body.isKinematic=true;
                foreach(var p in a.pins)if(p.position.y<-2)p.GetComponent<Rigidbody>().isKinematic=true;
                if(state=="Rolling"){
                    if(entered)Launch();
                    foreach(var pin in a.pins)
                        if(Vector3.Dot(pin.up,Vector3.up)<.86f){a.Send("HIT");return;}
                    if(age>5 || a.body.position.y<-1)a.Send("MISS");
                }
            }
            if(Station==4 || Station==6){
                if(a.replayDot){
                    a.replayDot.gameObject.SetActive(state=="Replay");
                    if(state=="Replay" && a.Read("position") is Vector3 saved)
                        a.replayDot.position=rig.TransformPoint(saved);
                }
                if((state=="Practice" || state=="Repeat") && a.Read("position") is Vector3 p){
                    // Record and Compare already report the rotated tip in tracking space.
                    Vector3 v=rig.TransformPoint(p);
                    if(state=="Practice"){
                        if(trace.positionCount==0)first=v;
                        else if(trace.positionCount>1){
                            float step=Vector3.Distance(trace.GetPosition(trace.positionCount-2),previous);
                            if(step>.008f)pathLength+=step;
                        }
                    }
                    Ink(v);
                }
                if(state=="Check" && entered){
                    bool match=Station==4 || (a.Read("errorMetres") is float error && error>=0 && error<.165f);
                    bool ok=pathLength>.32f && match;
                    if(Station==4)ok &= score>=.89f;
                    Debug.Log("YARD path "+pathLength+" error "+a.Read("errorMetres"));
                    if(!ok)note=Station==4?"Follow the outline and finish where you started.":"Try a bigger loop. Take 1.5 seconds to draw it.";
                    a.Send(ok?"VALID":"RETRY");
                }
                if(state=="Cast"){
                    a.ball.gameObject.SetActive(true);
                    a.ball.localPosition=Vector3.Lerp(new Vector3(0,1.23f,.58f),a.gate.localPosition+aim,age/.68f);
                    if(age>=.68f){
                        bool hit=aim.magnitude<.16f;
                        if(!hit)note="You missed. Try finishing closer to where you started.";
                        a.ball.gameObject.SetActive(false);
                        a.Send(hit?"HIT":"MISS");
                    }
                }
            }
            if(state!="Success")return;
            float t=Mathf.Clamp01(age);
            switch(Station){
                case 4:case 6:
                    a.gate.localRotation=Quaternion.Euler(80*t,0,0);
                    if(Station==4 && rune==2)a.pattern.transform.localScale=Vector3.one*(1+.18f*Mathf.Sin(age*9));
                    break;
                case 5:a.gate.localPosition=new Vector3(0,1.2f+2.35f*t,3);break;
            }
        }

        static readonly Color Navy=new Color32(12,24,42,255);
        static readonly Color Mint=new Color32(96,239,199,255);
        static readonly Color Paper=new Color32(233,243,252,255);
        static readonly Color Slate=new Color32(38,60,84,255);
        static readonly Color Orange=new Color32(255,160,97,255);
        static void Panel(Rect r,Color c,float radius=0)
        {
            GUI.DrawTexture(r,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,c,0,radius);
        }
        static void Label(float x,float y,float w,string text,int size,Color color,bool bold=false)
        {
            var style=new GUIStyle(GUI.skin.label){fontSize=size,fontStyle=bold?FontStyle.Bold:FontStyle.Normal,
                alignment=TextAnchor.MiddleLeft,normal={textColor=color}};
            GUI.Label(new Rect(x,y,w,size+14),text,style);
        }
        void Button(int id,float x,float y,float w,string text,bool active=false)
        {
            var rect=new Rect(x,y,w,44);
            Panel(rect,active?Accent(Station):rect.Contains(Event.current.mousePosition)?new Color32(60,90,118,255):Slate,11);
            if(id<8) Panel(new Rect(x+12,y+18,8,8),active?Navy:Accent(id),4);
            Label(x+(id<8?24:13),y+6,w-19,text,id<8?16:18,active?Navy:Paper,true);
            if(GUI.Button(rect,GUIContent.none,GUIStyle.none)) pending=id;
        }
        void OnGUI()
        {
            if(liveOpenXR)return;
            float scale=Mathf.Min(Screen.width/1280f,Screen.height/720f);
            var old=GUI.matrix;
            GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-1280*scale)/2,(Screen.height-720*scale)/2,0),Quaternion.identity,Vector3.one*scale);
            float extra=(Screen.width/scale-1280)*.5f;
            Panel(new Rect(-extra,0,1280+extra*2,82),Navy);
            // A three-stroke K, drawn at the same scale as the controls.
            Panel(new Rect(26,23,7,36),Mint,3);
            var logo=GUI.matrix;
            GUI.matrix=logo*Matrix4x4.TRS(new Vector3(36,41,0),Quaternion.Euler(0,0,-44),Vector3.one);
            Panel(new Rect(-1,-3.5f,27,7),Mint,3);
            GUI.matrix=logo;
            GUI.matrix=logo*Matrix4x4.TRS(new Vector3(36,41,0),Quaternion.Euler(0,0,44),Vector3.one);
            Panel(new Rect(-1,-3.5f,27,7),Mint,3);
            GUI.matrix=logo;
            Label(70,9,182,"Motion Yard",26,Paper,true);
            Label(71,42,183,"KITAWOLF STUDIOS",14,Mint,true);
            if(blocked) Label(300,24,930,"XR is on. Stop Play and tick Live Open XR on Motion Yard.",22,Orange);
            else if(Active){
                for(int i=0;i<8;i++)Button(i,250+i*127,19,120,(i+1)+"  "+Names[i],i==Station);
                Panel(new Rect(-extra,605,1280+extra*2,115),Navy);
                Label(24,613,760,"SYNTHETIC   /   "+(!started?"READY":guided?"GUIDE":"TRY")+"   /   "+Actions[Station]+"    >    "+Active.State,18,Accent(Station),true);
                Label(24,646,765,Station==4 && Active.State=="Replay"?"That's your stroke. Watch the white dot replay it.":note!=""?note:tips[Station],22,Paper);
                Label(24,681,1160,"WASD to walk    /    Right-drag to look around    /    E for the nearest station    /    1-8 to choose    /    Enter to try again",16,Paper);
                if((Station==4 || Station==6) && (Active.State=="Practice" || Active.State=="Repeat" || Active.State=="Replay"))
                    Panel(new Rect(24,681,718*Mathf.Clamp01(age/1.5f),3),Accent(Station));
                Button(9,791,630,172,"Space   Guide",guided);
                Button(10,975,630,148,"Enter   Try",started&&!guided);
                Button(8,1135,630,118,"R   Reset");
            }
            GUI.matrix=old;
        }
        Color Accent(int i){ColorUtility.TryParseHtmlString("#"+Palette[i],out var c);return c;}
    }
}
