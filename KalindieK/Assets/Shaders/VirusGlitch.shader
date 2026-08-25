Shader "Custom/VirusGlitch"
{
    Properties
    {
        _Intensity ("Glitch Intensity", Range(0,1)) = 1
        _Color ("Virus Color", Color) = (1,0.1,0,1)
        _ScanlineSpeed ("Scan Speed", Float) = 10
        _ScanlineDensity ("Scan Density", Float) = 200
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

            // ==========================================
            // RANDOM
            // ==========================================

            float rand(float2 p)
            {
                return frac(
                    sin(
                        dot(
                            p,
                            float2(12.9898, 78.233)
                        )
                    )
                    * 43758.5453
                );
            }

            // ==========================================
            // VERTEX
            // ==========================================

            v2f vert(appdata v)
            {
                v2f o;

                o.vertex = UnityObjectToClipPos(v.vertex);

                o.uv = v.uv;

                o.color = v.color;

                return o;
            }

            // ==========================================
            // FRAGMENT
            // ==========================================

            fixed4 frag(v2f i) : SV_Target
            {
                float2 uv = i.uv;

                // ======================================
                // GLITCH HORIZONTAL
                // ======================================

                float glitch = rand(
                    float2(
                        floor(_Time.y * 20.0),
                        floor(uv.y * 40.0)
                    )
                );

                uv.x +=
                    (glitch - 0.5)
                    * 0.12
                    * _Intensity;


                // ======================================
                // SCANLINES
                // ======================================

                float scan = sin(
                    uv.y * _ScanlineDensity
                    +
                    _Time.y * _ScanlineSpeed
                );

                scan = scan * 0.5 + 0.5;


                // ======================================
                // BRILHO DAS SCANLINES
                // ======================================

                float brightness = lerp(
                    0.4,
                    1.6,
                    scan
                );


                // ======================================
                // COR DO VÍRUS
                // ======================================

                float3 virusColor = _Color.rgb;

                virusColor *= brightness;


                // ======================================
                // INTENSIDADE DO EFEITO
                // ======================================

                virusColor *= _Intensity;


                // ======================================
                // ALPHA
                //
                // IMPORTANTE:
                // O Alpha agora vem do Image/Overlay.
                // O script controla VirusOverlay.color.a
                // ======================================

                float alpha = i.color.a;


                // ======================================
                // RESULTADO
                // ======================================

                fixed4 col;

                col.rgb = virusColor;

                col.a = alpha;

                return col;
            }

            ENDCG
        }
    }
}
