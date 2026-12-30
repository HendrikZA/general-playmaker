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
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct Data { float4 p:SV_POSITION; float2 uv:TEXCOORD0; };
            Data vert(appdata_base v)
            {
                Data o;
                o.p=UnityObjectToClipPos(v.vertex);
                o.uv=2*v.texcoord.xy-1;
                return o;
            }
            float4 frag(Data i):SV_Target
            {
                return float4(.004,.009,.03,.56*pow(saturate(1-dot(i.uv,i.uv)),2));
            }
            ENDCG
        }
    }
}
