Shader "Kitawolf/Yard Contact"
{
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            Cull Off
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha
            CGPROGRAM
            #pragma multi_compile_instancing
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct Data { float4 p:SV_POSITION; float2 uv:TEXCOORD0;  UNITY_VERTEX_OUTPUT_STEREO
            };
            Data vert(appdata_base v)
            {
                Data o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_OUTPUT(Data,o);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.p=UnityObjectToClipPos(v.vertex);
                o.uv=2*v.texcoord.xy-1;
                return o;
            }
            float4 frag(Data i):SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                return float4(.004,.009,.03,.56*pow(saturate(1-dot(i.uv,i.uv)),2));
            }
            ENDCG
        }
    }
}
