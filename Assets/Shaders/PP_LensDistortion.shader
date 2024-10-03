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
                // fixed4 col = tex2D(_MainTex, i.uv);
                // float __d = distance(float2(0,0.5), float2(0.5, 0.5)); // border to center distance
                // float _d = smoothstep(0, __d, d);   // saturate d
                // float _d = smoothstep(d, 0, 1-_CornerDistortionRate);
                //d = d <= __d ? d : _d;
                // float k = (_K1 * d) / (_K1 * __d);  // map to [0, 1]
                // k = pow(k,4);
                // d = d * distance(float2(0,0), _MainTex_TexelSize.zw);
                // float rad = atan2(_uv.y, _uv.x);
                //float2 new_uv = _uv / k;
                //new_uv.x = _uv.x - sign(_uv.x) * clamp(k.x * _MainTex_TexelSize.x, 0, abs(_uv.x));
                //new_uv.y = _uv.y - sign(_uv.y) * clamp(k.y * _MainTex_TexelSize.y, 0, abs(_uv.y));
                
                //_uv = clamp(_uv/s, -1, 1);
                //_uv = (_uv + 1.0) / 2.0;

                // just invert the colors
                // col.rgb = 0.1f * col.rgb;
                // return fixed4(smoothstep(0, 1, d/2), 0,0,0);
                // return fixed4(_MainTex_TexelSize.x*1000, _MainTex_TexelSize.y*1000,0,0);
                float d = distance(i.uv, float2(0.5, 0.5));
                float2 _uv = i.uv * 2.0 - 1.0;  // map to [-1,1]
                float k = 1 + _K1 * d * d + _K2 * pow(d,4);
                float2 new_uv = _uv / k;
                float2 res_uv = lerp(_uv, new_uv, _DistortionRate);
                res_uv = (res_uv + 1.0) / 2.0;
                fixed4 col = tex2D(_MainTex, res_uv);
                return col;
               
            }
            ENDCG
        }
    }
}
