using UnityEngine;

namespace Kitawolf.Yard.Editor
{
    public static partial class YardBuilder
    {
        sealed partial class Studio
        {
            public Transform Glove(int side)
            {
                var palm=Group(yard.rig,side>0?"Right glove":"Left glove",Vector3.zero);
                Egg(palm,Vector3.zero,new Vector3(.105f,.087f,.14f),marble);
                Egg(palm,new Vector3(-side*.052f,.015f,.023f),new Vector3(.041f,.05f,.084f),marble).Rotate(0,-side*23,0);
                for(int j=0;j<4;j++)
                    Egg(palm,new Vector3((j-1.5f)*.022f,-.005f,.05f),new Vector3(.027f,.063f,.073f-.005f*j),marble);
                Disc(palm,0,-.043f,-.042f,.075f,.044f,navy).Rotate(36,0,0);
                Disc(palm,0,-.052f,-.05f,.078f,.014f,side>0?yard.trim:yard.warm).Rotate(36,0,0);
                return palm;
            }

            void Racket(Transform handle,Material color)
            {
                handle=Group(handle,"Strings",Vector3.zero,64);
                Box(handle,"Spine",0,.082f,0,.027f,.15f,.025f,navy);
                for(int i=0;i<20;i++){
                    float angle=i*Mathf.PI/10;
                    Box(handle,"Hoop",0,.26f+.144f*Mathf.Cos(angle),.144f*Mathf.Sin(angle),
                        .023f,.018f,.049f,i%5==0?rim:color).Rotate(i*18,0,0);
                }
                for(int j=-4;j<=4;j++){
                    float offset=j*.029f;
                    float span=2*Mathf.Sqrt(.14f*.14f-offset*offset);
                    Box(handle,"String",0,.26f+offset,0,.005f,.005f,span,marble);
                    Box(handle,"String",0,.26f,offset,.005f,span,.005f,marble);
                }
            }

            void Equipment(YardBridge b,int i)
            {
                Transform t=b.transform;
                var ink=b.accent;
                var panel=Group(t,"Live PlayMaker readings",new Vector3(1.24f,1.46f,2.78f),24);
                Box(panel,"Case",0,0,0,1.44f,.85f,.07f,rim);
                Box(panel,"Glass",0,0,-.034f,1.40f,.81f,.032f,navy);
                Box(panel,"Edge",0,.4f,-.048f,1.41f,.027f,.02f,ink);
                Box(panel,"Stand",0,-.92f,0,.095f,1.07f,.09f,teal);
                Disc(panel,0,-1.39f,0,.5f,.09f,rim);
                Words(panel,"LIVE   /   PLAYMAKER",0,.266f,-.061f,.09f).color=ink.color;
                b.meter=Words(panel,"Ready",0,-.062f,-.062f,.096f);
                if(i==0 || i==1 || i==4 || i==6){
                    b.bat=Group(t,i==1?"Chime mallet":"Brush",new Vector3(.32f,1,.44f));
                    Disc(b.bat,0,.07f,0,.032f,.32f,wood);
                    Disc(b.bat,0,.19f,0,.044f,.047f,rim);
                    Orb(b.bat,"Tip",0,.24f,0,i==1?.12f:.055f,ink);
                }
                if(i==2){
                    var feeder=Group(t,"Bounce feeder",new Vector3(.44f,.05f,2.76f));
                    Box(feeder,"Trolley",0,.32f,0,.5f,.54f,.41f,teal);
                    Box(feeder,"Lid",0,.61f,0,.54f,.07f,.44f,ink);
                    Disc(feeder,0,.44f,-.24f,.22f,.16f,rim).Rotate(90,0,0);
                    Disc(feeder,0,.44f,-.326f,.17f,.02f,navy).Rotate(90,0,0);
                    for(int j=-1;j<=1;j++)Orb(feeder,"Spare",j*.14f,.7f,0,.12f,yard.warm);
                    foreach(int side in new[]{-1,1})Disc(feeder,side*.255f,.09f,0,.19f,.056f,navy).Rotate(0,0,90);
                }
                if(i==3){
                    Disc(t,.99f,.45f,1.45f,.12f,.86f,rim);
                    Disc(t,.99f,.89f,1.45f,.36f,.06f,teal);
                    Disc(t,.99f,.924f,1.45f,.32f,.012f,ink);
                }
                if(i==4){
                    b.pattern=Group(t,"Draw this",Vector3.zero).gameObject.AddComponent<LineRenderer>();
                    b.pattern.sharedMaterial=ink;
                    b.pattern.useWorldSpace=false;
                    b.pattern.widthMultiplier=.024f;
                    b.pattern.numCornerVertices=3;
                }
                if(i==5 || i==7){
                    b.instruments=new Transform[2];
                    for(int j=0;j<2;j++){
                        int side=j*2-1;
                        var grip=b.instruments[j]=Group(t,i==5?"Tambourine":"Oar handle",new Vector3(side*.33f,1,.48f));
                        if(i==5){
                            Disc(grip,-side*.09f,0,0,.235f,.039f,wood).Rotate(0,0,90);
                            Disc(grip,-side*.113f,0,0,.20f,.014f,marble).Rotate(0,0,90);
                            for(int a=0;a<8;a++)Orb(grip,"Bell",-side*.09f,.115f*Mathf.Sin(a*.7854f),.115f*Mathf.Cos(a*.7854f),.041f,rim);
                        }else{
                            Box(grip,"Leather",0,0,0,.21f,.041f,.041f,wood);
                            Box(grip,"Shaft",side*.66f,-.31f,0,1.38f,.044f,.045f,honey).Rotate(0,0,-side*25);
                            Box(grip,"Blade",side*1.37f,-.64f,0,.47f,.066f,.17f,ink).Rotate(0,0,-side*25);
                        }
                    }
                    if(i==7){
                        Box(t,"Seat",0,.41f,0,1.08f,.075f,.36f,honey);
                        foreach(int side in new[]{-1,1}){
                            Box(t,"Hull",side*.62f,.29f,0,.105f,.47f,2.42f,wood);
                            Box(t,"Gunwale",side*.62f,.54f,0,.13f,.05f,2.46f,ink);
                            Box(t,"Bow",side*.31f,.3f,1.48f,.09f,.47f,.88f,honey).Rotate(0,-side*46,0);
                        }
                    }
                }
            }
        }
    }
}
