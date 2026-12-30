Shader "Kitawolf/Yard Finish"
{
    Properties
    {
        _Color ("Enamel", Color) = (1,1,1,1)
        _Grain ("Maple", Range(0,1)) = 0
        _Glow ("Light strip", Range(0,1)) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            float4 _Color;
            float _Glow, _Grain;
            struct Varyings { float4 clip:SV_POSITION; float3 normal:TEXCOORD0; float3 world:TEXCOORD1; };
            Varyings vert(appdata_base v)
            {
                Varyings o;
                o.clip=UnityObjectToClipPos(v.vertex);
                o.world=mul(unity_ObjectToWorld,v.vertex).xyz;
                o.normal=UnityObjectToWorldNormal(v.normal);
                return o;
            }
            // A fixed studio rig keeps the sample independent of project quality and light settings.
            float4 frag(Varyings i):SV_Target
            {
                float3 n=normalize(i.normal);
                float3 view=normalize(UNITY_MATRIX_V[2].xyz);
                float3 light=normalize(float3(.65,1,-.45));
                float key=saturate(dot(n,light));
                float sky=.5+.5*n.y;
                float rim=pow(1-saturate(dot(n,view)),3);
                float spec=pow(saturate(dot(n,normalize(light+view))),38);
                float3 shade=lerp(float3(.13,.18,.29),float3(.52,.66,.85),sky);
                float3 c=_Color.rgb*(shade+key*float3(.64,.49,.34));
                c+=spec*.44+rim*float3(.14,.21,.28);
                float stripe=i.world.x*90+sin(i.world.z*1.7+i.world.x*4);
                c*=1+_Grain*(.045*sin(stripe)+.024*sin(2.7*stripe));
                c*=.8+.2*saturate(i.world.y*1.5);
                return float4(lerp(c,_Color.rgb,_Glow),1);
            }
            ENDCG
        }
    }
}
