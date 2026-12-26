// Realistic world terrain that fades into the parchment map at continental zoom.
// Heights, colours, climate and the parchment are global textures (see WorldData.BindGlobals).
Shader "WorldMap/Terrain"
{
    Properties
    {
        _DetailStrength ("Close-up detail", Range(0, 1)) = 1
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }
        Cull Off

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        CBUFFER_START(UnityPerMaterial)
            float _DetailStrength;
        CBUFFER_END
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            ZWrite On ZTest LEqual

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "WorldSurface.hlsl"

            struct TerrainAttributes { float4 positionOS : POSITION; };
            struct TerrainVaryings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float2 uv : TEXCOORD1;
            };

            TerrainVaryings Vert(TerrainAttributes v)
            {
                TerrainVaryings o;
                float hM;
                o.positionWS = PatchWorld(v.positionOS.xyz, o.uv, hM);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                return o;
            }

            half4 Frag(TerrainVaryings i) : SV_Target
            {
                Light sun = GetMainLight(TransformWorldToShadowCoord(i.positionWS));
                SurfaceIn s;
                s.posWS = i.positionWS;
                s.uv = i.uv;
                s.dx = ddx(i.positionWS.xz);
                s.dy = ddy(i.positionWS.xz);
                s.sunDir = sun.direction;
                s.sunCol = sun.color;
                s.shadow = sun.shadowAttenuation;
                s.detail = _DetailStrength;
                return half4(SurfaceColor(s), 1.0);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            ZWrite On ZTest LEqual ColorMask 0

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex ShadowVert
            #pragma fragment ShadowFrag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            #include "WorldCommon.hlsl"

            float3 _LightDirection;

            struct TerrainAttributes { float4 positionOS : POSITION; };

            float4 ShadowVert(TerrainAttributes v) : SV_POSITION
            {
                float2 uv; float hM;
                float3 wp = PatchWorld(v.positionOS.xyz, uv, hM);
                float4 cs = TransformWorldToHClip(ApplyShadowBias(wp, float3(0, 1, 0), _LightDirection));
                #if UNITY_REVERSED_Z
                    cs.z = min(cs.z, UNITY_NEAR_CLIP_VALUE);
                #else
                    cs.z = max(cs.z, UNITY_NEAR_CLIP_VALUE);
                #endif
                return cs;
            }
            half4 ShadowFrag() : SV_Target { return 0; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite On ColorMask R

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex DepthVert
            #pragma fragment DepthFrag
            #include "WorldCommon.hlsl"

            struct TerrainAttributes { float4 positionOS : POSITION; };

            float4 DepthVert(TerrainAttributes v) : SV_POSITION
            {
                float2 uv; float hM;
                return TransformWorldToHClip(PatchWorld(v.positionOS.xyz, uv, hM));
            }
            half4 DepthFrag() : SV_Target { return 0; }
            ENDHLSL
        }
    }
}
