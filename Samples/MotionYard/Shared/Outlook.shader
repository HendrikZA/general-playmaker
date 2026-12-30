Shader "Kitawolf/Yard Outlook"
{
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Opaque" }
        Pass
        {
            ZWrite Off
            Cull Off
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct Data { float4 p:SV_POSITION; float2 uv:TEXCOORD0; };
            Data vert(appdata_base v)
            {
                Data o;
                o.p=UnityObjectToClipPos(v.vertex);
                o.uv=(v.texcoord.xy-.5)*float2(32,18);
                return o;
            }
            float ridge(float x,float seed)
            {
                float k=floor(x);
                return lerp(frac(sin(k+seed)*621.7),frac(sin(k+1+seed)*621.7),frac(x));
            }
            float4 frag(Data i):SV_Target
            {
                float2 p=i.uv;
                float h=smoothstep(.35,3.35,p.y);
                float3 col=lerp(float3(1,.66,.48),float3(.25,.44,.75),h);
                float d=length(p-float2(3.7,1.9));
                col+=float3(.23,.18,.09)*exp(-d*d);
                col=lerp(col,float3(1,.97,.80),1-smoothstep(.39,.405,d));
                for(int j=0;j<3;j++)
                {
                    float x=p.x+j*8;
                    float y=.82-j*.38+ridge(x*.68,j+1)*.82+ridge(x*2.2,j+4)*.18;
                    float3 rock=lerp(float3(.62,.52,.66),float3(.16,.32,.48),j*.5);
                    col=lerp(col,rock+.07*(y-p.y),1-smoothstep(y,y+.014,p.y));
                }
                #ifndef UNITY_COLORSPACE_GAMMA
                col=GammaToLinearSpace(max(col,0));
                #endif
                return float4(col,1);
            }
            ENDCG
        }
    }
}
