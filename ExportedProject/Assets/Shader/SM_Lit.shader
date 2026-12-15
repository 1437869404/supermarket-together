// Self-contained lit shader for procedurally generated materials.
// Deliberately depends on NOTHING outside Unity core uniforms, so it compiles
// even when the URP package is absent or its shaders were stripped during export.
Shader "SM/Lit"
{
    Properties
    {
        _BaseColor ("Base Color", Color) = (1,1,1,1)
        _Shade ("Ambient Strength", Range(0,2)) = 1.0
        _Spec ("Specular", Range(0,1)) = 0.15
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
            "Queue" = "Geometry"
            "RenderPipeline" = "UniversalPipeline"
        }

        Pass
        {
            Name "SMForward"
            Tags { "LightMode" = "SRPDefaultUnlit" }

            Cull Back
            ZWrite On
            ZTest LEqual

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0

            // Unity built-in matrices (present in both URP and built-in)
            float4x4 unity_ObjectToWorld;
            float4x4 unity_MatrixVP;

            float4 _BaseColor;
            float _Shade;
            float _Spec;

            struct v2f
            {
                float4 pos   : SV_POSITION;
                float3 wpos  : TEXCOORD0;
                float3 wnor  : TEXCOORD1;
                float4 col   : COLOR;
            };

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float4 color  : COLOR;
            };

            v2f vert(appdata v)
            {
                v2f o;
                float4 worldPos = mul(unity_ObjectToWorld, v.vertex);
                o.wpos = worldPos.xyz;
                o.wnor = normalize(mul((float3x3)unity_ObjectToWorld, v.normal));
                o.pos = mul(unity_MatrixVP, worldPos);
                o.col = v.color;
                return o;
            }

            float4 frag(v2f i) : SV_TARGET
            {
                float3 n = normalize(i.wnor);

                // Fixed key light so the result never depends on pipeline light data
                float3 L = normalize(float3(-0.42, -0.80, -0.43));
                float lam = saturate(dot(n, -L));

                // Hemisphere ambient: sky above, warmer bounce below
                float hemi = n.y * 0.5 + 0.5;
                float3 sky    = float3(0.68, 0.73, 0.80);
                float3 ground = float3(0.46, 0.43, 0.40);
                float3 amb = lerp(ground, sky, hemi) * _Shade;

                // Cheap specular for a bit of material response
                float3 V = normalize(_WorldSpaceCameraPos.xyz - i.wpos);
                float3 H = normalize(-L + V);
                float spec = pow(saturate(dot(n, H)), 24.0) * _Spec;

                float3 albedo = _BaseColor.rgb * i.col.rgb;
                float3 lit = albedo * (amb * 0.85 + lam * 0.80) + spec;

                return float4(lit, _BaseColor.a * i.col.a);
            }
            ENDHLSL
        }

        // Fallback pass for renderers that ignore SRPDefaultUnlit
        Pass
        {
            Name "SMForwardFallback"
            Tags { "LightMode" = "UniversalForward" }

            Cull Back
            ZWrite On
            ZTest LEqual

            HLSLPROGRAM
            #pragma vertex vert2
            #pragma fragment frag2
            #pragma target 3.0

            float4x4 unity_ObjectToWorld;
            float4x4 unity_MatrixVP;

            float4 _BaseColor;
            float _Shade;
            float _Spec;

            struct v2f2
            {
                float4 pos  : SV_POSITION;
                float3 wpos : TEXCOORD0;
                float3 wnor : TEXCOORD1;
                float4 col  : COLOR;
            };

            struct appdata2
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float4 color  : COLOR;
            };

            v2f2 vert2(appdata2 v)
            {
                v2f2 o;
                float4 worldPos = mul(unity_ObjectToWorld, v.vertex);
                o.wpos = worldPos.xyz;
                o.wnor = normalize(mul((float3x3)unity_ObjectToWorld, v.normal));
                o.pos = mul(unity_MatrixVP, worldPos);
                o.col = v.color;
                return o;
            }

            float4 frag2(v2f2 i) : SV_TARGET
            {
                float3 n = normalize(i.wnor);
                float3 L = normalize(float3(-0.42, -0.80, -0.43));
                float lam = saturate(dot(n, -L));
                float hemi = n.y * 0.5 + 0.5;
                float3 sky    = float3(0.68, 0.73, 0.80);
                float3 ground = float3(0.46, 0.43, 0.40);
                float3 amb = lerp(ground, sky, hemi) * _Shade;
                float3 albedo = _BaseColor.rgb * i.col.rgb;
                return float4(albedo * (amb * 0.85 + lam * 0.80), _BaseColor.a * i.col.a);
            }
            ENDHLSL
        }
    }

    FallBack Off
}