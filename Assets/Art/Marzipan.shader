Shader "Grove/Marzipan" {
 Properties {
   _BaseColor("Tint", Color) = (1,1,1,1)
   _Cull("Cull", Float) = 2
   _GroveSeason("Woodland season", Float) = 0
 }
 SubShader {
  Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
  Pass {
   Tags { "LightMode"="UniversalForwardOnly" }
   Cull Off
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
   #pragma multi_compile_fragment _ _SHADOWS_SOFT
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
   CBUFFER_START(UnityPerMaterial)
    half4 _BaseColor;
    half _GroveSeason;
   CBUFFER_END
   struct V { float4 pos:POSITION; float3 normal:NORMAL; half4 tint:COLOR; float2 uv:TEXCOORD0; };
   struct F { float4 pos:SV_POSITION; float3 world:TEXCOORD0; half3 normal:TEXCOORD1; half4 tint:COLOR; float2 uv:TEXCOORD3; };
   F vert(V i) {
    F o;
    o.world=TransformObjectToWorld(i.pos.xyz);
    o.pos=TransformWorldToHClip(o.world);
    o.normal=TransformObjectToWorldNormal(i.normal);
    o.uv=i.uv; o.tint=i.tint*_BaseColor;
    if (_GroveSeason > .5) {
      half3 c = o.tint.rgb;
      half leaf = saturate((c.g - c.r) * 8);
      half3 spring = lerp(c * half3(1.25,.88,1.05), half3(c.g * 1.45 + .09, c.g * .37, c.g * .83 + .085), leaf);
      half3 night = lerp(c * half3(.59,.53,.92), half3(c.g*.32, c.g*.53, .12 + c.g * 1.35), leaf);
      o.tint.rgb = _GroveSeason < 1.5 ? spring : night;
    }
    return o;
   }
   half4 frag(F i):SV_Target {
    Light sun=GetMainLight(TransformWorldToShadowCoord(i.world));
    half3 n=normalize(i.normal);
    half3 view=GetWorldSpaceNormalizeViewDir(i.world);
    half diffuse=saturate(dot(n,sun.direction)*.72+.34);
    half3 indirect=lerp(half3(.46,.38,.55),half3(.71,.82,.94),n.y*.5+.5);
    half3 lit=indirect+diffuse*sun.color*lerp(.52,1.,sun.shadowAttenuation);
    half rim=pow(1-saturate(dot(n,view)),3)*saturate(n.y+.4);
    half shine=pow(saturate(dot(n,normalize(view+sun.direction))),36);
    half glint=1-smoothstep(.17,.30,length(i.uv-half2(-.28,.32)));
    return half4(glint+i.tint.rgb*lit + rim*half3(.31,.27,.19)+.068*shine,1);
   }
   ENDHLSL
  }
  UsePass "Universal Render Pipeline/Lit/ShadowCaster"
  UsePass "Universal Render Pipeline/Lit/DepthOnly"
 }
}
