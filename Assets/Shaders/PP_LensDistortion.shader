Shader "PostProcessing/PP_LensDistortion"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _K1 ("Distortion Param K1", Range(-10.0, 10.0)) = 0
        _K2 ("Distortion Param K2", float) = 0
        _DistortionRate ("Distortion Rate", Range(0.0, 1.0)) = 0
        _CornerDistortionRate ("CornerDistortion Rate", Range(0.0, 1.0)) = 0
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
            float4 _MainTex_TexelSize;
            float _K1;
            float _K2;
            float _DistortionRate;
            float _CornerDistortionRate;

            fixed4 frag (v2f i) : SV_Target
            {
                // distance to screen center
                float d = distance(i.uv, float2(0.5, 0.5));
                // map to [-1,1]
                float2 _uv = i.uv * 2.0 - 1.0;
                // distortion degree
                float k = 1 + _K1 * d * d + _K2 * pow(d,4);
                // map to new uv
                float2 new_uv = _uv / k;
                float2 res_uv = lerp(_uv, new_uv, _DistortionRate);
                // map back to [0,1]
                res_uv = (res_uv + 1.0) / 2.0;
                
                fixed4 col = tex2D(_MainTex, res_uv);
                return col;
               
            }
            ENDCG
        }
    }
}
