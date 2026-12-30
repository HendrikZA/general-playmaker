using UnityEngine;
using UnityEditor;

namespace Kitawolf.Yard.Editor
{
    public static partial class YardBuilder
    {
        // All scenery lives in the generated scene or prefabs. No global pipeline settings change.
        sealed class Studio
        {
            readonly Material shell=Paint("Graphite","192A40");
            readonly Material seam=Paint("Inlay","476481");
            readonly Material dark=Paint("Rubber","0B1A2B");
            readonly Material rim=Paint("Alloy","92AEC0");
            readonly Material wood=Paint("Birch","DCA872");
            readonly Material honey=Paint("Honey","EDBC85");
            readonly Material leaf=Paint("Leaf","1C857D");
            readonly Material lightLeaf=Paint("Leaf tip","7CD69C");
            readonly Material lamp=Lit("Soft white","FFF3CF");
            readonly TrainingYard yard;
            readonly Material shade=new Material(Shader.Find("Kitawolf/Yard Contact"));

            Transform Shadow(Transform root,float x,float y,float z,float width,float depth)
            {
                var quad=Shape(root,"Contact shadow",new Vector3(x,y,z),new Vector3(width,depth,1),shade,PrimitiveType.Quad);
                quad.localRotation=Quaternion.Euler(90,0,0);
                return quad;
            }

            static Material Lit(string name,string color)
            {
                var mat=Paint(name,color);
                mat.SetFloat("_Glow",1);
                return mat;
            }

            public Studio(TrainingYard y,Camera camera)
            {
                yard=y;
                wood.SetFloat("_Grain",1);
                honey.SetFloat("_Grain",1);
                AssetDatabase.CreateAsset(shade,Folder+"/Shadow.mat");
                y.plinth=Paint("Deck","29405C");
                y.trim=Lit("Tracker","6EFFE0");
                y.warm=Paint("Tangerine","FF713D");
                y.chalk=Paint("Porcelain","F5F5EC");
                var room=new GameObject("Summit lab").transform;
                var sky=new Material(Shader.Find("Kitawolf/Yard Outlook"));
                AssetDatabase.CreateAsset(sky,Folder+"/Outlook.mat");
                var window=Shape(room,"Alpine sunset",camera.transform.position+camera.transform.forward*42,
                    new Vector3(32,18,1),sky,PrimitiveType.Quad);
                window.rotation=camera.transform.rotation;
                Box(room,"Studio floor",0,-.89f,-2,36,.32f,16,shell);
                for(int x=-10;x<=10;x+=2)
                    Box(room,"Floor joint",x,-.72f,-2,.022f,.01f,16,dark);
                for(int z=-8;z<=6;z+=2)
                    Box(room,"Floor joint",0,-.72f,z,30,.01f,.022f,dark);
                Box(room,"Sill",0,-.39f,5.5f,32,.65f,.45f,dark);
                Box(room,"Oak trim",0,-.04f,5.5f,32,.07f,.5f,wood);
                for(int j=-3;j<=3;j++)
                {
                    Box(room,"Window frame",j*4.8f-1,.8f,5.6f,.12f,6,.27f,shell);
                    Box(room,"Frame detail",j*4.8f-1,.5f,5.45f,.035f,.9f,.04f,lamp);
                }
                Box(room,"Platform shadow",0,-.7f,1,7.6f,.05f,6.6f,dark);
                Box(room,"Plinth",0,-.49f,1,6.92f,.49f,5.98f,shell);
                Box(room,"Suspension",0,-.29f,1,7.04f,.14f,6.14f,dark);
                Box(room,"Rim",0,-.155f,1,7.32f,.18f,6.32f,rim);
                Box(room,"Rubber bed",0,-.06f,1,7.24f,.06f,6.24f,dark);
                for(int x=-3;x<=3;x++)
                    Box(room,"Practice tile",x,-.025f,1,.988f,.046f,6,y.plinth);
                foreach(int side in new[]{-1,1})
                {
                    Box(room,"Kerb",side*3.55f,0,1,.12f,.15f,6.18f,shell);
                    for(int j=0;j<11;j++)
                        Box(room,"Distance tick",side*3.19f,.009f,-1.5f+j*.5f,j%2==0 ? .28f : .13f,.014f,.035f,rim);
                    Plant(room,side*4.72f,side<0 ? -.22f : 3.5f,1.1f);
                    Plant(room,side*5.45f,side<0 ? -1.05f : 2.84f,.72f);
                    for(int j=0;j<4;j++)
                        Box(room,"Vent",side*(2.7f+j*.17f),-.47f,-2,.085f,.19f,.024f,dark);
                }
            }

