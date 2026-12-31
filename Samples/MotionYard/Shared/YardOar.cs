using UnityEngine;

namespace Kitawolf.Yard
{
    // The rowlock stays over the rail. Its height adjusts for seated and standing players.
    // A sliding shaft keeps the handle on the glove and the blade outside the hull.
    public sealed class YardOar : MonoBehaviour
    {
        public int side;
        public Transform shaft, blade, post, pivot;

        public void Align()
        {
            Vector3 hand=transform.localPosition;
            Vector3 bearing=new Vector3(side*.62f,0,.57f);
            Vector3 reach=bearing-hand;
            reach.y=0;
            float distance=reach.magnitude;
            if(!gameObject.activeSelf || reach.x*side<.06f || hand.y<.61f){
                shaft.gameObject.SetActive(false);
                blade.gameObject.SetActive(false);
                return;
            }
            shaft.gameObject.SetActive(true);
            blade.gameObject.SetActive(true);

            // A pull towards the player sweeps the blade forwards on the other side.
            Vector3 end=bearing+reach*(.88f/distance);
            end.y=.30f;
            bearing.y=Mathf.Lerp(hand.y,end.y,distance/(distance+.88f));
            if(bearing.y<.64f){
                bearing.y=.64f;
                end.y=bearing.y+(bearing.y-hand.y)*.88f/distance;
            }
            var axis=end-hand;
            var rotation=Quaternion.LookRotation(axis,Vector3.up);
            pivot.localPosition=bearing;
            post.localPosition=new Vector3(bearing.x,(.54f+bearing.y)*.5f,bearing.z);
            post.localScale=new Vector3(.047f,(bearing.y-.54f)*.5f,.047f);
            shaft.localRotation=blade.localRotation=rotation;
            shaft.localPosition=(hand+end)*.5f;
            shaft.localScale=new Vector3(.04f,.04f,axis.magnitude);
            blade.localPosition=end;
        }
    }
}
