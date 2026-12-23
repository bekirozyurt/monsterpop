using System;
using UnityEngine;
using static PopArt;

public sealed partial class MonsterPop
{
    void LanguageRow(float y)
    {
        art.Label(modal,GameText.Language,175,y,155,62,27,"D6E8FF");
        Button(346,y,164,72,"Türkçe",()=>ChangeLanguage(false),!GameText.English,28);
        Button(530,y,164,72,"English",()=>ChangeLanguage(true),GameText.English,28);
    }

    void ChangeLanguage(bool english)
    {
        if(GameText.English==english)return;
        bool paused=menu=="pause";
        GameText.Select(english);
        Layout();
        if(paused)Open("pause");
    }

    void Close()
    {
        if(modal)Destroy(modal.gameObject);
        modal=null;menu=null;menuButtons.Clear();
        idle=0;
    }
    void Open(string which)
    {
        Close();
        menu=which;
        modal=Node(root,"Overlay",360,height/2,720,height);
        float y=height/2;
        art.Box(modal,360,y,Screen.width/scale+200,Screen.height/scale+200,"070F34C9",0);
        float h=which=="levels"?930:which=="info"?920:which=="pause"?970:which=="confirm"?460:690;
        Panel(modal,360,y,630,h,"21336B",42);
        void Write(string s,float offset,int size=32,string color="FFFFFF",int box=64){
            art.Label(modal,s,360,y+offset,552,box,size,color);
        }
        void Choice(string text,int dy,Action action,bool gold=false){
            Button(360,y+dy,496,87,text,action,gold,33);
        }
        if(which=="pause"){
            Write(GameText.Settings,-413,47);
            Write(GameText.LevelName+board.id+"    ·    "+WorldName,-350,27,"CDDEFF");
            LanguageRow(y-267);
            Choice(GameText.Resume,-165,Close,true);
            Choice(GameText.Levels,-58,()=>Open("levels"));
            Choice(GameText.Restart,49,()=>Open("confirm"));
            Button(230,y+156,238,87,sound?GameText.SoundOn:GameText.SoundOff,()=>{
                sound=!sound;PlayerPrefs.SetInt(SoundKey,sound?1:0);PlayerPrefs.Save();
                if(sound)PlaySound("button");else speaker.Stop();
                Open("pause");
            },false,27);
            Button(490,y+156,238,87,voices?GameText.VoicesOn:GameText.VoicesOff,()=>{
                voices=!voices;PlayerPrefs.SetInt(VoicesKey,voices?1:0);PlayerPrefs.Save();
                if(voices)Voice(0,.65f);
                Open("pause");
            },false,25);
            Choice(GameText.How,263,()=>Open("info"));
            Write("Monster Pop   ·   "+Application.version,393,23,"B6CAF9");
        }else if(which=="levels"){
            Write(GameText.Levels,-386,50);
            for(int i=1;i<=levels.Length;i++){
                int id=i;
                float x=360+((i-1)%5-2)*108,cy=y-270+((i-1)/5)*106;
                if(i<=unlocked){
                    Button(x,cy,92,84,i.ToString(),()=>{
                        if(board.id==id&&!board.Done)Close();
                        else if(board.Done)LoadLevel(id);
                        else OpenLevelConfirmation(id);
                    },i==board.id,35);
                    if(PlayerPrefs.HasKey("record."+i))art.Picture(modal,"Star",x+32,cy-33,31,31);
                }else{
                    art.Box(modal,x,cy,92,84,"152652",24);
                    art.Label(modal,i.ToString(),x,cy,84,68,33,"829ACD");
                }
            }
            Choice(GameText.Back,376,()=>{if(board.Done)Open("result");else Close();});
        }else if(which=="confirm"){
            RestartChoices(board.id);
        }else if(which=="info"){
            Write(GameText.How,-389,46);
            Write(GameText.SwapHelp,-277,30,"FFFFFF",108);
            Write(GameText.MatchHelp,-110,29,"D6E5FF",176);
            Write(GameText.Credits,47,27,"FFE078");
            Write(GameText.Attribution,139,24,"FFFFFF",112);
            Button(222,y+250,257,76,GameText.Source,()=>Application.OpenURL("https://sketchfab.com/3d-models/ultimate-monsters-pack-fd72e114d119488da71fe3a16f216c4f"),false,25);
            Button(498,y+250,257,76,GameText.License,()=>Application.OpenURL("https://creativecommons.org/licenses/by/4.0/"),false,25);
            Choice(GameText.Back,365,()=>Open("pause"),true);
        }else{
            Panel(modal,360,y+421,630,110,"21336B",36);
            LanguageRow(y+421);
            bool final=board.id==levels.Length;
            art.Picture(modal,board.Won?"Cup":"Portraits/Pip",360,y-221,149,149);
            Write(board.Won?(final?GameText.Complete:GameText.Won):GameText.Lost,-99,45,"FFE078");
            Write(board.score+" / "+L.goal+GameText.Points,-23,38,"83FF9B");
            Write(board.Won?GameText.Best+PlayerPrefs.GetInt("record."+board.id):
                (L.quota>board.got?string.Format(GameText.Missing,PopLevel.Names[L.target],L.quota-board.got):
                board.IceLeft>0?GameText.IceLeft+board.IceLeft:GameText.PointsLeft+Math.Max(0,L.goal-board.score)),48,28,"CFE4FF");
            Choice(board.Won&&!final?GameText.Next:GameText.Replay,143,()=>LoadLevel(board.Won&&!final?board.id+1:board.id),true);
            Choice(GameText.Levels,252,()=>Open("levels"));
        }
    }
    void OpenLevelConfirmation(int id)
    {
        Close();menu="confirm";
        modal=Node(root,"Overlay",360,height/2,720,height);
        art.Box(modal,360,height/2,Screen.width/scale+200,Screen.height/scale+200,"070F34C9",0);
        Panel(modal,360,height/2,630,460,"21336B",42);
        RestartChoices(id);
    }
    void RestartChoices(int id)
    {
        float y=height/2;
        art.Label(modal,id==board.id?GameText.RestartPrompt:string.Format(GameText.SwitchPrompt,id),360,y-143,565,72,40,"FFFFFF");
        art.Label(modal,GameText.ResetWarning,360,y-67,568,54,28,"D6E8FF");
        Button(360,y+26,496,82,GameText.Yes,()=>LoadLevel(id),true);
        Button(360,y+132,496,82,GameText.Cancel,Close);
    }
}
