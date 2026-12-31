using UnityEngine;
using UnityEditor;
using System.Linq;
using System.Collections.Generic;

namespace Kitawolf.Yard.Editor
{
    public static partial class YardBuilder
    {
        sealed partial class Studio
        {
            readonly TrainingYard yard;
            readonly Material stone=Paint("Travertine","FFE2B7"), marble=Paint("Limestone","FFF4DE"),
                rim=Paint("Bronze","D79846"), navy=Paint("Aegean","153552"), teal=Paint("Glaze","11979B"),
                pine=Paint("Cypress","155149"), leaf=Paint("Olive","498654"), wood=Paint("Maple","DE944B"),
                honey=Paint("Honey","F6BF74"), tile=Paint("Paving","D9BFA1"), far=Paint("Mist","6789A2"),
                near=Paint("Cliff","467886"), shade=new Material(Shader.Find("Kitawolf/Yard Contact"));
            static Transform Group(Transform parent,string name,Vector3 point,float angle=0){
                var t=new GameObject(name).transform;
                t.SetParent(parent,false);
                t.localPosition=point;
                t.localRotation=Quaternion.Euler(0,angle,0);
                return t;
            }
            static Transform Disc(Transform t,float x,float y,float z,float d,float h,Material mat)
                =>Shape(t,"Drum",new Vector3(x,y,z),new Vector3(d,h*.5f,d),mat,PrimitiveType.Cylinder);
            static Transform Egg(Transform t,Vector3 pos,Vector3 scale,Material mat)
                =>Shape(t,"Crown",pos,scale,mat,PrimitiveType.Sphere);
            static Vector3 Radial(float angle,float distance)=>Quaternion.Euler(0,angle,0)*Vector3.forward*distance;
            void Shadow(Transform t,float x,float z,float w,float d){
                Shape(t,"Shade",new Vector3(x,.034f,z),new Vector3(w,d,1),shade,PrimitiveType.Quad).Rotate(90,0,0);
            }
            static TextMesh Words(Transform t,string value,float x,float y,float z,float size){
                var label=Group(t,"Instructions",new Vector3(x,y,z)).gameObject.AddComponent<TextMesh>();
                label.fontSize=64;
                label.characterSize=size/6.4f;
                label.anchor=TextAnchor.MiddleCenter;
                label.alignment=TextAlignment.Center;
                label.text=value;
                return label;
            }
            // Keep individual station props editable. Batch only fixed scenery by material.
            void Batch(Transform root){
                var parts=root.GetComponentsInChildren<MeshFilter>();
                foreach(var group in parts.GroupBy(p=>p.GetComponent<Renderer>().sharedMaterial).ToArray()){
                    if(group.Key==grove)continue;
                    var mesh=new Mesh{name=group.Key.name,indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};
                    mesh.CombineMeshes(group.Select(p=>new CombineInstance{
                        mesh=p.sharedMesh,transform=root.worldToLocalMatrix*p.transform.localToWorldMatrix}).ToArray());
                    AssetDatabase.CreateAsset(mesh,Folder+"/Court "+mesh.name+".asset");
                    var node=Group(root,mesh.name,Vector3.zero);
                    node.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
                    node.gameObject.AddComponent<MeshRenderer>().sharedMaterial=group.Key;
                    foreach(var p in group) UnityEngine.Object.DestroyImmediate(p.gameObject);
                }
            }
            public Studio(TrainingYard y,Camera camera){
                yard=y;
                shade.name="Shade";
                AssetDatabase.CreateAsset(shade,Folder+"/Shade.mat");
                wood.SetFloat("_Grain",1);
                honey.SetFloat("_Grain",1);
                y.trim=Paint("Jade","47FFE0");
                y.trim.SetFloat("_Glow",1);
                y.warm=Paint("Vermilion","F54A24");
                y.chalk=marble;
                var root=Group(null,"The Hesperides  /  Court",Vector3.zero);
                var sky=new Material(Shader.Find("Kitawolf/Yard Outlook")){name="Dome"};
                AssetDatabase.CreateAsset(sky,Folder+"/Dome.mat");
                Orb(null,"Sky",0,0,0,520,sky);
                var sea=Paint("Sea","287AAD");
                sea.SetFloat("_Sea",1);
                Box(null,"Sea",0,-4,0,300,.2f,300,sea);
                var random=new System.Random(83);
                for(int layer=0;layer<2;layer++){
                    // A jagged, continuous ridge with faceted cliff faces.
                    var points=new List<Vector3>();
                    var triangles=new List<int>();
                    for(int j=0;j<=144;j++){
                        float a=(j%144)*2.5f;
                        float h=layer==0?10+9*Mathf.Sin(a*.12f)+9*(float)random.NextDouble():
                            1+5*Mathf.Sin(a*.08f)+5*(float)random.NextDouble();
                        float r=layer==0?114:76;
                        points.Add(j==144?points[0]:Radial(a,r)+Vector3.up*h);
                        points.Add(Radial(a,r-18)+Vector3.down*6);
                        if(j>0){int k=j*2;triangles.AddRange(new[]{k-2,k,k-1,k-1,k,k+1});}
                    }
                    var m=new Mesh{name="Ridge"+layer,vertices=points.ToArray(),triangles=triangles.ToArray()};
                    m.RecalculateNormals();
                    AssetDatabase.CreateAsset(m,Folder+"/"+m.name+".asset");
                    var cliff=Group(null,m.name,Vector3.zero);
                    cliff.gameObject.AddComponent<MeshFilter>().sharedMesh=m;
                    cliff.gameObject.AddComponent<MeshRenderer>().sharedMaterial=layer==0?far:near;
                }
                Disc(root,0,-2.6f,0,32,5.16f,tile);
                Disc(root,0,-.05f,0,28,.1f,floor);
                Disc(root,0,.002f,0,12,.004f,navy);
                Disc(root,0,.005f,0,11.6f,.004f,rim);
                Disc(root,0,.008f,0,11.45f,.004f,inset);
                Disc(root,0,.011f,0,3.5f,.004f,teal);
                for(int i=0;i<32;i++){
                    float a=i*11.25f;
                    var t=Group(root,"Bay",Radial(a,13.5f),a);
                    Box(t,"Entablature",0,5.85f,.2f,2.85f,.52f,1.38f,stone);
                    Box(t,"Cornice",0,6.17f,.2f,2.86f,.14f,1.54f,marble);
                    Box(t,"Frieze",0,5.86f,-.5f,2.77f,.23f,.055f,teal);
                    for(int d=-2;d<=2;d++)
                        Box(t,"Lozenge",d*.49f,5.86f,-.537f,.108f,.108f,.025f,rim).Rotate(0,0,45);
                    Box(t,"Gilt",0,5.68f,-.51f,2.76f,.065f,.07f,rim);
                    if(i!=0) Box(t,"Parapet",0,.24f,1.42f,3.02f,.58f,.35f,stone);
                    if(i!=0)Box(t,"Coping",0,.56f,1.42f,3.04f,.083f,.47f,marble);
                    if(i%4!=0){
                        Box(t,"Foot",0,.16f,0,1,.35f,1,marble);
                        Disc(t,0,.42f,0,.9f,.18f,rim);
                        Disc(t,0,2.88f,0,.62f,4.8f,marble);
                        for(int k=0;k<12;k++){
                            var p=Radial(k*360f/12,.292f);
                            Disc(t,p.x,2.88f,p.z,.075f,4.69f,stone);
                        }
                        Disc(t,0,5.22f,0,.79f,.18f,rim);
                        Disc(t,0,5.39f,0,.97f,.2f,marble);
                        Box(t,"Capital",0,5.53f,0,1.16f,.17f,1.16f,marble);
                        Shadow(t,-.52f,-1.16f,2.15f,5);
                    }
                    if(i%4==2){
                        Plant(t,i/4);
                        Leaves(root,i/4);
                        for(int slat=0;slat<4;slat++)Box(t,"Seat",0,.46f,-3.44f+slat*.16f,3,.12f,.14f,wood);
                        Shadow(t,0,-3.2f,4,2);
                        Box(t,"Planter",0,.31f,-2.58f,3.25f,.6f,.58f,stone);
                        Box(t,"Lip",0,.62f,-2.58f,3.33f,.09f,.62f,rim);
                        foreach(int side in new[]{-1,1}) Box(t,"Leg",side,.2f,-3.2f,.28f,.4f,.6f,marble);
                    }
                    if(i%4==0){
                        Box(t,"Processional inset",0,.016f,-9,.075f,.005f,2,rim);
                        Box(t,"Compass",0,.019f,-12.55f,.13f,.005f,1.45f,marble);
                    }
                }
                // Small olive islands break up the horizon between the open bays.
                for(int j=0;j<12;j++){
                    float angle=12+j*30+Range(-4,4);
                    var isle=Group(root,"Islet",Radial(angle,32+j%4*4+Range(-2,2)),angle);
                    Egg(isle,new Vector3(0,-4.6f,0),new Vector3(Range(9,16),Range(5,7),8),near);
                    Egg(isle,new Vector3(2,-3.15f,.4f),new Vector3(Range(8,11),3.65f,7),leaf);
                    for(int tree=0;tree<3;tree++){
                        var t=Group(isle,"Olive",new Vector3(tree*1.65f-1,-1.9f,tree%2),tree*44);
                        Disc(t,0,1,0,.24f,2,wood);
                        Egg(t,new Vector3(-.68f,2,0),new Vector3(2.4f,1.72f,2),pine);
                        Egg(t,new Vector3(.6f,2.52f,.23f),new Vector3(2.25f,1.93f,2.23f),leaf);
                    }
                    if(j%3==0){
                        Box(isle,"Chapel",-.9f,.15f,2,2.5f,3.6f,2.65f,marble);
                        Egg(isle,new Vector3(-.9f,1.95f,2),new Vector3(2.63f,2.4f,2.63f),teal);
                    }
                }
                Pollen();
                Bake(root,sky);
                sea.SetTexture("_Mineral",stone.GetTexture("_Mineral"));EditorUtility.SetDirty(sea);
                Batch(root);
            }
            Mesh pinMesh;

