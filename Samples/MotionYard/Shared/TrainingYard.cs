using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.InputSystem.XR;

namespace Kitawolf.Yard
{
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public sealed class TrainingYard : MonoBehaviour
    {
        public static readonly string[] Names = new[]{"Signal","Stroke","Paddle","Bowling","Air ink","Clap"};
        public YardBridge reader;
        public YardBridge[] stations;
        public Transform right,left;
        public LineRenderer trace;
        public Material plinth,trim,warm,chalk;

        public static readonly string[] Palette={"63EDCE","FFD06B","FF9377","7EDFFF","DCACFF","BEF37D"};
        readonly string[] goals={"Recover tracking","Finish the stroke","Strike the ball","Clear the lane","Trace a spell","Open the gate"};
        Color Accent(int index)
        {
            ColorUtility.TryParseHtmlString("#"+Palette[index],out var c);
            return c;
        }
        readonly string[] tips = {
            "Press T to lose the signal. Press T again to recover.",
            "Pull left, reverse, then sweep right past centre.",
            "Slide right through the ball. Watch the contact response.",
            "Start still, then swipe quickly to roll the ball.",
            "Draw for 1.5 seconds. Watch your spell play back.",
            "Hold C to bring both hands together and open the gate."
        };
        readonly string[] results = {"Signal restored","Follow-through","Clean contact","Roll released","Spell cast","Gate opened"};
        public YardBridge Active {get;private set;}
        public int Station {get;private set;}
        XRController l,r;
        float clock,successTime;
        bool guided,started,missing;
        Vector3 pointer,hand,other;
        string previous;
        int pending=-1;
        bool blocked;

        void Start()
        {
            // Synthetic devices are temporary and should never override a connected rig.
            if(XRController.leftHand!=null || XRController.rightHand!=null){blocked=true;return;}
            r=InputSystem.AddDevice<XRController>();
            InputSystem.SetDeviceUsage(r,CommonUsages.RightHand);
            l=InputSystem.AddDevice<XRController>();
            InputSystem.SetDeviceUsage(l,CommonUsages.LeftHand);
            SelectStation(0);
        }
        void OnDestroy() => ReleaseDevices();
        void ReleaseDevices()
        {
            if(r!=null && r.added) InputSystem.RemoveDevice(r);
            if(l!=null && l.added) InputSystem.RemoveDevice(l);
        }

        public void SelectStation(int index)
        {
            if(blocked) return;
            if(Active){Active.gameObject.SetActive(false); Destroy(Active.gameObject);}
            Station=index;
            Active=Instantiate(stations[index]);
            trace.sharedMaterial=Active.accent;
            Active.name=Names[index]+"  /  inspect my FSM";
            pointer=new Vector3(index==2?-.48f:index==5?.48f:0,0,0);
            other=Vector3.left*.48f;
            hand=pointer;
            trace.positionCount=0;
            previous="";
            guided=started=missing=false;
            successTime=clock=0;
        }
        public void Practice(bool automatic)
        {
            SelectStation(Station);
            guided=automatic;
            started=true;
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
        void Update()
        {
            if(blocked) return;
            Camera.main.orthographicSize=4.05f*Mathf.Max(1f,(16f/9f)/Camera.main.aspect);
            if((XRController.rightHand!=null && XRController.rightHand!=r) ||
               (XRController.leftHand!=null && XRController.leftHand!=l))
            {
                blocked=true;
                Active.gameObject.SetActive(false);
                ReleaseDevices();
                return;
            }
            int key=pending;
            pending=-1;
            var kb=Keyboard.current;
            if(kb!=null)
            {
                for(int n=0;n<6;n++) if(kb[(Key)((int)Key.Digit1+n)].wasPressedThisFrame) key=n;
                if(kb.rKey.wasPressedThisFrame) key=6;
                if(kb.spaceKey.wasPressedThisFrame) key=7;
                if(kb.enterKey.wasPressedThisFrame) key=8;
                if(kb.tKey.wasPressedThisFrame) missing=!missing;
            }
            if(key>=0 && key<6) SelectStation(key);
            if(key==6) SelectStation(Station);
            if(key==7 || key==8) Practice(key==7);
            if(started)
            {
                float before=clock;
                clock+=Mathf.Min(Time.unscaledDeltaTime,.055f);
                if(before<.35f && clock>=.35f) Active.Begin();
                float t=clock-.35f;
                if(t>.16f)
                {
                    if(guided) Guide(t-.16f);
                    else Manual(kb);
                }
            }
            Feed(r,hand,!missing);
            Feed(l,other,true);
        }
        void Manual(Keyboard kb)
        {
            var mouse=Mouse.current;
            if(mouse!=null && mouse.leftButton.isPressed)
            {
                Vector2 p=mouse.position.ReadValue();
                pointer=new Vector3(Mathf.Clamp((p.x/Screen.width-.5f)*1.8f,-.65f,.65f),
                    Mathf.Clamp((p.y/Screen.height-.5f)*1.2f,-.27f,.54f),0);
            }
            if(Station==5)
            {
                float x=kb!=null && kb.cKey.isPressed ? .045f : .48f;
                hand.x=Mathf.MoveTowards(hand.x,x,Time.unscaledDeltaTime*2);
                other.x=-hand.x;
            }
            else hand=Vector3.MoveTowards(hand,pointer,4*Time.unscaledDeltaTime);
        }
        void Guide(float t)
        {
            float Slide(float a,float b,float span)=>Mathf.Lerp(a,b,t/span);
            switch(Station)
            {
                case 0: missing=t>.35f && t<1.35f;break;
                case 1: hand.x=t<.65f?Slide(0,-.35f,.65f):Mathf.Lerp(-.35f,.42f,(t-.65f)/.52f);break;
                case 2: hand.x=Slide(-.48f,.5f,1.1f);break;
                case 3: hand.z=Slide(0,.55f,.31f);break;
                case 4:
                    float a=Mathf.Clamp01(t/1.2f)*Mathf.PI*2;
                    hand=new Vector3(.32f*Mathf.Sin(a),.2f-.2f*Mathf.Cos(a),0);
                    break;
                case 5: hand.x=Slide(.48f,.045f,.42f);other.x=-hand.x;break;
            }
        }

        static Vector3 World(Vector3 p)=>new Vector3(0,.9f,0)+p*4;
        void LateUpdate()
        {
            if(blocked || !Active) return;
            bool tracked=reader.Read("poseValid") is true;
            right.gameObject.SetActive(tracked);
            if(tracked && reader.Read("position") is Vector3 p) right.position=World(p);
            left.gameObject.SetActive(Station==5);
            left.position=World(other);
            string state=Active.State;
            if(previous!=state)
            {
                Debug.Log("YARD "+Names[Station]+" -> "+state);
                if(state=="Replay") trace.positionCount=0;
                previous=state;
            }
            if(Active.bat) Active.bat.position=right.position+Vector3.up*.4f;
            if(Station==4 && (state=="Practice" || state=="Replay") &&
                Active.Read("position") is Vector3 point && trace.positionCount<512)
            {
                Vector3 v=World(point);
                if(trace.positionCount==0 || Vector3.Distance(trace.GetPosition(trace.positionCount-1),v)>.012f)
                {
                    trace.positionCount++;
                    trace.SetPosition(trace.positionCount-1,v);
                }
            }
            if(Active.ballShadow)
            {
                var b=Active.ball.position;
                Active.ballShadow.position=new Vector3(b.x,.032f,b.z);
            }
            if(state!="Success") return;
            successTime+=Time.unscaledDeltaTime;
            float t=Mathf.Clamp01(successTime);
            if(Active.gate) Active.gate.position=new Vector3(0,.75f+1.58f*t,2);
            if(Station==2 && Active.Read("relativeVelocity") is Vector3 velocity)
                Active.ball.position=new Vector3(Mathf.Clamp(velocity.x*2,-2,2)*t,1.3f+4*t*(1-t)-1.06f*t*t,3*t);
            if(Station==3 && Active.Read("speed") is float speed)
            {
                float z=Mathf.Min(3.3f,-1+successTime*Mathf.Clamp(speed*2,3,7));
                Active.ball.position=new Vector3(0,.25f,z);
                foreach(var pin in Active.pins)
                {
                    float fraction=Mathf.Clamp01((z+.42f-pin.position.z)*1.8f);
                    pin.rotation=Quaternion.Euler(86*fraction,0,-pin.position.x*50*fraction);
                    pin.position=new Vector3(pin.position.x,.42f-.23f*fraction,pin.position.z);
                }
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
            if(id<6) Panel(new Rect(x+12,y+18,8,8),active?Navy:Accent(id),4);
            Label(x+(id<6?28:13),y+6,w-15,text,18,active?Navy:Paper,true);
            if(GUI.Button(rect,GUIContent.none,GUIStyle.none)) pending=id;
        }
        void OnGUI()
        {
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
            if(blocked){Label(290,24,920,"Disconnect XR controllers and restart this desktop sample.",24,Orange);GUI.matrix=old;return;}
            if(Active)
            {
                Color ink=Accent(Station);
                for(int j=0;j<6;j++)
                {
                    Button(j,261+j*166,19,156,(j+1)+"   "+Names[j],Station==j);

                }
                string state=Active.State??"Ready";
                Panel(new Rect(24,118,302,267),new Color32(9,14,25,66),18);
                Panel(new Rect(24,112,302,267),Navy,18);
                Panel(new Rect(42,316,266,45),Slate,10);
                Label(57,324,245,"DESKTOP  /  SYNTHETIC",16,Paper,true);
                Label(44,129,270,"0"+(Station+1)+"    /    "+Names[Station].ToUpperInvariant(),17,ink,true);
                Label(44,161,279,state=="Success"?results[Station]:goals[Station],27,Paper,true);
                Panel(new Rect(44,213,260,1),Slate);
                bool tracked=reader.Read("poseValid") is true;
                string signal=reader.Read("connected") is true ? (tracked?"Tracked":"No signal") : "Offline";
                Label(44,227,118,"Controller",17,Paper);
                Label(176,227,140,signal,18,tracked?Mint:Orange,true);
                Label(44,267,115,"Speed",17,Paper);
                Label(176,267,140,((float)(reader.Read("speed")??0f)).ToString("0.00")+" m/s",18,Paper,true);

                Panel(new Rect(-extra,614,1280+extra*2,106),Navy);
                Panel(new Rect(-extra,614,1280+extra*2,3),ink);
                Label(30,627,745,(guided?"GUIDE":started?"YOUR TURN":"SELECT A MODE")+"    /    FSM   "+state.ToUpperInvariant(),17,ink,true);
                Label(30,663,750,tips[Station],21,Paper);
                Button(7,786,645,181,"Space   Guide",true);
                Button(8,979,645,151,"Enter   Try");
                Button(6,1142,645,114,"R   Reset");
            }
            GUI.matrix=old;
        }
    }
}
