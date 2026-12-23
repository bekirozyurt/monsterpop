using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static PopArt;

public sealed partial class MonsterPop
{
    void Update()
    {
        if(!root)return;
        if(Screen.safeArea!=safe){Layout();return;}
        if(busy){CancelPointer();return;}
        if(Input.GetKeyDown(KeyCode.Escape)){
            CancelPointer();
            if(!modal)Open("pause");
            else if(menu=="info"||menu=="levels"||menu=="confirm")Open(board.Done?"result":"pause");
            else if(!board.Done)Close();
            return;
        }
        if(!modal){
            idle+=Time.deltaTime;
            if(idle>7&&pressed<0&&selected<0&&hintA<0)Hint();
            if(hintA>=0){
                float t=(.5f+.5f*Mathf.Sin(Time.time*5))*.105f;
                var delta=(Position(hintB)-Position(hintA))*t;
                monsters[hintA].rectTransform.anchoredPosition=Position(hintA)+delta;
                monsters[hintB].rectTransform.anchoredPosition=Position(hintB)-delta;
            }
        }
        if(Input.touchCount>0){
            for(int i=0;i<Input.touchCount&&!busy;i++){
                var t=Input.GetTouch(i);
                // A very fast second tap may arrive in the same input batch as
                // the previous release. Never keep a stale contact across moves.
                if(t.phase==TouchPhase.Began&&(finger<0||Input.touchCount==1)){
                    CancelPointer();
                    finger=t.fingerId;Down(Local(t.position));
                }
                else if(t.fingerId==finger){
                    if(t.phase==TouchPhase.Ended){finger=-1;Up(Local(t.position));return;}
                    else if(t.phase==TouchPhase.Canceled){CancelPointer();return;}
                    else if(t.phase==TouchPhase.Moved&&Drag(Local(t.position)))return;
                }
            }
        }
        else if(finger>=0)CancelPointer();
        else if(!Application.isMobilePlatform){
            if(Input.GetMouseButtonDown(0))Down(Local(Input.mousePosition));
            if(Input.GetMouseButton(0))Drag(Local(Input.mousePosition));
            if(Input.GetMouseButtonUp(0))Up(Local(Input.mousePosition));
        }
    }
    void CancelPointer()
    {
        if(finger<0)return;
        finger=pressed=-1;pressedAction=null;
        if(!busy){Display(board.tiles);Highlight();}
    }
    Vector2 Local(Vector2 p)=>new Vector2((p.x-safe.center.x)/scale+360,(safe.yMax-p.y)/scale);
    int Index(Vector2 p){
        int x=Mathf.FloorToInt((p.x-35)/step),y=Mathf.FloorToInt((p.y-top)/step);
        return x<0||y<0||x>=L.n||y>=L.n?-1:y*L.n+x;
    }
    void Down(Vector2 p)
    {
        idle=0;pressed=-1;pressedAction=null;
        foreach(var t in modal?menuButtons:playButtons){
            if(t.rect.Contains(p)){pressedAction=t.run;pressedBounds=t.rect;return;}
        }
        if(modal||board.Done)return;
        touchStart=p;pressed=Index(p);
        if(pressed<0){Highlight();Display(board.tiles);return;}
        if(hintA>=0){Highlight();Display(board.tiles);}
        backs[pressed].color=Col("FFDC45");
        monsters[pressed].rectTransform.localScale=Vector3.one*1.08f;
    }
    bool Drag(Vector2 p)
    {
        if(pressed<0||modal||busy||pressedAction!=null)return false;
        int a=pressed;
        Vector2 delta=(p-touchStart)/step;
        int b=PopSwipe.Target(a,L.n,delta);
        if(b==a){
            Vector2 offset=Vector2.ClampMagnitude(new Vector2(delta.x,-delta.y),.2f);
            monsters[a].rectTransform.anchoredPosition=Position(a)+offset*step;
            return false;
        }
        // Consume this contact immediately, including its eventual release.
        pressed=finger=-1;
        Display(board.tiles);
        TrySwap(a,b);
        return true;
    }
    void TrySwap(int a,int b)
    {
        Highlight();
        if(!board.Near(a,b)){tip.text="Yalnızca bir kutu kaydır";return;}
        StartCoroutine(Turn(a,b));
    }
    void Up(Vector2 p)
    {
        if(pressedAction!=null){
            var run=pressedAction;pressedAction=null;
            if(pressedBounds.Contains(p)){PlaySound("button");run();}
            return;
        }
        if(pressed<0||modal||board.Done)return;
        // Short flicks may have only a begin and end event in the input batch.
        if(Drag(p))return;
        int tapped=pressed;pressed=-1;
        Display(board.tiles);
        var delta=(p-touchStart)/step;
        if(Mathf.Max(Mathf.Abs(delta.x),Mathf.Abs(delta.y))>=PopSwipe.Threshold){
            Highlight();tip.text="Yatay veya dikey kaydır";return;
        }
        if(selected<0){
            Highlight(tapped);
            int type=board.tiles[tapped];
            tip.text=PopLevel.Names[type]+"  ·  <color=#087A40>+"+PopLevel.Points[type]+" puan</color>";
            PlaySound("pick");return;
        }
        if(selected==tapped){Highlight();tip.text="Seçim kaldırıldı";return;}
        TrySwap(selected,tapped);
    }
    IEnumerator Tween(float duration,Action<float> tick)
    {
        float elapsed=0;
        do{
            tick(Mathf.Clamp01(elapsed/duration));
            yield return null;
            elapsed+=Mathf.Min(.08f,Time.deltaTime);
        }while(elapsed<duration);
        tick(1);
    }
    IEnumerator Turn(int a,int b)
    {
        busy=true;
        int before=board.score;
        int iceCount=board.IceLeft;
        var waves=board.Play(a,b,out bool shuffled);
        if(waves!=null)Save();
        var one=monsters[a].rectTransform;var two=monsters[b].rectTransform;
        one.SetAsLastSibling();
        var start=Position(a);var end=Position(b);
        PlaySound(waves==null?"bounce":"swish");
        yield return Tween(waves==null?.28f:.16f,t=>{
            float u=waves==null?Mathf.Sin(Mathf.PI*t):Mathf.SmoothStep(0,1,t);
            one.anchoredPosition=Vector2.Lerp(start,end,u);
            two.anchoredPosition=Vector2.Lerp(end,start,u);
        });
        if(waves==null){
            tip.text="Eşleşme yok, hamle korundu";
            Display(board.tiles);busy=false;yield break;
        }
        foreach(var wave in waves){
            Display(wave.before);
            Stats(wave.score,wave.got,wave.ice);
            tip.text=GreenPoints(wave.gain)+(wave.chain>1?"    Zincir ×"+Math.Min(3,wave.chain):"");
            PlaySound("pop"+Math.Min(5,wave.chain),voices ? .29f : .72f);
            if(sound&&voices)StartCoroutine(Chatter(wave.voiceMask));
            int iceLeft=Array.FindAll(wave.ice,v=>v).Length;
            if(iceLeft<iceCount)PlaySound("ice",.42f);
            iceCount=iceLeft;
            StartCoroutine(FloatPoints(wave));
            var sparks=new List<(RectTransform rt,Vector2 origin,Vector2 speed)>();
            foreach(int i in wave.hit){
                var center=Position(i);
                for(int k=0;k<(wave.hit.Length>10?3:6);k++){
                    float angle=2*Mathf.PI*k/6+i;
                    var speed=new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*step*(.34f+.08f*(k%3));
                    var spark=art.Picture(pieces,k%2==0?"Star":"Glimmer",center.x,-center.y,step*.18f,step*.18f);
                    sparks.Add((spark.rectTransform,center,speed));
                }
            }
            yield return Tween(.26f,t=>{
                float size=t<.28f?1+t*.58f:1.16f*(1-(t-.28f)/.72f);
                foreach(int i in wave.hit)monsters[i].rectTransform.localScale=Vector3.one*size;
                foreach(var s in sparks){
                    s.rt.anchoredPosition=s.origin+s.speed*t+Vector2.down*(t*t*step*.15f);
                    s.rt.localScale=Vector3.one*Mathf.Sin(t*Mathf.PI);
                    s.rt.localRotation=Quaternion.Euler(0,0,t*150);
                }
            });
            foreach(var s in sparks)Destroy(s.rt.gameObject);
            Display(wave.after);
            yield return Tween(.25f,t=>{
                for(int i=0;i<wave.falls.Length;i++)if(wave.falls[i]>0){
                    float amount=t<.84f?1-Mathf.Pow(t/.84f,2):-.038f*Mathf.Sin((t-.84f)*Mathf.PI/.16f);
                    monsters[i].rectTransform.anchoredPosition=Position(i)+Vector2.up*wave.falls[i]*step*amount;
                }
            });
            if(wave.chain==waves.Count)PlaySound("land");
        }
        Display(board.tiles);
        tip.text=shuffled?"Yeni hamle için karıştırıldı":GreenPoints(board.score-before)+(waves.Count>1?"    "+waves.Count+" patlama":"");
        idle=0;busy=false;
        if(board.Done){PlaySound(board.Won?"win":"retry");Open("result");}
    }
    void OnApplicationPause(bool paused){
        if(paused&&board!=null){
            finger=pressed=-1;pressedAction=null;
            if(!busy&&root){Display(board.tiles);Highlight();}
            Save();
        }
    }
}
