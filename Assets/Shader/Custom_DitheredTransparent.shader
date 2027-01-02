Shader "Custom/DitheredTransparent" {
	Properties {
		_Color ("Color & Alpha", Color) = (1,1,1,1)
		_MainTex ("Texture", 2D) = "white" {}
		_PixelScale ("Dither Pixel Scale", Range(1, 16)) = 1
	}
	SubShader {
		Tags { "Queue"="AlphaTest" "RenderType"="Opaque" }
		LOD 100
		Pass {
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"
			struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float4 screen : TEXCOORD1; };
			sampler2D _MainTex;
			float4 _MainTex_ST;
			fixed4 _Color;
			float _PixelScale;
			v2f vert(appdata_base v) { v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.uv = TRANSFORM_TEX(v.texcoord, _MainTex); o.screen = ComputeScreenPos(o.pos); return o; }
			float bayer2(float2 a) { a = fmod(floor(a), 2.0); return frac(a.x * 0.5 + a.y * a.y * 0.75); }
			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 c = tex2D(_MainTex, i.uv) * _Color;
				float2 p = floor(i.screen.xy / i.screen.w * _ScreenParams.xy / max(_PixelScale, 1.0));
				float limit = bayer2(floor(p * 0.5)) * 0.25 + bayer2(p) + 0.03125;
				clip(c.a - limit);
				return fixed4(c.rgb, 1);
			}
			ENDCG
		}
	}
}
