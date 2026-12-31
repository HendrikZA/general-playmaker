using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

namespace Kitawolf.Yard.Editor
{
    public static partial class YardBuilder
    {
        sealed partial class Studio
        {
            // A private seed keeps each rebuild repeatable without touching Unity's random state.
            readonly System.Random seed=new System.Random(4027);
            float Range(float min,float max)=>Mathf.Lerp(min,max,(float)seed.NextDouble());
            readonly Material bark=Paint("Chestnut","774635"), terra=Paint("Kiln","C46548"),
                grove=Paint("Laurel","FFFFFF"),
                floor=Paint("Sandstone","F6D6AB"), inset=Paint("Ivory mosaic","F8EAD3");
            readonly List<Vector3> points=new List<Vector3>();
            readonly List<Color32> colours=new List<Color32>();
            readonly List<int> faces=new List<int>();
            readonly List<Vector2> drift=new List<Vector2>();
            // Duplicate the reverse face so normals never cancel on thin leaves.
            void Frond(Vector3 p,Vector3 end,Vector3 side,Color c,float wave){
                var centre=Vector3.Lerp(p,end,.5f)+Vector3.up*side.magnitude*.56f;
                for(int pass=0;pass<2;pass++){
                    int b=points.Count;
                    Point(p,c*.68f,wave);Point(centre-side,c,wave);Point(centre+side,c,wave);Point(end,c*1.23f,wave);
                    faces.Add(b);faces.Add(b+1);faces.Add(b+2);
                    faces.Add(b+1);faces.Add(b+3);faces.Add(b+2);
                    side=-side;
                }
            }
            Color Tint(string hex){
                var c=Ink(hex);
                return QualitySettings.activeColorSpace==ColorSpace.Linear?c.linear:c;
            }
            void Point(Vector3 p,Color c,float wind){
                points.Add(p);colours.Add(c);drift.Add(new Vector2(wind,0));
            }
            // Lobed crowns with individually tilted rings. Separate planting beds support camera culling.
            void Crown(Vector3 p,Vector3 scale,Color tint,float wind,bool spire=false){
                const int sides=6;
                int start=points.Count;
                var rotation=Quaternion.Euler(Range(-14,14),Range(0,360),Range(-10,10));
                for(int ring=0;ring<=4;ring++){
                    float y=ring*.5f-1;
                    float radius=ring==0 || ring==4 ? 0 : (spire ? 1.32f-ring*.27f : ring==2?1:.74f);
                    for(int i=0;i<sides;i++){
                        var v=Radial(i*60+ring*16,radius*Range(.73f,1.2f))+Vector3.up*y;
                        var pos=p+rotation*Vector3.Scale(v,scale);
                        Point(pos,tint*(.8f+.22f*y)*Range(.82f,1.18f),wind);
                        if(ring==0)continue;
                        int a=start+(ring-1)*sides+i,b=start+(ring-1)*sides+(i+1)%sides;
                        faces.Add(a);faces.Add(b);faces.Add(a+sides);
                        faces.Add(b);faces.Add(b+sides);faces.Add(a+sides);
                    }
                }
            }
            void Stem(Transform t,Vector3 from,Vector3 to,float width){
                var branch=Shape(t,"Bough",(from+to)*.5f,new Vector3(width,(to-from).magnitude*.5f,width),bark,PrimitiveType.Cylinder);
                branch.up=t.TransformDirection((to-from).normalized);
            }
            void Plant(Transform t,int bay){
                int style=bay%3;
                int count=style==0?2:style==1?1:3;
                for(int j=0;j<count;j++){
                    float x=(j-(count-1)*.5f)*(count==2?1.72f:1.1f)+Range(-.18f,.18f);
                    float z=Range(-1.83f,-1.37f);
                    float h=Range(2.9f,4.3f);
                    var origin=new Vector3(x,.1f,z);
                    var fork=origin+new Vector3(Range(-.26f,.26f),h*.49f,Range(-.16f,.16f));
                    Stem(t,origin,fork,.19f);
                    if(style==2 || style==0 && j==0){
                        // Cypress
                        var top=t.TransformPoint(origin+Vector3.up*(h*.59f));
                        Crown(top,new Vector3(.63f,h*.57f,.62f),Tint("296654"),.83f,true);
                        for(int k=0;k<13;k++){
                            float q=k/13f;
                            var p=top+Radial(k*137,.4f*(1-q))+Vector3.up*(q-.43f)*h*.87f;
                            Crown(p,new Vector3(.39f,.76f,.42f)*(1-.4f*q),Tint(k%3==0?"548742":"227456"),.91f,true);
                        }
                    }else{
                        // Gnarled olive or a wide umbrella pine
                        for(int k=0;k<6;k++){
                            var end=fork+Radial(k*137+bay,Range(.48f,1.26f))+Vector3.up*Range(.44f,1.34f);
                            Stem(t,fork,end,.095f);
                            for(int n=0;n<6;n++){
                                var p=t.TransformPoint(end+Radial(n*60,.32f)+Vector3.up*Range(-.11f,.2f));
                                Crown(p,new Vector3(.66f,style==1?.38f:.56f,.63f)*Range(.71f,1.08f),
                                    Tint(n%3==0?"A1BF59":style==1?"44864B":"6B9A51"),1);
                                for(int shoot=0;shoot<4;shoot++){
                                    var tip=p+Radial(90*shoot,.39f)+Vector3.up*Range(-.1f,.17f);
                                    Crown(tip,new Vector3(.29f,.22f,.28f),Tint(shoot%2==0?"A7BF52":"6B9A43"),1);
                                }
                            }
                        }
                    }
                }
                // Flowering ground cover, interspersed with terracotta pots and sage rosettes.
                var petals=Tint(new[]{"FF5083","FFA42C","C885FF","FF6D47","FFF6B1","CC77EE","FF4465","FFA336"}[bay]);
                for(int j=0;j<21;j++){
                    float x=Range(-1.55f,1.55f),z=Range(-2.72f,-2.32f),h=Range(.74f,.99f);
                    var p=t.TransformPoint(new Vector3(x,h,z));
                    Crown(p,new Vector3(.29f,Range(.18f,.35f),.3f),Tint(j%2==0?"328565":"819E36"),.4f);
                    for(int n=0;n<9;n++){
                        var spread=Radial(n*137,.35f);
                        Frond(p-Vector3.up*.14f,p+spread+Vector3.up*Range(.06f,.28f),
                            Vector3.Cross(Vector3.up,spread)*.23f,Tint(n%2==0?"71AC48":"2B7855"),.45f);
                    }
                    if(j%3==0)continue;
                    for(int k=0;k<5;k++){
                        var pos=p+Radial(k*137,Range(.08f,.26f))+Vector3.up*Range(.21f,.36f);
                        var c=k==1?Tint("FFF3B8"):petals;
                        var radius=Range(.055f,.093f);
                        Frond(p,pos,Vector3.right*.014f,Tint("67A43D"),.47f);
                        var tilt=Quaternion.Euler(Range(-38,38),Range(0,360),Range(-28,28));
                        for(int bud=0;bud<5;bud++){
                            var petal=Radial(72*bud,radius);
                            Frond(pos,pos+tilt*(petal+Vector3.up*.037f),tilt*Vector3.Cross(petal,Vector3.up)*.48f,c,.47f);
                        }
                        Frond(pos-Vector3.up*.004f,pos+Vector3.up*.042f,Vector3.right*.02f,Tint("FFBB23"),.47f);
                    }
                }
                int side=bay%2==0?1:-1;
                for(int j=0;j<2;j++){
                    float x=side*(1.87f+j*.42f),z=-2.96f+j*.44f;
                    float h=j==0?Range(.48f,.77f):.35f;
                    Disc(t,x,h*.45f,z,.49f,h*.91f,terra);
                    Disc(t,x,h*.92f,z,.56f,.082f,j==0?rim:terra);
                    Shadow(t,x,z,1.02f,1);
                    for(int k=0;k<13;k++){
                        var basePoint=t.TransformPoint(new Vector3(x,h*.86f,z));
                        var dir=Radial(k*137,Range(.13f,.43f));
                        Frond(basePoint,basePoint+dir+Vector3.up*Range(.22f,.59f),
                            Vector3.Cross(Vector3.up,dir.normalized)*.092f,Tint(k%2==0?"6ED7A3":"40A786"),.46f);
                    }
                }
            }
            // Project the static architecture and crowns onto the flat court once at build time.
            // The sun vector matches YardFinish and Outlook. Only the floor samples this mask.
            void Bake(Transform root,Material sky){
                const int size=512;
                var pixels=new float[size*size];
                foreach(var part in root.GetComponentsInChildren<MeshFilter>()){
                    var mesh=part.sharedMesh;
                    var p=mesh.vertices;
                    for(int i=0;i<p.Length;i++){
                        var v=part.transform.TransformPoint(p[i]);
                        p[i]=new Vector3((v.x-v.y*.47f+16)*16,(v.z-v.y*1.16f+16)*16,v.y);
                    }
                    var tri=mesh.triangles;
                    for(int k=0;k<tri.Length;k+=3){
                        Vector3 a=p[tri[k]],b=p[tri[k+1]],c=p[tri[k+2]];
                        var lo=Vector3.Min(a,Vector3.Min(b,c));
                        var hi=Vector3.Max(a,Vector3.Max(b,c));
                        if(hi.z<.16f || lo.x>=size || lo.y>=size || hi.x<0 || hi.y<0)continue;
                        b-=a;c-=a;
                        float area=b.x*c.y-b.y*c.x;
                        if(Mathf.Abs(area)<.00001f)continue;
                        for(int y=Mathf.Max(0,(int)lo.y);y<=hi.y && y<size;y++)
                        for(int x=Mathf.Max(0,(int)lo.x);x<=hi.x && x<size;x++){
                            float u=((x-a.x)*c.y-(y-a.y)*c.x)/area;
                            float v=((y-a.y)*b.x-(x-a.x)*b.y)/area;
                            if(u>=0 && v>=0 && u+v<=1)pixels[x+y*size]=1;
                        }
                    }
                }
                var temp=new float[pixels.Length];
                for(int pass=0;pass<4;pass++){
                    int step=pass%2==0?1:size;
                    for(int j=2*size;j<pixels.Length-2*size;j++)
                        temp[j]=(pixels[j-step*2]+4*pixels[j-step]+6*pixels[j]+4*pixels[j+step]+pixels[j+step*2])/16;
                    var swap=pixels;pixels=temp;temp=swap;
                }
                var tex=new Texture2D(size,size,TextureFormat.R8,true,true){wrapMode=TextureWrapMode.Clamp};
                var bytes=new byte[pixels.Length];
                for(int i=0;i<pixels.Length;i++)bytes[i]=(byte)(pixels[i]*255);
                tex.SetPixelData(bytes,0);tex.Apply(true,true);
                AssetDatabase.CreateAsset(tex,Folder+"/Sun shadows.asset");
                var grain=new Texture2D(256,256,TextureFormat.RGBA32,true,true);
                var values=new Color[256*256];
                for(int y=0;y<256;y++)for(int x=0;x<256;x++){
                    float u=x/256f,v=y/256f;
                    float Noise(float n)=>Mathf.Lerp(
                        Mathf.Lerp(Mathf.PerlinNoise(u*n,v*n),Mathf.PerlinNoise((u-1)*n,v*n),u),
                        Mathf.Lerp(Mathf.PerlinNoise(u*n,(v-1)*n),Mathf.PerlinNoise((u-1)*n,(v-1)*n),u),v);
                    values[x+y*256]=new Color(Noise(6),Noise(27),Range(0,1),1);
                }
                grain.SetPixels(values);grain.Apply(true,true);
                sky.SetTexture("_Cloud",grain);EditorUtility.SetDirty(sky);
                AssetDatabase.CreateAsset(grain,Folder+"/Mineral.asset");
                foreach(var mat in new[]{stone,marble,floor,inset,tile,wood,honey,terra,bark,grove,near,far}){
                    mat.SetTexture("_Mineral",grain);
                    mat.SetFloat("_Texture",1);
                }
                foreach(var mat in new[]{floor,inset,tile,wood,honey,marble,navy,rim,teal}){
                    mat.SetTexture("_Shadow",tex);
                    mat.SetFloat("_Receive",1);
                }
                foreach(var mat in new[]{floor,inset,tile})mat.SetFloat("_Tile",1);
                bark.SetFloat("_Grain",.72f);
                foreach(var mat in new[]{stone,marble,floor,inset,tile,wood,honey,terra,bark,grove,near,far,navy,rim,teal})
                    EditorUtility.SetDirty(mat);
            }
            void Leaves(Transform architecture,int bed){
                grove.SetFloat("_Leaves",1);
                var mesh=new Mesh{name="Garden "+bed};
                mesh.SetVertices(points);mesh.SetColors(colours);mesh.SetUVs(0,drift);mesh.SetTriangles(faces,0);
                mesh.RecalculateNormals();
                AssetDatabase.CreateAsset(mesh,Folder+"/Garden "+bed+".asset");
                points.Clear();colours.Clear();drift.Clear();faces.Clear();
                var obj=Group(architecture,"Olives, cypress and blossom "+bed,Vector3.zero).gameObject;
                obj.AddComponent<MeshFilter>().sharedMesh=mesh;
                obj.AddComponent<MeshRenderer>().sharedMaterial=grove;
            }
            void Pollen(){
                // Tiny suspended motes only along the garden perimeter.
                var pollen=Paint("Pollen","FFE7A0");
                pollen.SetFloat("_Motes",1);pollen.SetFloat("_Glow",.94f);
                var motes=Group(null,"Pollen",Vector3.zero);
                for(int i=0;i<96;i++){
                    var p=Radial(Range(0,360),Range(9.4f,12.8f))+Vector3.up*Range(.71f,3.33f);
                    float d=Range(.007f,.017f);
                    Shape(motes,"Mote",p,Vector3.one*d,pollen,PrimitiveType.Cube);
                }
                Batch(motes);
            }
        }
    }
}
