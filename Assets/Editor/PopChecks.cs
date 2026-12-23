using UnityEngine;
using System;
using System.Linq;
using UnityEditor;

public static class PopChecks
{
    static void Check(bool valid){ if(!valid) throw new Exception("Monster Pop board validation failed"); }
    [MenuItem("Monster Pop/Check rules")]
    public static void Run()
    {
        foreach(int n in new[]{5,6,7,8}){
            int i=n+1;
            foreach(float distance in new[]{.23f,.9f,1.8f,4f}){
                Check(PopSwipe.Target(i,n,new Vector2(.1f,distance))==i+n);
                Check(PopSwipe.Target(i,n,new Vector2(-.1f,-distance))==i-n);
                Check(PopSwipe.Target(i,n,new Vector2(distance,.11f))==i+1);
                Check(PopSwipe.Target(i,n,new Vector2(-distance,.12f))==i-1);
            }
            Check(PopSwipe.Target(i,n,new Vector2(.16f,.05f))==i);
            Check(PopSwipe.Target(i,n,new Vector2(1,1))==i);
            Check(PopSwipe.Target(i,n,new Vector2(1,.71f))==i+1);
            Check(PopSwipe.Target(n-1,n,Vector2.right)==-1);
            Check(PopSwipe.Target(n,n,Vector2.left)==-1);
            Check(PopSwipe.Target(0,n,Vector2.down)==-1);
            Check(PopSwipe.Target(n*n-1,n,Vector2.up)==-1);
        }
        foreach(string key in new[]{"button","pick","swish","land","bounce","ice","pop1","pop2","pop3","pop4","pop5","win","retry"}){
            var clip=Resources.Load<AudioClip>("Sounds/"+key);
            Check(clip!=null&&clip.samples>1000);
        }
        foreach(var name in PopLevel.Names)foreach(var variation in new[]{"","2"}){
            var voice=Resources.Load<AudioClip>("Sounds/voice"+name+variation);
            Check(voice!=null&&voice.length>.15f&&voice.length<.5f);
        }
        Debug.Log("Swipe checks passed at all board sizes, 13 effects and 12 character reactions loaded");
        var levels=PopLevel.Parse(Resources.Load<TextAsset>("Seviyeler").text);
        Check(levels.Length==30);
        var b=new PopBoard(levels[0],1);
        foreach(var pair in new[]{(0,1),(7,17),(0,6),(4,5),(0,0),(-1,0)})
            Check(b.Play(pair.Item1,pair.Item2,out _)==null&&b.left==6&&b.score==0);
        Check(b.Legal(12,7)&&b.Legal(13,12)&&b.Legal(12,13));
        var frost=b.Play(7,12,out _);
        Check(frost.Count==1&&frost[0].voiceMask==(1<<3)&&b.left==5&&b.score==90);
        int moves=0;
        foreach(var l in levels){
            b=new PopBoard(l,(uint)(l.id*123));
            while(!b.Done){
                var p=b.Hint();
                int last=b.left;
                var waves=b.Play(p.a,p.b,out _);
                Check(waves!=null&&waves.Count>0&&last-1==b.left&&b.Scan().Length==0);
                foreach(var wave in waves)Check(wave.voiceMask>0&&wave.voiceMask<(1<<l.types));
                Check(b.tiles.All(x=>x>=0&&x<l.types));
                b=JsonUtility.FromJson<PopBoard>(JsonUtility.ToJson(b));b.level=l;
                moves++;
            }
        }
        Debug.Log("Monster Pop tests passed for 30 levels and "+moves+" moves");
    }
}
