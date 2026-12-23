using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// One camera draws six animated prefabs into a shared 3x2 atlas. Even on an
// 8x8 board only six skinned meshes and six animator controllers run.
public sealed class PopArt
{
    public readonly RenderTexture sheet;
    readonly Font font;
    readonly Dictionary<int,Sprite> rounded=new Dictionary<int,Sprite>();
    readonly Dictionary<string,Texture2D> textures=new Dictionary<string,Texture2D>();
    public static readonly string[] Models={"02_Pink_Blob","11_Cat_Blob","04_Orc_Blob","00_Yeti_Blob","33_Dragon","32_Ghost"};
    static readonly float[] Scale={.80f,.87f,.91f,.97f,1.03f,1};
    public PopArt()
    {
        font=Resources.Load<Font>("LiberationSans");
        var background=new GameObject("Screen").AddComponent<Camera>();
        background.cullingMask=0;
        background.clearFlags=CameraClearFlags.SolidColor;
        background.backgroundColor=Col("14204C");
        background.allowHDR=false;
        var cam=new GameObject("Monster atlas").AddComponent<Camera>();
        cam.transform.position=new Vector3(0,0,-10);
        cam.orthographic=true;cam.orthographicSize=2.16f;
        cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=Color.clear;
        cam.allowHDR=false;cam.allowMSAA=false;cam.depth=-2;cam.cullingMask=1<<8;
        sheet=new RenderTexture(768,512,24,RenderTextureFormat.ARGB32);
        sheet.wrapMode=TextureWrapMode.Clamp;
        cam.targetTexture=sheet;
        var sun=new GameObject("Morning light").AddComponent<Light>();
        sun.type=LightType.Directional;
        sun.transform.rotation=Quaternion.Euler(38,34,0);
        sun.intensity=.77f;
        RenderSettings.sun=sun;
        for(int i=0;i<6;i++){
            var model=Object.Instantiate(Resources.Load<GameObject>("Models/"+Models[i]));
            model.transform.position=new Vector3((i%3-1)*2.16f,(i/3-.5f)*2.16f,0);
            model.transform.rotation=Quaternion.Euler(3,-9,0);
            foreach(var t in model.GetComponentsInChildren<Transform>())t.gameObject.layer=8;
        }
    }
    public static Color Col(string value) {ColorUtility.TryParseHtmlString("#"+value,out Color c);return c;}
    public static RectTransform Node(Transform parent,string name,float x,float y,float w,float h)
    {
        var rect=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent,false);
        rect.anchorMin=rect.anchorMax=new Vector2(0,1);
        rect.sizeDelta=new Vector2(w,h);
        rect.anchoredPosition=new Vector2(x,-y);
        return rect;
    }
    Sprite Round(int radius)
    {
        if(rounded.TryGetValue(radius,out var sprite))return sprite;
        int d=2*radius+4;
        var tex=new Texture2D(d,d,TextureFormat.RGBA32,false);
        tex.wrapMode=TextureWrapMode.Clamp;
        for(int y=0;y<d;y++)for(int x=0;x<d;x++){
            float dx=Mathf.Max(0,Mathf.Abs(x+.5f-d*.5f)-2),dy=Mathf.Max(0,Mathf.Abs(y+.5f-d*.5f)-2);
            float a=Mathf.Clamp01(radius+.5f-Mathf.Sqrt(dx*dx+dy*dy));
            tex.SetPixel(x,y,new Color(1,1,1,a));
        }
        tex.Apply(false,true);
        sprite=Sprite.Create(tex,new Rect(0,0,d,d),new Vector2(.5f,.5f),100,0,SpriteMeshType.FullRect,Vector4.one*radius);
        rounded[radius]=sprite;
        return sprite;
    }
    public Image Box(Transform parent,float x,float y,float w,float h,string color,int radius=20)
    {
        var im=Node(parent,"Panel",x,y,w,h).gameObject.AddComponent<Image>();
        im.raycastTarget=false;im.color=Col(color);
        if(radius>0){im.sprite=Round(radius);im.type=Image.Type.Sliced;}
        return im;
    }
    public Text Label(Transform parent,string value,float x,float y,float w,float h,int size,string color,bool bold=true)
    {
        var t=Node(parent,"Text",x,y,w,h).gameObject.AddComponent<Text>();
        t.font=font;t.fontStyle=bold?FontStyle.Bold:FontStyle.Normal;t.fontSize=size;
        t.text=value;t.color=Col(color);t.alignment=TextAnchor.MiddleCenter;
        t.raycastTarget=false;t.resizeTextForBestFit=true;t.resizeTextMinSize=Mathf.Min(size,17);t.resizeTextMaxSize=size;
        return t;
    }
    public RawImage Picture(Transform parent,string path,float x,float y,float w,float h)
    {
        var r=Node(parent,path??"Monster",x,y,w,h).gameObject.AddComponent<RawImage>();
        if(path!=null){
            if(!textures.TryGetValue(path,out var texture))textures[path]=texture=Resources.Load<Texture2D>(path);
            r.texture=texture;
        }else r.texture=sheet;
        r.raycastTarget=false;
        return r;
    }
    public void Monster(RawImage r,int kind,float width)
    {
        const float inset=.003f;
        r.uvRect=new Rect(kind%3/3f+inset,kind/3*.5f+inset,1/3f-2*inset,.5f-2*inset);
        r.rectTransform.sizeDelta=Vector2.one*width*Scale[kind];
    }
}
