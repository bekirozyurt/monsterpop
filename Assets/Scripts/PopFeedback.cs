using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static PopArt;

public sealed partial class MonsterPop
{
    readonly Dictionary<string,AudioClip> sounds=new Dictionary<string,AudioClip>();
    void LoadSounds()
    {
        foreach(var clip in Resources.LoadAll<AudioClip>("Sounds"))sounds[clip.name]=clip;
    }
    void PlaySound(string key,float volume=.82f)
    {
        if(sound&&sounds.TryGetValue(key,out var clip))speaker.PlayOneShot(clip,volume);
    }
    bool voices;
    const string VoicesKey="pop.voices";
    readonly bool[] alternate=new bool[PopLevel.Names.Length];
    void Voice(int type,float volume)
    {
        if(!voices||!sound)return;
        string key="voice"+PopLevel.Names[type]+(alternate[type]?"2":"");
        PlaySound(key,volume);
        alternate[type]=!alternate[type];
    }
    IEnumerator Chatter(int mask)
    {
        // One reaction per matching species. Stagger two different voices
        // and cap simultaneous reactions so the next cascade stays distinct.
        int count=0;
        for(int i=0;i<PopLevel.Names.Length;i++){
            if((mask&(1<<i))==0)continue;
            if(count==1)yield return new WaitForSeconds(.165f);
            Voice(i,count==0 ? .68f : .39f);
            if(++count==2)break;
        }
    }
    static string GreenPoints(int value)=>"<color=#087A40>+"+value+GameText.Points+"</color>";

    IEnumerator FloatPoints(PopBoard.Wave wave)
    {
        // Show a single total per simultaneous wave, including intersections.
        Vector2 origin=Vector2.zero;
        foreach(int i in wave.hit)origin+=Position(i);
        origin/=wave.hit.Length;
        float x=Mathf.Clamp(origin.x+35,135,Width-135);
        float y=top-origin.y;
        var pop=art.Label(gameView,"+"+wave.gain,x,y,250,100,wave.chain==1?62:73,"92FF65");
        var outline=pop.gameObject.AddComponent<Outline>();
        outline.effectColor=Col("073B31");outline.effectDistance=new Vector2(4,-4);
        var group=pop.gameObject.AddComponent<CanvasGroup>();
        var rt=pop.rectTransform;
        yield return Tween(.78f,t=>{
            float bounce=t<.2f?Mathf.Lerp(.48f,1.2f,t*5):Mathf.Lerp(1.2f,1,(t-.2f)*6);
            rt.localScale=Vector3.one*bounce;
            rt.anchoredPosition=new Vector2(x,-y+92*t*(2-t));
            group.alpha=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.62f,1,t));
        });
        Destroy(pop.gameObject);
    }
}
