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
                var hand=palm.gameObject.AddComponent<YardGlove>();
                hand.side=side;
                var band=side>0?yard.trim:yard.warm;
                Egg(palm,new Vector3(side*.032f,0,-.025f),new Vector3(.049f,.094f,.108f),marble);
                Egg(palm,new Vector3(side*.021f,.021f,-.039f),new Vector3(.044f,.055f,.067f),marble);
                Egg(palm,new Vector3(side*.055f,0,-.034f),new Vector3(.012f,.064f,.069f),navy);
                Egg(palm,new Vector3(side*.061f,0,-.034f),new Vector3(.003f,.035f,.038f),band);
                for(int j=0;j<4;j++)
                {
                    float length=new[]{.079f,.088f,.081f,.066f}[j];
                    var joint=Group(palm,new[]{"Index","Middle","Ring","Little"}[j],
                        new Vector3(side*.034f,.032f-j*.021f,j==3?.003f:.012f));
                    for(int k=0;k<3;k++)
                    {
                        hand.joints[j*3+k]=joint;
                        float span=length*(k==0?.46f:k==1?.30f:.24f);
                        float width=.022f-.0011f*k-(j==3?.002f:0);
                        Egg(joint,new Vector3(0,0,span*.5f),new Vector3(width,width,span+.014f),marble);
                        if(k<2)joint=Group(joint,"Joint",Vector3.forward*span);
                    }
                }
                hand.thumb=Group(palm,"Thumb",new Vector3(side*.018f,.036f,-.049f));
                Egg(hand.thumb,Vector3.forward*.019f,new Vector3(.032f,.033f,.059f),marble);
                hand.tip=Group(hand.thumb,"Tip",Vector3.forward*.039f);
                Egg(hand.tip,Vector3.forward*.015f,new Vector3(.027f,.027f,.046f),marble);
                var cuff=Group(palm,"Cuff",new Vector3(side*.029f,0,-.066f));
                cuff.localRotation=Quaternion.Euler(-26,-side*12,0);
                Egg(cuff,new Vector3(0,0,-.045f),new Vector3(.067f,.073f,.116f),navy);
                Disc(cuff,0,0,-.02f,.074f,.033f,navy).Rotate(90,0,0);
                Disc(cuff,0,0,-.009f,.076f,.008f,band).Rotate(90,0,0);
                Disc(cuff,0,0,-.034f,.074f,.004f,rim).Rotate(90,0,0);
                Disc(cuff,0,0,-.057f,.067f,.004f,band).Rotate(90,0,0);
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
                b.dock=Group(t,"Pickup",Vector3.zero);
                b.navigation=Words(panel,"",0,-.52f,-.065f,.074f);
                Box(panel,"Wayfinding",0,-.52f,0,1.44f,.165f,.07f,navy);
                for(int j=-1;j<=1;j+=2)
                    Box(t,"Face forward",j*.065f,.038f,.31f,.034f,.004f,.18f,ink).Rotate(0,-j*48,0);
                if(i==0 || i==1 || i==4 || i==6){
                    b.bat=Group(t,i==1?"Chime mallet":"Brush",new Vector3(.17f,1.31f,.46f));
                    Disc(b.bat,0,.07f,0,.032f,.32f,wood);
                    Disc(b.bat,0,.19f,0,.044f,.047f,rim);
                    Orb(b.bat,"Tip",0,TrainingYard.InkTip.y,0,i==1?.12f:.055f,ink);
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
                    Disc(b.dock,.16f,-.169f,.48f,.095f,.11f,rim);
                    Disc(b.dock,.16f,-.127f,.48f,.21f,.035f,teal);
                    Disc(b.dock,.16f,-.109f,.48f,.19f,.008f,ink);
                }
                if(i==4){
                    var chalk=Paint("Replay dot","FFFCF1");
                    chalk.SetFloat("_Glow",1);
                    b.replayDot=Orb(t,"Saved tip",0,0,0,.048f,chalk);
                    b.replayDot.gameObject.SetActive(false);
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
                        var grip=b.instruments[j]=Group(t,i==5?"Tambourine":"Oar handle",new Vector3(side*.18f,1.31f,.46f));
                        if(i==5){
                            Disc(grip,0,0,0,.031f,.16f,navy);
                            Box(grip,"Mount",-side*.042f,0,0,.084f,.032f,.03f,wood);
                            Disc(grip,-side*.09f,0,0,.235f,.039f,wood).Rotate(0,0,90);
                            Disc(grip,-side*.113f,0,0,.20f,.014f,marble).Rotate(0,0,90);
                            for(int a=0;a<8;a++)Orb(grip,"Bell",-side*.09f,.115f*Mathf.Sin(a*.7854f),.115f*Mathf.Cos(a*.7854f),.041f,rim);
                        }else{
                            Disc(grip,0,0,0,.036f,.16f,wood);
                            // Keep the grip on the glove. The lever turns independently about its rowlock.
                            if(j==0)b.levers=new YardOar[2];
                            var lever=b.levers[j]=grip.gameObject.AddComponent<YardOar>();
                            lever.side=side;
                            lever.shaft=Box(t,"Shaft",0,0,0,.04f,.04f,1,honey);
                            lever.blade=Box(t,"Blade",0,0,0,.17f,.066f,.47f,ink);
                            lever.post=Disc(t,side*.62f,.68f,.57f,.047f,.26f,rim);
                            lever.pivot=Orb(t,"Rowlock",side*.62f,.81f,.57f,.097f,navy);
                            lever.Align();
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
