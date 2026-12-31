using UnityEngine;

namespace Kitawolf.Yard
{
    public sealed partial class TrainingYard
    {
        float score=-1;
        static Vector3 Pattern(int shape,float t)
        {
            float a=t*Mathf.PI*2;
            if(shape==1)return new Vector3(.2f*Mathf.Sin(a),.2f-.2f*Mathf.Cos(a),0);
            Vector3 low=new Vector3(-.2f,0,0), high=new Vector3(0,.4f,0), end=new Vector3(.2f,0,0);
            if(shape==2){
                float v=3*t;
                return v<1?Vector3.Lerp(low,high,v):v<2?Vector3.Lerp(high,end,v-1):Vector3.Lerp(end,low,v-2);
            }
            float u=t*4;
            return u<1?Vector3.Lerp(low,low+high,u):u<2?Vector3.Lerp(low+high,end+high,u-1):
                u<3?Vector3.Lerp(end+high,end,u-2):Vector3.Lerp(end,low,u-3);
        }

        // Small classroom example. Compare the replayed outline in the station's XY plane.
        // This is a game rule, not a classifier provided by XRMotionPath.
        float Fit(LineRenderer line,int shape)
        {
            int count=line.positionCount;
            if(count<10)return 0;
            var points=new Vector2[count];
            var min=Vector2.positiveInfinity;
            var max=Vector2.negativeInfinity;
            float length=0;
            for(int j=0;j<count;j++){
                points[j]=rig.InverseTransformPoint(line.GetPosition(j));
                min=Vector2.Min(min,points[j]);
                max=Vector2.Max(max,points[j]);
                if(j>0)length+=Vector2.Distance(points[j],points[j-1]);
            }
            var span=max-min;
            float scale=Mathf.Max(span.x,span.y);
            if(scale<.18f || Mathf.Min(span.x,span.y)<scale*.65f ||
               Vector2.Distance(points[0],points[count-1])>.28f*scale ||
               length<2.45f*scale || length>5*scale)return 0;
            for(int j=0;j<count;j++)points[j]=(points[j]-min)/scale;
            float best=float.PositiveInfinity;
            int winner=-1;
            for(int candidate=0;candidate<3;candidate++){
                float sum=0;
                for(int i=0;i<64;i++){
                    var target=(Vector2)Pattern(candidate,i/64f)/.4f+Vector2.right*.5f;
                    float closest=float.PositiveInfinity;
                    foreach(var p in points)closest=Mathf.Min(closest,(p-target).sqrMagnitude);
                    sum+=closest;
                }
                float rms=Mathf.Sqrt(sum/64);
                if(rms<best){best=rms;winner=candidate;}
            }
            return winner==shape?Mathf.Clamp01(1-best):0;
        }
    }
}
