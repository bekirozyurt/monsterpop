using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using static PopArt;

public sealed partial class MonsterPop : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Launch() { new GameObject("Monster Pop").AddComponent<MonsterPop>(); }

    const float Width=720, Board=650;
    const string SaveKey="pop.board.1", UnlockKey="pop.unlocked", SoundKey="pop.sound";
    PopArt art;
    Canvas canvas;
    RectTransform root, modal, gameView, pieces;
    PopLevel[] levels;
    PopBoard board;
    PopLevel L=>board.level;
    int unlocked;
    float scale,height,top,step;
    Rect safe;
    Image[] cells, backs;
    RawImage[] monsters;
    Text score,turns,tip,objectives;
    Image meter;
    bool busy, sound;
    int selected=-1,hintA=-1,hintB=-1,pressed=-1,finger=-1;
    Vector2 touchStart;
    float idle;
    AudioSource speaker;

    readonly List<(Rect rect,Action run)> playButtons=new List<(Rect,Action)>(), menuButtons=new List<(Rect,Action)>();
    Action pressedAction;
    Rect pressedBounds;
    string menu;
    readonly string[] worlds={"Güneşli Kıyı","Çiçek Vadisi","Yıldız Zirvesi"};
    readonly string[] artNames={"Shore","Vale","Peak"};
    static readonly Color[] tileColor={Col("374681"),Col("404F90")};
    int World => (board.id-1)/10;
    void Start()
    {
        Application.targetFrameRate=60;
        QualitySettings.vSyncCount=0;
        Screen.orientation=ScreenOrientation.Portrait;
        art=new PopArt();
        gameObject.AddComponent<AudioListener>();
        speaker=gameObject.AddComponent<AudioSource>();
        speaker.playOnAwake=false;
        LoadSounds();
        sound=PlayerPrefs.GetInt(SoundKey,1)==1;
        voices=PlayerPrefs.GetInt(VoicesKey,1)==1;
        canvas=new GameObject("Game canvas",typeof(RectTransform)).AddComponent<Canvas>();
        canvas.renderMode=RenderMode.ScreenSpaceOverlay;
        levels=PopLevel.Parse(Resources.Load<TextAsset>("Seviyeler").text);
        unlocked=Mathf.Clamp(PlayerPrefs.GetInt(UnlockKey,1),1,levels.Length);
        if(PlayerPrefs.HasKey(SaveKey)){
            try{
                board=JsonUtility.FromJson<PopBoard>(PlayerPrefs.GetString(SaveKey));
                board.level=levels[board.id-1];
                if(board.tiles.Length!=L.n*L.n||board.ice.Length!=board.tiles.Length||board.tiles.Any(v=>v<0||v>=L.types)||board.Scan().Length>0)board=null;
            } catch(Exception){board=null;}
        }
        if(board==null)board=NewBoard(unlocked);
        Layout();
    }
    PopBoard NewBoard(int id) => new PopBoard(levels[id-1],id==1?1u:unchecked((uint)DateTime.UtcNow.Ticks));
    void Save()
    {
        if(board.Won){
            unlocked=Math.Max(unlocked,Math.Min(board.id+1,levels.Length));
            PlayerPrefs.SetInt(UnlockKey,unlocked);
            string k="record."+board.id;
            PlayerPrefs.SetInt(k,Math.Max(board.score,PlayerPrefs.GetInt(k)));
        }
        PlayerPrefs.SetString(SaveKey,JsonUtility.ToJson(board));
        PlayerPrefs.Save();
    }
    void LoadLevel(int id)
    {
        board=NewBoard(id);
        Save();Layout();
    }
    void Layout()
    {
        StopAllCoroutines();
        if(root)Destroy(root.gameObject);
        menu=null;modal=null;busy=false;selected=hintA=hintB=pressed=finger=-1;pressedAction=null;
        idle=0;
        safe=Screen.safeArea;
        scale=Mathf.Min(safe.width/Width,safe.height/1250f);
        height=safe.height/scale;
        canvas.scaleFactor=scale;
        root=Node(canvas.transform,"Safe area",safe.center.x/scale,(Screen.height-safe.center.y)/scale,Width,height);
        float w=Screen.width/scale,h=Screen.height/scale;
        var bg=art.Picture(root,artNames[World],360,height/2,Mathf.Max(w,h*9/16),Mathf.Max(h,w*16/9));
        bg.color=Col("ECF6FF");
        art.Box(root,360,height/2,w+150,h+200,"132A6525",0);
        gameView=Node(root,"Play",360,height/2,720,height);
        playButtons.Clear();
        top=height*.5f-329;
        step=Board/L.n;
        Header();
        DrawBoard();
        Footer();
        Display(board.tiles);
        Stats(board.score,board.got,board.ice);
        if(board.id==1&&board.left==6)Hint();
        else tip.text=board.id==11?"Buzun yanında eşleştir":board.id==7?"Ember 50 puan kazandırır!":"Üç aynı canavarı yan yana getir";
        if(board.Done)Open("result");
    }
    void Panel(Transform p,float x,float y,float w,float h,string color="192959",int r=30)
    {
        art.Box(p,x,y+8,w,h,"0B184BAA",r);
        art.Box(p,x,y,w,h,"D6FBFF",r);
        art.Box(p,x,y+1,w-7,h-7,color,r-3);
    }
    void Button(float x,float y,float w,float h,string text,Action run,bool gold=false,int size=30)
    {
        var p=modal?modal:gameView;
        art.Box(p,x,y+6,w,h,gold?"BE6421":"132662",Mathf.Min(30,(int)h/2));
        art.Box(p,x,y,w,h,gold?"FFDA58":"4160B7",Mathf.Min(30,(int)h/2));
        art.Label(p,text,x,y-1,w-12,h-4,size,gold?"573310":"FFFFFF");
        (modal?menuButtons:playButtons).Add((new Rect(x-w/2,y-h/2,w,h+4),run));
    }
    void Header()
    {
        var p=gameView;
        float y=top-215-Mathf.Clamp((height-1250)*.11f,0,65);
        Button(85,y,110,76,"",()=>Open("levels"));
        for(int i=0;i<3;i++)for(int j=0;j<2;j++)art.Box(p,69+i*16,y-8+j*16,12,12,"FFFFFF",3);
        Button(635,y,110,76,"",()=>Open("pause"));
        for(int i=-1;i<=1;i+=2)art.Box(p,635+i*11,y,12,34,"FFFFFF",4);
        var title=art.Label(p,"BÖLÜM "+board.id,360,y-15,400,62,48,"FFFFFF");
        var shadow=title.gameObject.AddComponent<Outline>();
        shadow.effectColor=Col("1F376CD9");shadow.effectDistance=new Vector2(3,-3);
        art.Box(p,360,y+31,272,43,"193475DF",21);
        art.Label(p,worlds[World],360,y+30,256,40,24,"FFFFFF");
        y=top-83;
        Panel(p,360,y,670,121);
        art.Picture(p,"Cup",85,y-3,78,78);
        score=art.Label(p,"",296,y-22,325,54,39,"FFFFFF");
        art.Box(p,296,y+23,316,21,"0A1742",10);
        meter=art.Box(p,141,y+23,1,15,"5CF58B",7);
        meter.rectTransform.pivot=new Vector2(0,.5f);
        art.Box(p,482,y,3,78,"50619C",1);
        art.Label(p,"HAMLE",587,y-26,165,35,23,"BDDBFF");
        turns=art.Label(p,"",587,y+15,172,62,51,"FFE277");
    }
    void DrawBoard()
    {
        var p=gameView;
        Panel(p,360,top+325,680,680,"152251",38);
        int count=board.tiles.Length;
        cells=new Image[count];backs=new Image[count];monsters=new RawImage[count];
        for(int i=0;i<count;i++){
            float x=35+(i%L.n+.5f)*step,y=top+(i/L.n+.5f)*step;
            backs[i]=art.Box(p,x,y,step-5,step-5,"27376F",20);
            cells[i]=art.Box(p,x,y,step-11,step-11,"40548F",18);
            art.Box(p,x,y+step*.30f,step*.58f,step*.135f,"14215375",10);
        }
        pieces=Node(p,"Pieces",360,top+325,Board,Board);
        pieces.gameObject.AddComponent<RectMask2D>();
        for(int i=0;i<count;i++)monsters[i]=art.Picture(pieces,null,0,0,step,step);
    }
    void Footer()
    {
        var p=gameView;
        float y=top+736;
        Panel(p,251,y,450,93,"F4F8FF",28);
        tip=art.Label(p,"",251,y,415,76,27,"233976");
        Button(597,y,193,87,"İpucu",Hint,true,33);
        y=top+856+Mathf.Clamp((height-1250)*.15f,0,60);
        bool task=L.target>=0||L.ice.Length>0;
        Panel(p,360,y,660,task?143:116,"1C3168",27);
        objectives=art.Label(p,"",360,y-(task?40:32),617,39,24,"D4E8FF");
        float unit=622f/L.types;
        for(int i=0;i<L.types;i++){
            float x=49+(i+.5f)*unit;
            int kind=i;
            playButtons.Add((new Rect(x-unit/2,y-12,unit,67),()=>{
                tip.text=PopLevel.Names[kind]+"  ·  "+GreenPoints(PopLevel.Points[kind]);
                Voice(kind,.65f);
            }));
            art.Picture(p,"Portraits/"+PopLevel.Names[i],x-24,y+19,55,55);
            art.Label(p,"+"+PopLevel.Points[i],x+27,y+21,54,43,26,"83FF9B");
        }
    }
    void Stats(int value,int got,bool[] ice)
    {
        score.text=(value>0?"<color=#83FF9B>"+value+"</color>":"0")+" / "+L.goal;
        turns.text=board.left.ToString();
        meter.rectTransform.sizeDelta=new Vector2(310*Mathf.Clamp01((float)value/L.goal),15);
        var tasks=new List<string>();
        if(L.target>=0)tasks.Add(PopLevel.Names[L.target]+"  "+Math.Min(got,L.quota)+" / "+L.quota);
        if(L.ice.Length>0)tasks.Add("Buz  "+(L.ice.Length-ice.Count(x=>x))+" / "+L.ice.Length);
        objectives.text=tasks.Count==0?"CANAVAR PUANLARI":string.Join("     •     ",tasks);
        for(int i=0;i<ice.Length;i++){
            cells[i].color=ice[i]?Col("63BFE4"):tileColor[(i/L.n+i%L.n)%2];
            backs[i].color=ice[i]?Col("B6FAFF"):Col("28396F");
        }
    }
    Vector2 Position(int i)=>new Vector2((i%L.n+.5f)*step,-(i/L.n+.5f)*step);
    void Display(int[] data)
    {
        for(int i=0;i<data.Length;i++){
            var r=monsters[i];
            art.Monster(r,data[i],step*.94f);
            r.rectTransform.anchoredPosition=Position(i);
            r.rectTransform.localScale=Vector3.one;
        }
    }
    void Highlight(int a=-1,int b=-1)
    {
        selected=a;hintA=hintB=-1;
        for(int i=0;i<backs.Length;i++)backs[i].color=i==a||i==b?Col("FFDC45"):board.ice[i]?Col("B6FAFF"):Col("28396F");
    }
    void Hint()
    {
        var p=board.id==1&&board.left==6?(7,12):board.Hint();
        Highlight(p.Item1,p.Item2);
        selected=-1;hintA=p.Item1;hintB=p.Item2;
        tip.text=board.id==1&&board.left==6?"Mavi Frost’u bir kutu aşağı kaydır":"Sarı kutuları birbiriyle değiştir";
    }
}
