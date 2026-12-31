Shader "Kitawolf/Yard Finish"
{
    Properties
    {
        _Color ("Enamel", Color) = (1,1,1,1)
        _Mineral ("Mineral",2D) = "gray" {}
        _Shadow ("Sun",2D) = "black" {}
        _Receive ("Ground shadows",Float) = 0
        _Texture ("Surface",Float) = 0
        _Leaves ("Leaves",Float) = 0
        _Motes ("Pollen",Float) = 0
        _Tile ("Stone joints",Float) = 0
        _Sea ("Sea", Float) = 0
        _Grain ("Maple", Range(0,1)) = 0
        _Glow ("Light strip", Range(0,1)) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Pass
        {
            CGPROGRAM
            #pragma multi_compile_instancing
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            float4 _Color;
            float _Glow, _Grain, _Sea, _Leaves, _Motes, _Tile, _Receive, _Texture;
            sampler2D _Mineral, _Shadow;
            struct Varyings { float4 clip:SV_POSITION; float3 normal:TEXCOORD0; float3 world:TEXCOORD1; float3 tint:TEXCOORD2;  UNITY_VERTEX_OUTPUT_STEREO
            };
            Varyings vert(appdata_full v)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_OUTPUT(Varyings,o);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);

                o.world=mul(unity_ObjectToWorld,v.vertex).xyz;
                o.tint=1;
                if(_Leaves>.5){
                    float wave=sin(_Time.y*1.4+o.world.z*1.6+o.world.x)*.024+sin(_Time.y*.74+o.world.x*3)*.009;
                    o.world.xz+=wave*float2(1,.48)*v.texcoord.x;
                    o.tint=v.color.rgb;
                }
                if(_Motes>.5){
                    float phase=o.world.z*.75+o.world.x*.83;
                    o.world.xyz+=float3(sin(_Time.y*.54+phase)*.28,cos(_Time.y*.91+phase)*.21,sin(_Time.y*.38+phase)*.13);
                }
                o.clip=UnityWorldToClipPos(o.world);
                o.normal=UnityObjectToWorldNormal(v.normal);
                return o;
            }
            // A shared sun model keeps the sample independent of project quality and light settings.
            float4 frag(Varyings i):SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                float3 n=i.normal*rsqrt(max(dot(i.normal,i.normal),.00001));
                float3 view=normalize(_WorldSpaceCameraPos-i.world);
                float3 light=normalize(float3(.47,1,1.16));
                float key=saturate(dot(n,light));
                float sky=.5+.5*n.y;
                float rim=pow(1-saturate(dot(n,view)),3);
                float spec=pow(saturate(dot(n,normalize(light+view))),38);
                float3 shade=lerp(float3(.15,.17,.23),float3(.49,.58,.69),sky);
                float3 c=_Color.rgb*(shade+key*float3(.72,.56,.36));
                c+=spec*.08+rim*float3(.04,.06,.09);
                c*=i.tint;
                if(_Texture>.5){
                    float2 uv=i.world.xz+float2(.15,.7)*i.world.y;
                    float3 grain=tex2D(_Mineral,uv*.39).rgb-.5;
                    c*=1+dot(grain,float3(.14,.12,.06));
                    if(_Leaves>.5){
                        c+=float3(.08,.074,.009)*rim*saturate(n.y+.4);
                        c+=i.tint*float3(.29,.33,.22);
                    }
                    if(_Grain>.01){
                        float stripe=(i.world.x+.42*i.world.y)*115+grain.x*9+grain.y*2;
                        c*=1+_Grain*(.058*sin(stripe)+.027*sin(2.71*stripe)+.16*grain.y);
                    }
                    if(_Tile>.5 && n.y>.95){
                        float2 t=i.world.xz*float2(.89,1.45);
                        t.x+=floor(t.y)*.5;
                        float2 edge=abs(frac(t)-.5);
                        float joint=max(edge.x,edge.y);
                        float variation=frac(dot(floor(t),float2(.713,.537)));
                        c*=.955+.083*variation-.18*smoothstep(.489,.501,joint);
                    }
                }
                c*=.83+.17*saturate(i.world.y*2);
                if(_Receive>.5 && i.world.y<.12 && n.y>.85){
                    float shadow=tex2D(_Shadow,i.world.xz/32+.5).r;
                    c*=lerp(float3(1,1,1),float3(.59,.67,.82),shadow);
                }
                if(_Sea>.5){
                    float2 ripples=tex2D(_Mineral,i.world.xz*float2(.064,.27)+float2(.017,.061)*_Time.y).rg;
                    float waves=sin(i.world.z*6+sin(i.world.x*1.6)+_Time.y+ripples.x*14)+sin(i.world.z*10+i.world.x*.85-_Time.y+ripples.y*11);
                    c=lerp(float3(.018,.36,.41),float3(.15,.50,.67),saturate(length(i.world.xz)*.014));
                    c+=(ripples.x-.5)*.09+smoothstep(1.75,2,waves)*.12;
                    float glint=pow(saturate(dot(normalize(float3(.47,-.45,1.16)),-view)),9);
                    c+=float3(1,.87,.57)*glint*smoothstep(1.45,1.96,waves)*.81;
                    c+=float3(.015,.084,.064)*sin(i.world.x*.5+cos(i.world.z*.43+_Time.y*.23));
                }
                c=lerp(c,float3(.67,.76,.83),smoothstep(28,155,length(i.world.xz))*.85);
                return float4(lerp(c,_Color.rgb,_Glow),1);
            }
            ENDCG
        }
    }
}
