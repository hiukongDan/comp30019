Shader "PostProcessing/PP_ScanLine"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _ScanLineTex ("ScanLine Texture", 2D) = "white" {}
        _CRTBlackEdgeTex ("CRT Black Edge Texture", 2D) = "white" {}
        _ScanSpeedVertical ("Scan Speed Vertical", Float) = 1.0
        _ScanSpeedHorizontal ("Scan Speed Horizontal", Float) = 1.0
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
            sampler2D _CRTBlackEdgeTex;
            float _ScanSpeedVertical;
            float _ScanSpeedHorizontal;

            float4 _MainTex_TexelSize;

            fixed4 frag (v2f i) : SV_Target
            {
                // TODO:
                // 1. Blackout edge
                // 2. Bloom
                // 3. Scan line
                // 4. Jumpy noise
                fixed4 col = tex2D(_MainTex, i.uv);
                float2 scanLineUV = i.uv;
                scanLineUV.x += _MainTex_TexelSize.x * _SinTime.w * _ScanSpeedHorizontal;
                scanLineUV.y += _MainTex_TexelSize.y * _Time.y * _ScanSpeedVertical;
                fixed4 scanLine = tex2D(_ScanLineTex, scanLineUV.xy);
                float4 colOut = lerp(col, col*scanLine, 0.5);
                // TODO:
                // 1. Bloom
                // 2. 
                
                return colOut;
            }
            ENDCG
        }
    }
}
