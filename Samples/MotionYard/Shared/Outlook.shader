Shader "Kitawolf/Yard Outlook"
{
    Properties { _Cloud ("Cirrus",2D)="gray"{} }
    SubShader
    {
        Tags { "Queue"="Background" }
        Pass
        {
            Cull Front
            ZWrite Off
            CGPROGRAM
            #pragma multi_compile_instancing
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _Cloud;
            struct Data {float4 clip:SV_POSITION; float3 dir:TEXCOORD0; UNITY_VERTEX_OUTPUT_STEREO
            };
            Data vert(appdata_base v)
            {
                Data o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_OUTPUT(Data,o);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.clip=UnityObjectToClipPos(v.vertex);
                o.dir=mul(unity_ObjectToWorld,v.vertex).xyz-_WorldSpaceCameraPos;
                return o;
            }
            float4 frag(Data i):SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                float3 d=normalize(i.dir);
                float sun=saturate(dot(d,normalize(float3(.405,.228,1))));
                float3 sky=lerp(float3(.99,.76,.56),float3(.105,.49,.79),smoothstep(-.06,.52,d.y));
                sky=lerp(sky,float3(.03,.16,.39),smoothstep(.42,1,d.y));
                float2 uv=d.xz/max(.13,d.y+.26)*float2(.17,.34)+float2(_Time.y*.0004,0);
                float2 noise=tex2D(_Cloud,uv).rg;
                float veil=smoothstep(.56,.85,noise.x*.78+noise.y*.22);
                sky=lerp(sky,float3(1,.94,.87),veil*.44*smoothstep(.035,.24,d.y));
                sky+=float3(.64,.32,.1)*pow(sun,13);
                sky+=float3(1,.92,.63)*smoothstep(.9987,.9989,sun);
                return float4(sky,1);
            }
            ENDCG
        }
    }
}
