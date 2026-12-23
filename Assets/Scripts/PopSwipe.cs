using UnityEngine;

// Work in cell units so a swipe feels the same on 5x5 and 8x8 boards.
public static class PopSwipe
{
    public const float Threshold=.22f;
    public static int Target(int start,int n,Vector2 delta)
    {
        float x=Mathf.Abs(delta.x),y=Mathf.Abs(delta.y);
        if(Mathf.Max(x,y)<Threshold)return start;
        if(x>y*1.12f){
            if(delta.x<0)return start%n==0?-1:start-1;
            return start%n==n-1?-1:start+1;
        }
        if(y>x*1.12f){
            if(delta.y<0)return start<n?-1:start-n;
            return start>=n*(n-1)?-1:start+n;
        }
        // Give a diagonal drag time to resolve into a cardinal direction.
        return start;
    }
}
