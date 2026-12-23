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
				// Orijinal oyunun derlenmis shader'indan cikarilan formul.
				// Ornek sayisi telefonda akici kalsin diye en fazla 16; bulaniklik mesafesi ayni.
				float n = clamp(_Samples, 2, 16);
				float2 dir = (i.uv - 0.5) * _BlurStrength;
				float4 col = 0;
				float total = 0;
				for (int k = 0; k < 16; k++) {
					if (k < n) {
						float t = k / (n - 1);
						float w = 1 - t * 0.5;
						col += tex2Dlod(_MainTex, float4(i.uv - dir * t, 0, 0)) * w;
						total += w;
					}
				}
				return col / total;
			}
			ENDCG
		}
	}
}
