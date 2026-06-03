Shader "Custom/VirusGlitch"
{
    Properties
    {
        _Intensity ("Intensity", Range(0,1)) = 0
        _Color ("Virus Color", Color) = (0,1,0,1)
        _ScanlineSpeed ("Scan Speed", Float) = 10
        _ScanlineDensity ("Scan Density", Float) = 300
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "RenderType"="Transparent"
        }

        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass
        {
            CGPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            float _Intensity;
            float4 _Color;
            float _ScanlineSpeed;
            float _ScanlineDensity;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            float rand(float2 p)
            {
                return frac(sin(dot(p,float2(12.9898,78.233))) * 43758.5453);
            }

            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float2 uv = i.uv;

                // glitch horizontal
                float glitch = rand(float2(_Time.y, floor(uv.y * 40)));
                uv.x += (glitch - 0.5) * 0.08 * _Intensity;

                // scanlines
                float scan =
                    sin(uv.y * _ScanlineDensity +
                        _Time.y * _ScanlineSpeed);

                scan = (scan * 0.5 + 0.5);

                fixed4 col;

                col.rgb = _Color.rgb;

                // brilho variável
                col.rgb *= lerp(0.7, 1.3, scan);

                // alpha baseado na infecção
                col.a = _Intensity * 0.7;

                return col;
            }

            ENDCG
        }
    }
}