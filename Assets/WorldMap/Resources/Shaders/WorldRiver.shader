// River ribbons draped on the terrain. Width is the real river width, but never thinner than ~1.5 screen pixels,
// and small rivers fade out as you zoom out (like a good map).
Shader "WorldMap/River"
{
    Properties { [HideInInspector] _Unused ("Unused", Float) = 0 }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent-10" }
        Cull Off
        ZWrite Off
        ZTest LEqual
        Blend SrcAlpha OneMinusSrcAlpha

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        CBUFFER_START(UnityPerMaterial)
            float _Unused;
        CBUFFER_END
        ENDHLSL

        Pass
        {
            Name "River"
            Tags { "LightMode" = "UniversalForward" }
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "WorldSurface.hlsl"

            struct RiverAttributes
            {
                float4 positionOS : POSITION;   // centre line (km), y unused
                float3 normalOS : NORMAL;       // sideways direction in xz
                float2 uv0 : TEXCOORD0;         // x = side (-1/+1), y = real half width (km)
                float2 uv1 : TEXCOORD1;         // x = discharge (m3/s), y = distance to the nearer end (km)
            };
            struct RiverVaryings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float4 data : TEXCOORD1;        // side, alpha, mouth
            };

            RiverVaryings Vert(RiverAttributes v)
            {
                RiverIn r;
                r.centre = v.positionOS.xz;
                r.side = v.normalOS.xz;
                r.s = v.uv0.x;
                r.halfKm = v.uv0.y;
                r.q = v.uv1.x;
                r.endKm = v.uv1.y;
                RiverPoint p = RiverVertex(r);
                RiverVaryings o;
                o.positionWS = p.posWS;
                o.positionCS = TransformWorldToHClip(p.posWS);
                o.data = float4(v.uv0.x, p.vis, p.mouth);
                return o;
            }

            half4 Frag(RiverVaryings i) : SV_Target
            {
                Light sun = GetMainLight(TransformWorldToShadowCoord(i.positionWS));
                float4 c = RiverColor(i.positionWS, i.data.x, i.data.y, i.data.zw, sun.direction, sun.color, sun.shadowAttenuation);
                clip(c.a - 0.004);
                return half4(c);
            }
            ENDHLSL
        }
    }
}