            // Revolve the pin silhouette once. All six pins share the same editable mesh.
            public Transform Pin(Transform root,float x,float z)
            {
                if(!pinMesh)
                {
                    float[] h={-.4f,-.39f,-.31f,-.2f,-.12f,0,.135f,.19f,.235f,.29f,.34f,.39f,.45f,.5f,.53f};
                    float[] r={.115f,.13f,.166f,.186f,.18f,.144f,.087f,.08f,.081f,.09f,.108f,.115f,.103f,.07f,0};
                    const int sides=32;
                    var vertices=new Vector3[h.Length*sides];
                    var faces=new int[(h.Length-1)*sides*6];
                    int k=0;
                    for(int j=0;j<h.Length;j++)
                        for(int i=0;i<sides;i++)
                        {
                            float a=2*Mathf.PI*i/sides;
                            int p=j*sides+i, q=j*sides+(i+1)%sides;
                            vertices[p]=new Vector3(r[j]*Mathf.Cos(a),h[j],r[j]*Mathf.Sin(a));
                            if(j==0) continue;
                            faces[k++]=p-sides; faces[k++]=p; faces[k++]=q;
                            faces[k++]=q; faces[k++]=q-sides; faces[k++]=p-sides;
                        }
                    pinMesh=new Mesh{name="Turned pin",vertices=vertices,triangles=faces};
                    pinMesh.RecalculateNormals();
                    pinMesh.RecalculateBounds();
                    AssetDatabase.CreateAsset(pinMesh,Folder+"/Pin.asset");
                }
                var go=new GameObject("Pin");
                go.transform.SetParent(root,false);
                go.transform.localPosition=new Vector3(x,.42f,z);
                go.AddComponent<MeshFilter>().sharedMesh=pinMesh;
                go.AddComponent<MeshRenderer>().sharedMaterial=yard.chalk;
                foreach(float y in new[]{.175f,.24f})
                    Shape(go.transform,"Stripe",new Vector3(0,y,0),new Vector3(.176f,.017f,.176f),yard.warm,PrimitiveType.Cylinder);
                return go.transform;
            }

