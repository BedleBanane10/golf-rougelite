Shader "Golf/Fairway"
{
    Properties { _Color ("Color", Color) = (1,1,1,1) }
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
            struct Varyings { float4 position : SV_POSITION; half light : TEXCOORD0; };
            Varyings vert(appdata_base v)
            {
                Varyings o;
                o.position = UnityObjectToClipPos(v.vertex);
                half3 normal = UnityObjectToWorldNormal(v.normal);
                o.light = 0.68h + 0.32h * saturate(dot(normal, normalize(half3(-0.35, 0.8, -0.5))));
                return o;
            }
            fixed4 frag(Varyings i) : SV_Target { return fixed4(_Color.rgb * i.light, 1); }
            ENDCG
        }
    }
}
