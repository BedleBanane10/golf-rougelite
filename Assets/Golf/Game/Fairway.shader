Shader "Golf/Fairway"
{
    Properties
    {
        _Color ("Color", Color) = (1,1,1,1)
        _BallStripes ("Ball Stripes", Float) = 0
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
            fixed4 _Color;
            half _BallStripes;
            struct Varyings
            {
                float4 position : SV_POSITION;
                half light : TEXCOORD0;
                float stripeAxis : TEXCOORD1;
            };
            Varyings vert(appdata_base v)
            {
                Varyings o;
                o.position = UnityObjectToClipPos(v.vertex);
                half3 normal = UnityObjectToWorldNormal(v.normal);
                o.light = 0.68h + 0.32h * saturate(dot(normal, normalize(half3(-0.35, 0.8, -0.5))));
                o.stripeAxis = dot(v.vertex.xyz, float3(0.6, 0.3, 0.7));
                return o;
            }
            fixed4 frag(Varyings i) : SV_Target
            {
                half stripe = step(0.57, frac(i.stripeAxis * 3.0 + 0.5)) * _BallStripes;
                half3 color = lerp(_Color.rgb, half3(0.08, 0.24, 0.48), stripe);
                return fixed4(color * i.light, 1);
            }
            ENDCG
        }
    }
}
