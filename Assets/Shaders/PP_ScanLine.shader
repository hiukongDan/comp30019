Shader "PostProcessing/PP_ScanLine"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _ScanLineTex ("ScanLine Texture", 2D) = "white" {}
        _BlackoutEdgeTex ("Blackout Edge Texture", 2D) = "white" {}
        _StaticNoiseTex ("Static Noise Texture", 2D) = "white" {}
        _StaticNoiseDirMap ("Static Noise Direction Map", 2D) = "white" {}
        _BlackoutDegree ("Blackout Degree", Range(0, 1)) = 0.5
        _ScanLineDegree ("ScanLine Degree", Range(0, 1)) = 0.5
        _StaticNoiseDegree ("Static Noise Degree", Range(0, 1)) = 0.5
        _ScanSpeedVertical ("Scan Speed Vertical", Float) = 1.0
        _ScanSpeedHorizontal ("Scan Speed Horizontal", Float) = 1.0
        _NoiseDirectionStride ("Noise Direction Stride", Range(1, 100)) = 1
        _StaticNoiseFrequency ("Static Noise Frequency", Range(0.0001, 0.1)) = 0.001
    }
    SubShader
    {
        // No culling or depth
        Cull Off ZWrite Off ZTest Always

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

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

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            sampler2D _MainTex;
            sampler2D _ScanLineTex;
            sampler2D _BlackoutEdgeTex;
            sampler2D _StaticNoiseTex;
            sampler2D _StaticNoiseDirMap;
            fixed _BlackoutDegree;
            fixed _ScanLineDegree;
            fixed _StaticNoiseDegree;
            fixed _ScanSpeedVertical;
            fixed _ScanSpeedHorizontal;
            fixed _NoiseDirectionStride;
            fixed _StaticNoiseFrequency;

            float4 _MainTex_TexelSize;

            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 col = tex2D(_MainTex, i.uv);
                // TODO:
                // offset
                fixed2 offset = tex2D(_StaticNoiseDirMap, i.uv);
                offset = offset * 2 - 1;
                offset = _NoiseDirectionStride * offset * _MainTex_TexelSize.xy * sin(_Time.y/_StaticNoiseFrequency);
                // 1. Blackout edge
                fixed4 beCol = tex2D(_BlackoutEdgeTex, i.uv);
                // 2. Bloom

                // 3. Scan line
                float2 scanLineUV = i.uv;
                scanLineUV.x += _MainTex_TexelSize.x * _SinTime.w * _ScanSpeedHorizontal;
                scanLineUV.y += _MainTex_TexelSize.y * _Time.y * _ScanSpeedVertical;
                fixed4 slCol = tex2D(_ScanLineTex, scanLineUV.xy + offset);
                // 4. Static noise 
                fixed4 stCol = tex2D(_StaticNoiseTex, i.uv + offset);

                // 5. Mixed them togethers
                float4 colOut = lerp(col, col*slCol, _ScanLineDegree);
                colOut = lerp(colOut, colOut*beCol, _BlackoutDegree);
                colOut = lerp(colOut, colOut*stCol, _StaticNoiseDegree);
                
                return colOut;
            }
            ENDCG
        }
    }
}
