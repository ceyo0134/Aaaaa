Shader "CustomEffects/ZoomBlur" {
	Properties {
		_MainTex ("Texture", 2D) = "white" {}
		_BlurStrength ("Blur Strength", Range(0, 0.1)) = 0.03
		_Samples ("Samples", Float) = 10
	}
	SubShader {
		Cull Off ZWrite Off ZTest Always
		Pass {
			CGPROGRAM
			#pragma vertex vert_img
			#pragma fragment frag
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			float _BlurStrength;
			float _Samples;
			fixed4 frag(v2f_img i) : SV_Target {
				float2 dir = i.uv - 0.5;
				int n = (int)clamp(_Samples, 1, 30);
				float4 col = 0;
				for (int k = 0; k < 30; k++) {
					if (k < n) col += tex2Dlod(_MainTex, float4(i.uv - dir * _BlurStrength * k, 0, 0));
				}
				return col / n;
			}
			ENDCG
		}
	}
}
