using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

public static class PopIcon
{
    const string Folder="Assets/Branding/";
    const int Size=1024;
    static Texture2D ImportIcon(string file, Texture2D icon)
    {
        string path=Folder+file+".png";
        File.WriteAllBytes(path,icon.EncodeToPNG());
        Object.DestroyImmediate(icon);
        AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
        var importer=(TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureCompression=TextureImporterCompression.Uncompressed;
        importer.mipmapEnabled=false;
        importer.alphaIsTransparency=true;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    [MenuItem("Monster Pop/Refresh Android icons")]
    public static void Apply()
    {
        var source=new Texture2D(2,2,TextureFormat.RGBA32,false);
        if(!source.LoadImage(File.ReadAllBytes(Folder+"Frost.png")))throw new IOException("Missing Frost artwork");
        source.wrapMode=TextureWrapMode.Clamp;
        var back=new Texture2D(Size,Size,TextureFormat.RGB24,false);
        var front=new Texture2D(Size,Size,TextureFormat.RGBA32,false);
        var flat=new Texture2D(Size,Size,TextureFormat.RGB24,false);
        // Android masks the outer part of the 108 dp adaptive canvas.
        // The full-size legacy artwork uses the same 72 dp viewport.
        Color Foreground(Vector2 uv){
            var p=(uv-Vector2.one*.5f)/.64f+Vector2.one*.5f;
            if(p.x<=0||p.x>=1||p.y<=0||p.y>=1)return Color.clear;
            return source.GetPixelBilinear(p.x,p.y);
        }
        Color Sunshine(Vector2 uv){
            var pos=uv-Vector2.one*.5f;
            float rays=Mathf.Pow(.5f+.5f*Mathf.Cos(14*Mathf.Atan2(pos.y,pos.x)),3);
            float glow=Mathf.Clamp01(1.14f-2.3f*pos.magnitude+.26f*pos.y+.18f*rays);
            return Color.Lerp(new Color32(255,104,35,255),new Color32(255,229,64,255),glow);
        }
        for(int y=0;y<Size;y++)
        for(int x=0;x<Size;x++){
            var uv=new Vector2((x+.5f)/Size,(y+.5f)/Size);
            back.SetPixel(x,y,Sunshine(uv));
            front.SetPixel(x,y,Foreground(uv));
            var crop=(uv-Vector2.one*.5f)*(2f/3f)+Vector2.one*.5f;
            var pixel=Foreground(crop);
            flat.SetPixel(x,y,Color.Lerp(Sunshine(crop),pixel,pixel.a));
        }
        Object.DestroyImmediate(source);
        var bg=ImportIcon("Sunshine",back);
        var fg=ImportIcon("FrostAdaptive",front);
        var standard=ImportIcon("MonsterPop",flat);
        PlayerSettings.SetIcons(NamedBuildTarget.Unknown,new[]{standard},IconKind.Application);
        var android=NamedBuildTarget.Android;
        foreach(var kind in PlayerSettings.GetSupportedIconKinds(android)){
            var icons=PlayerSettings.GetPlatformIcons(android,kind);
            foreach(var icon in icons){
                if(icon.maxLayerCount>=2){
                    icon.SetTexture(bg,0);
                    icon.SetTexture(fg,1);
                }else icon.SetTexture(standard,0);
            }
            Debug.Log("Android launcher: "+kind+" slots "+icons.Length);
            PlayerSettings.SetPlatformIcons(android,kind,icons);
        }
        AssetDatabase.SaveAssets();
    }
}

#if UNITY_ANDROID
// Unity 6.6 only exposes adaptive slots for this project. Some launchers and
// APK viewers still use the unlayered mipmap, which otherwise stays generic.
public sealed class PopLegacyIcons : UnityEditor.Android.IPostGenerateGradleAndroidProject
{
    public int callbackOrder=>100;
    public void OnPostGenerateGradleAndroidProject(string path)
    {
        string res=Path.GetFullPath(Path.Combine(path,"../launcher/src/main/res"));
        if(!Directory.Exists(res))throw new DirectoryNotFoundException(res);
        var icon=new Texture2D(2,2,TextureFormat.RGB24,false);
        if(!icon.LoadImage(File.ReadAllBytes("Assets/Branding/MonsterPop.png")))throw new IOException("Missing standard icon");
        foreach(var entry in new[]{("ldpi",36),("mdpi",48),("hdpi",72),("xhdpi",96),("xxhdpi",144),("xxxhdpi",192)}){
            int n=entry.Item2;
            var raster=new Texture2D(n,n,TextureFormat.RGB24,false);
            for(int y=0;y<n;y++)for(int x=0;x<n;x++){
                Color color=Color.clear;
                for(int v=0;v<4;v++)for(int u=0;u<4;u++)
                    color+=icon.GetPixelBilinear((x+(u+.5f)/4f)/n,(y+(v+.5f)/4f)/n);
                raster.SetPixel(x,y,color/16);
            }
            string dir=Path.Combine(res,"mipmap-"+entry.Item1);
            Directory.CreateDirectory(dir);
            File.WriteAllBytes(Path.Combine(dir,"app_icon.png"),raster.EncodeToPNG());
            Object.DestroyImmediate(raster);
        }
        Object.DestroyImmediate(icon);
        Debug.Log("Monster Pop: 6 legacy launcher icons generated.");
    }
}
#endif
