Shader "Custom/UltimateFlash"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        // [HDR] là chìa khóa! Nó cho phép chọn màu sáng hơn mức (1,1,1)
        [HDR] _FlashColor ("Flash Color (HDR)", Color) = (2,2,2,1) 
        _FlashAmount ("Flash Amount", Range(0,1)) = 0
        [MaterialToggle] PixelSnap ("Pixel snap", Float) = 0
    }

    SubShader
    {
        Tags
        { 
            "Queue"="Transparent" 
            "IgnoreProjector"="True" 
            "RenderType"="Transparent" 
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }

        Cull Off
        Lighting Off
        ZWrite Off
        // Sử dụng chế độ hòa trộn này để hỗ trợ độ sáng cao
        Blend One OneMinusSrcAlpha

        Pass
        {
        CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ PIXELSNAP_ON
            #include "UnityCG.cginc"

            struct appdata_t
            {
                float4 vertex   : POSITION;
                float4 color    : COLOR;
                float2 texcoord : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex   : SV_POSITION;
                fixed4 color    : COLOR;
                float2 texcoord : TEXCOORD0;
            };

            fixed4 _Color;
            // Sử dụng float4 thay vì fixed4 cho HDR để có độ chính xác cao hơn
            float4 _FlashColor; 
            float _FlashAmount;

            v2f vert(appdata_t IN)
            {
                v2f OUT;
                OUT.vertex = UnityObjectToClipPos(IN.vertex);
                OUT.texcoord = IN.texcoord;
                OUT.color = IN.color * _Color;
                #ifdef PIXELSNAP_ON
                OUT.vertex = UnityPixelSnap (OUT.vertex);
                #endif
                return OUT;
            }

            sampler2D _MainTex;

            float4 frag(v2f IN) : SV_Target
            {
                float4 c = tex2D(_MainTex, IN.texcoord) * IN.color;
                
                // KỸ THUẬT FLASH "XỊN":
                // Thay vì thay thế hoàn toàn màu sắc, chúng ta đẩy độ sáng lên cực đại.
                // Khi FlashAmount tăng, màu gốc (c.rgb) sẽ được đẩy dần tới màu HDR siêu sáng (_FlashColor).
                float3 finalRGB = lerp(c.rgb, _FlashColor.rgb, _FlashAmount);

                // Áp dụng lại Alpha của sprite gốc
                c.rgb = finalRGB * c.a;

                // Tối ưu: Không vẽ các pixel trong suốt
                clip(c.a - 0.001);

                return c;
            }
        ENDCG
        }
    }
}