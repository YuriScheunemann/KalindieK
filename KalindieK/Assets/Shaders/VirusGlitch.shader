Shader "Custom/VirusGlitch"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Intensity ("Intensity", Range(0,1)) = 0
        _EdgeStrength ("Edge Strength", Range(0,5)) = 2
        _ScanlineSpeed ("Scan Speed", Float) = 5
        _ScanlineDensity ("Scan Density", Float) = 200
        _Color ("Tint", Color) = (0,1,0,1)
    }

    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float _Intensity;
            float _EdgeStrength;
            float _ScanlineSpeed;
            float _ScanlineDensity;
            float4 _Color;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            float rand(float2 co)
            {
                return frac(sin(dot(co.xy, float2(12.9898,78.233))) * 43758.5453);
            }

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float2 uv = i.uv;

                // DISTÂNCIA DAS BORDAS
                float edge = distance(uv, float2(0.5, 0.5)) * 2;
                edge = pow(edge, _EdgeStrength);

                // INTENSIDADE FINAL (começa pelas bordas)
                float finalIntensity = _Intensity * edge;

                // GLITCH
                float glitch = rand(float2(_Time.y, uv.y)) * finalIntensity;
                uv.x += glitch;

                fixed4 col = tex2D(_MainTex, uv);

                // SCANLINES
                float scan = sin(uv.y * _ScanlineDensity + _Time.y * _ScanlineSpeed);
                scan = step(0.5, scan) * finalIntensity * 0.2;
                col.rgb -= scan;

                // TINT
                col.rgb *= lerp(1, _Color.rgb, finalIntensity);

                col.a *= finalIntensity;

                return col;
            }
            ENDCG
        }
    }
}