            public void Station(YardBridge b,int i){
                var t=b.transform;
                var accent=b.accent=Paint(t.name+" band",TrainingYard.Palette[i]);
                accent.SetFloat("_Glow",.83f);
                Disc(t,0,.008f,0,5,.012f,navy);
                Disc(t,0,.017f,0,4.86f,.008f,accent);
                Disc(t,0,.024f,0,4.76f,.006f,tile);
                Disc(t,0,.029f,0,1.3f,.003f,navy);
                Disc(t,0,.031f,0,1.19f,.002f,rim);
                Disc(t,0,.033f,0,1.14f,.002f,navy);
                for(int m=-2;m<=2;m++)Box(t,"Progress",m*.17f,.035f,1.86f,.1f,.008f,.075f,accent);
                Box(t,"Sockle",-1.76f,.1f,2.41f,.53f,.2f,.44f,stone);
                Box(t,"Pedestal",-1.76f,.23f,2.41f,.32f,.08f,.32f,rim);
                Box(t,"Badge",-1.76f,.92f,2.333f,.126f,.126f,.055f,accent).Rotate(0,0,45);
                Box(t,"Brass footing",-1.76f,.51f,2.41f,.13f,1.03f,.13f,rim);
                Box(t,"Frame",-1.76f,1.53f,2.48f,1.82f,1.15f,.1f,rim);
                Box(t,"Tablet",-1.76f,1.53f,2.42f,1.76f,1.09f,.12f,navy);
                Box(t,"Enamel",-1.76f,2.08f,2.42f,1.78f,.056f,.13f,accent);
                Words(t,"0"+(i+1)+"   /   "+t.name.ToUpperInvariant(),-1.76f,1.85f,2.345f,.163f).color=accent.color;
                Words(t,TrainingYard.Actions[i],-1.76f,1.61f,2.344f,.119f);
                b.sign=Words(t,"Ready",-1.76f,1.29f,2.345f,.114f);
                Equipment(b,i);
                Shadow(t,-1.76f,2.4f,1.6f,1);
                if(i==0 || i==1){
                    b.lights=new Transform[5];
                    for(int j=-2;j<=2;j++){
                        float h=i==0?1.4f+j*.34f:1.05f;
                        Box(t,"Stela",j*.41f,h/2,3.2f,.33f,h,.35f,navy);
                        b.lights[j+2]=Box(t,"Marker",j*.41f,h,3.2f,.34f,.11f,.36f,accent);
                    }
                }
                if(i==2){
                    b.ball=Orb(t,"Ball",0,1.23f,.54f,.12f,yard.warm);
                    b.bat=Group(t,"Paddle",new Vector3(-.33f,1.13f,.54f));
                    Box(b.bat,"Grip",0,-.035f,0,.032f,.16f,.033f,wood);
                    Racket(b.bat,accent);
                    Box(t,"Net",0,.44f,3.3f,2.45f,.86f,.075f,teal);
                    Box(t,"Tape",0,.88f,3.3f,2.5f,.06f,.1f,marble);
                    for(int j=-5;j<=5;j++) Box(t,"String",j*.21f,.45f,3.255f,.013f,.77f,.012f,navy);
                    for(int j=1;j<=4;j++) Box(t,"String",0,j*.17f,3.255f,2.44f,.013f,.012f,navy);
                }
                if(i==3) Lane(b);
                if(i==3 || i==2){
                    float d=i==3?.5f:.28f;
                    b.ballShadow=Shape(t,"Ball contact",new Vector3(0,.047f,b.ball.localPosition.z),new Vector3(d,d,1),shade,PrimitiveType.Quad);
                    b.ballShadow.Rotate(90,0,0);
                }
                if(i==0||i==1||i==5||i==2) Shadow(t,0,3.12f,4,1.35f);
                if(i==5){
                    foreach(int side in new[]{-1,1}) Box(t,"Rail",side*1.55f,1.65f,3,.25f,3.3f,.25f,navy);
                    b.gate=Box(t,"Gate",0,1.2f,3,2.86f,2.4f,.17f,teal);
                    for(int j=-3;j<=3;j++)Box(b.gate,"Inlay",j*.13f,0,-.55f,.012f,.91f,.12f,rim);
                }
                if(i==4 || i==6){
                    Box(t,"Stand",0,.65f,4,.15f,1.3f,.15f,rim);
                    b.gate=Group(t,"Target",new Vector3(0,1.58f,4));
                    for(int j=0;j<5;j++)Disc(b.gate,0,0,-j*.025f,1.46f-j*.28f,.05f,j%2==0?navy:accent).Rotate(90,0,0);
                    if(i==4){
                        b.ball=Orb(t,"Ember",0,1.25f,.62f,.19f,yard.warm);
                        for(int j=1;j<=6;j++) Orb(b.ball,"Flame",Mathf.Sin(j)*.15f,.06f*j,-j*.31f,1-j*.12f,accent);
                        b.ball.gameObject.SetActive(false);
                    }
                }
                if(i==7){
                    var pool=Paint("Boat basin","079895");pool.SetFloat("_Sea",1);pool.SetTexture("_Mineral",stone.GetTexture("_Mineral"));
                    Box(t,"Pool",0,.05f,4,4.8f,.1f,4.8f,pool);
                    foreach(int edge in new[]{-1,1}){
                        Box(t,"Coping",edge*2.4f,.09f,4,.17f,.21f,4.96f,stone);
                        Box(t,"Inlay",edge*2.4f,.199f,4,.055f,.01f,4.96f,rim);
                        Box(t,"Quay",0,.08f,4+edge*2.4f,4.74f,.16f,.16f,marble);
                    }
                    b.gate=Group(t,"Skiff",new Vector3(0,.22f,3.3f));
                    Egg(b.gate,Vector3.zero,new Vector3(.99f,.43f,1.98f),wood);
                    Egg(b.gate,new Vector3(0,.077f,0),new Vector3(.85f,.29f,1.72f),navy);
                    for(int seat=-1;seat<=1;seat++)Box(b.gate,"Seat",0,.23f,seat*.44f,.75f,.054f,.15f,honey);
                    b.oars=new Transform[2];
                    for(int j=0;j<2;j++){
                        int side=j*2-1;
                        var o=b.oars[j]=Group(b.gate,"Oar",new Vector3(side*.39f,.22f,0));
                        Box(o,"Shaft",side*.38f,0,0,1.42f,.042f,.045f,honey);
                        Box(o,"Blade",side*1.12f,0,0,.42f,.056f,.19f,accent);
                    }
                }
            }
            void Lane(YardBridge b){
                var t=b.transform;
                Box(t,"Pier",0,-.28f,7.8f,2.2f,.55f,15,navy);
                Box(t,"Bed",0,.015f,7.8f,1.55f,.05f,15,wood).gameObject.AddComponent<BoxCollider>();
                for(int j=-4;j<=4;j++)
                    Box(t,"Maple board",j*.17f,.041f,7.8f,.168f,.002f,15,j%2==0?wood:honey);
                foreach(int side in new[]{-1,1}){
                    Box(t,"Gutter",side*.92f,.004f,7.8f,.28f,.022f,15,navy);
                    Box(t,"Trim",side*1.07f,.05f,7.8f,.053f,.09f,15,b.accent);
                }
                for(int j=-2;j<=2;j++)Box(t,"Sight",j*.25f,.044f,3-Mathf.Abs(j)*.16f,.055f,.003f,.055f,navy).Rotate(0,45,0);
                b.ball=Orb(t,"Ball",.99f,1.04f,1.45f,.22f,navy);
                foreach(int j in new[]{-1,0,1})Orb(b.ball,"Grip",j*.124f,.42f,j==0?-.23f:.06f,.11f,b.accent);
                b.ball.gameObject.AddComponent<SphereCollider>();
                b.body=b.ball.gameObject.AddComponent<Rigidbody>();
                b.body.mass=5;b.body.isKinematic=true;
                b.body.maxAngularVelocity=110;
                b.body.collisionDetectionMode=CollisionDetectionMode.ContinuousSpeculative;
                b.pins=new Transform[10];
                int k=0;
                for(int row=0;row<4;row++)for(int col=0;col<=row;col++){
                    var p=b.pins[k++]=Pin(t,(col-row*.5f)*.31f,12.65f+row*.28f);
                    p.localScale=Vector3.one*.43f;
                    p.localPosition+=Vector3.down*.205f;
                    var c=p.gameObject.AddComponent<CapsuleCollider>();
                    c.center=Vector3.up*.055f;c.height=.91f;c.radius=.16f;
                    var foot=p.gameObject.AddComponent<BoxCollider>();
                    foot.center=Vector3.down*.35f;foot.size=new Vector3(.23f,.10f,.23f);
                    var body=p.gameObject.AddComponent<Rigidbody>();
                    body.mass=1.45f;body.isKinematic=true;
                    body.centerOfMass=Vector3.down*.11f;
                }
                Box(t,"Backstop",0,.45f,14.8f,2.1f,1,.27f,navy).gameObject.AddComponent<BoxCollider>();
                for(int mark=-2;mark<=2;mark++)
                    Box(t,"Brass diamonds",mark*.31f,.71f,14.65f,.126f,.126f,.034f,rim).Rotate(0,0,45);
            }
        }
    }
}
