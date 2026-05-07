Shader "URP/GPUGrass_Final"
{
    Properties
    {
        _TopColor ("Top Color", Color) = (0.3,0.9,0.3,1)
        _BottomColor ("Bottom Color", Color) = (0.1,0.4,0.1,1)
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct GrassData
            {
                float3 position;
                float3 normal;
                float rotation;
                float pad;
            };

            StructuredBuffer<GrassData> _GrassBuffer;

            float4 _TopColor;
            float4 _BottomColor;

            struct Attributes
            {
                float3 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                uint instanceID : SV_InstanceID;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Varyings vert (Attributes IN)
            {
                GrassData g = _GrassBuffer[IN.instanceID];

                float3 up = normalize(g.normal);
                float3 right = normalize(cross(float3(0,1,0), up));
                float3 forward = cross(up, right);

                float s = sin(g.rotation);
                float c = cos(g.rotation);

                float3 local =
                    IN.positionOS.x * (right * c + forward * s) +
                    IN.positionOS.y * up +
                    IN.positionOS.z * (-right * s + forward * c);

                float3 worldPos = g.position + local;

                Varyings OUT;
                OUT.positionHCS = TransformWorldToHClip(worldPos);
                OUT.uv = IN.uv;
                return OUT;
            }

            float4 frag (Varyings IN) : SV_Target
            {
                return lerp(_BottomColor, _TopColor, IN.uv.y);
            }
            ENDHLSL
        }
    }
}
