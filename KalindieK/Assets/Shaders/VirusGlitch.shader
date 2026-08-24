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
            "IgnoreProjector"="True"
        }

        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]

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
                float4 color : COLOR;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            float rand(float2 p)
            {
                return frac(
                    sin(dot(p, float2(12.9898, 78.233)))
                    * 43758.5453
                );
            }

            v2f vert(appdata v)
            {
                v2f o;

                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.color = v.color;

                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float2 uv = i.uv;
                float glitch = rand(
                    float2(
                        floor(_Time.y * 20),
                        floor(uv.y * 40)
                    )
                );

                uv.x +=
                    (glitch - 0.5)
                    * 0.12
                    * _Intensity;

                float scan =
                    sin(
                        uv.y * _ScanlineDensity +
                        _Time.y * _ScanlineSpeed
                    );

                scan = scan * 0.5 + 0.5;

                float3 virusColor = _Color.rgb;


                float brightness =
                    lerp(
                        0.4,
                        1.6,
                        scan
                    );

                virusColor *= brightness;


                virusColor *=
                    lerp(
                        0.15,
                        1.5,
                        _Intensity
                    );


                float alpha =
                    lerp(
                        0.0,
                        0.85,
                        _Intensity
                    );

                alpha *= i.color.a;



                fixed4 col;

                col.rgb = virusColor;
                col.a = alpha;

                return col;
            }

            ENDCG
        }
    }
}