            void Plant(Transform parent,float x,float z,float scale)
            {
                Shadow(parent,x,-.695f,z,2.15f*scale,1.9f*scale);
                var pot=new GameObject("Planter").transform;
                pot.SetParent(parent,false);
                pot.localPosition=new Vector3(x,-.72f,z);
                pot.localScale=Vector3.one*scale;
                Box(pot,"Porcelain",0,.44f,0,.84f,.88f,.84f,yard.chalk);
                Box(pot,"Soil",0,.9f,0,.75f,.04f,.75f,dark);
                for(int j=0;j<10;j++)
                {
                    var rotation=Quaternion.Euler(0,j*137,24+j%3*14);
                    var blade=Orb(pot,"Leaf",0,0,0,1,j%3==0?lightLeaf:leaf);
                    blade.localScale=new Vector3(.24f,1.25f-j*.043f,.15f);
                    blade.localRotation=rotation;
                    blade.localPosition=Vector3.up*.93f+rotation*Vector3.up*blade.localScale.y*.43f;
                }
            }

            static LineRenderer Ring(Transform root,Vector3 centre,float radius,Material mat,bool upright=false)
            {
                var go=new GameObject("Light ring");
                go.transform.SetParent(root,false);
                var line=go.AddComponent<LineRenderer>();
                line.sharedMaterial=mat;
                line.loop=true;
                line.useWorldSpace=false;
                line.widthMultiplier=.035f;
                line.positionCount=64;
                for(int j=0;j<64;j++)
                {
                    float a=j*Mathf.PI/32;
                    line.SetPosition(j,centre+radius*(Vector3.right*Mathf.Cos(a)+(upright?Vector3.up:Vector3.forward)*Mathf.Sin(a)));
                }
                return line;
            }

            public Material Station(Transform root,int i)
            {
                var neon=Lit(TrainingYard.Names[i]+" lights",TrainingYard.Palette[i]);
                foreach(int side in new[]{-1,1})
                {
                    Box(root,"Perimeter",side*3.44f,.02f,1,.047f,.035f,6,neon);
                    Box(root,"Footlight",side*2.21f,-.26f,-2.09f,2.45f,.05f,.03f,neon);
                    Box(root,"Sensor",side*3.39f,.34f,3.88f,.24f,.68f,.24f,shell);
                    Box(root,"Sensor light",side*3.39f,.63f,3.88f,.26f,.12f,.26f,neon);
                }
                for(int j=0;j<6;j++)
                    Box(root,"Station marker",j*.23f-.58f,.025f,-1.75f,.15f,.025f,.13f,j==i?neon:seam);
                if(i==3)
                {
                    for(int j=-4;j<=4;j++)
                        Box(root,"Maple lane",j*.29f,.006f,1,.284f,.015f,5.98f,j%2==0?wood:honey);
                    foreach(int side in new[]{-1,1})
                    {
                        Box(root,"Gutter",side*1.49f,.01f,1,.32f,.025f,6,dark);
                        Box(root,"Lane edge",side*1.7f,.03f,1,.06f,.055f,6,neon);
                    }
                    for(int j=-2;j<=2;j++)
                        Box(root,"Lane guide",j*.38f,.022f,.8f-Mathf.Abs(j)*.15f,.1f,.012f,.1f,shell).Rotate(0,45,0);
                }
                else
                {
                    Ring(root,new Vector3(0,.04f,.82f),1.78f,seam);
                    Ring(root,new Vector3(0,.04f,.82f),1.85f,neon);
                }
                if(i==2) Ring(root,new Vector3(0,1.3f,0),.39f,neon,true);
                if(i==4)
                {
                    Ring(root,new Vector3(0,.055f,0),1.25f,neon);
                    for(int j=0;j<8;j++)
                    {
                        float a=j*Mathf.PI/4;
                        Box(root,"Rune",1.25f*Mathf.Cos(a),.07f,1.25f*Mathf.Sin(a),.15f,.05f,.15f,lamp).Rotate(0,45,0);
                    }
                }
                return neon;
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

            public void Detail(YardBridge bridge,int i,Material accent)
            {
                bridge.accent=accent;
                if(bridge.ball)
                    bridge.ballShadow=Shadow(bridge.transform,0,.032f,bridge.ball.position.z,.94f,.94f);
                if(i==0) Shadow(bridge.transform,0,.022f,2,3,1.1f);
                if(i==5)
                {
                    Box(bridge.gate,"Door insert",0,0,-.51f,.94f,.86f,.12f,shell);
                    for(int j=-1;j<=1;j++)
                        Box(bridge.gate,"Lock light",j*.12f,0,-.59f,.045f,.26f,.08f,accent);
                }
                if(i==3)
                {
                    foreach(var pin in bridge.pins)
                    {
                        Shadow(bridge.transform,pin.position.x,.031f,pin.position.z,.8f,.8f);

                    }
                    for(int j=-1;j<=1;j++) Orb(bridge.ball,"Grip",j*.16f,.435f,j==0?-.21f:-.04f,.13f,dark);
                }
            }
        }
    }
}
