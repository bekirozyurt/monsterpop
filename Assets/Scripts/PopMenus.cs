using System;
using UnityEngine;
using static PopArt;

public sealed partial class MonsterPop
{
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
        float h=which=="levels"?930:which=="info"?920:which=="pause"?835:which=="confirm"?460:690;
        Panel(modal,360,y,630,h,"21336B",42);
        void Write(string s,float offset,int size=32,string color="FFFFFF",int box=64){
            art.Label(modal,s,360,y+offset,552,box,size,color);
        }
        void Choice(string text,int dy,Action action,bool gold=false){
            Button(360,y+dy,496,87,text,action,gold,33);
        }
        if(which=="pause"){
            Write("Duraklatıldı",-335,47);
            Write("Bölüm "+board.id+"    ·    "+worlds[World],-263,27,"CDDEFF");
            Choice("Devam et",-165,Close,true);
            Choice("Bölümler",-58,()=>Open("levels"));
            Choice("Yeniden başlat",49,()=>Open("confirm"));
            Button(230,y+156,238,87,sound?"Ses açık":"Ses kapalı",()=>{
                sound=!sound;PlayerPrefs.SetInt(SoundKey,sound?1:0);PlayerPrefs.Save();
                if(sound)PlaySound("button");else speaker.Stop();
                Open("pause");
            },false,27);
            Button(490,y+156,238,87,voices?"Canavar sesi açık":"Canavar sesi kapalı",()=>{
                voices=!voices;PlayerPrefs.SetInt(VoicesKey,voices?1:0);PlayerPrefs.Save();
                if(voices)Voice(0,.65f);
                Open("pause");
            },false,25);
            Choice("Nasıl oynanır?",263,()=>Open("info"));
            Write("Monster Pop   ·   "+Application.version,363,23,"B6CAF9");
        }else if(which=="levels"){
            Write("Bölümler",-386,50);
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
            Choice("Geri",376,()=>{if(board.Done)Open("result");else Close();});
        }else if(which=="confirm"){
            RestartChoices(board.id);
        }else if(which=="info"){
            Write("Nasıl oynanır?",-389,46);
            Write("Bir canavarı komşu kutuya kaydır veya\niki komşu kutuya sırayla dokun.",-277,30,"FFFFFF",108);
            Write("Yatay ya da dikey üçlüler patlar. Beşli\ntüm sırayı temizler. Zincirler ×2 ve ×3\npuan verir. Buzun üstünde veya\nhemen yanında eşleştirerek buzu kır.",-110,29,"D6E5FF",176);
            Write("Monster Pop   ·   Model künyesi",47,27,"FFE078");
            Write("Ultimate Monsters Pack  •  Quaternius\nCC BY 4.0  ·  İskelet, renk, animasyon ve\nportreler uyarlanmıştır.",139,24,"FFFFFF",112);
            Button(222,y+250,257,76,"Model kaynağı",()=>Application.OpenURL("https://sketchfab.com/3d-models/ultimate-monsters-pack-fd72e114d119488da71fe3a16f216c4f"),false,25);
            Button(498,y+250,257,76,"Lisans",()=>Application.OpenURL("https://creativecommons.org/licenses/by/4.0/"),false,25);
            Choice("Geri",365,()=>Open("pause"),true);
        }else{
            bool final=board.id==levels.Length;
            art.Picture(modal,board.Won?"Cup":"Portraits/Pip",360,y-221,149,149);
            Write(board.Won?(final?"Tüm bölümler bitti!":"Bölüm tamamlandı!"):"Hamleler bitti",-99,45,"FFE078");
            Write(board.score+" / "+L.goal+" puan",-23,38,"83FF9B");
            Write(board.Won?"En iyi puan   "+PlayerPrefs.GetInt("record."+board.id):
                (L.quota>board.got?PopLevel.Names[L.target]+" eksik   "+(L.quota-board.got):
                board.IceLeft>0?"Kalan buz   "+board.IceLeft:"Kalan puan   "+Math.Max(0,L.goal-board.score)),48,28,"CFE4FF");
            Choice(board.Won&&!final?"Sonraki bölüm":"Tekrar oyna",143,()=>LoadLevel(board.Won&&!final?board.id+1:board.id),true);
            Choice("Bölümler",252,()=>Open("levels"));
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
        art.Label(modal,id==board.id?"Yeniden başlatılsın mı?":id+". bölüme geçilsin mi?",360,y-143,565,72,40,"FFFFFF");
        art.Label(modal,"Bu turdaki ilerlemen sıfırlanacak.",360,y-67,568,54,28,"D6E8FF");
        Button(360,y+26,496,82,"Evet",()=>LoadLevel(id),true);
        Button(360,y+132,496,82,"Vazgeç",Close);
    }
}
