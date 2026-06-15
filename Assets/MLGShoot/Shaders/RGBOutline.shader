Shader "Custom/SpriteRGBOutline"
{
    Properties
    {
        _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _OutlineWidth ("Outline Width", Float) = 3
        _RGBAnimationSpeed ("RGB Speed", Float) = 20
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
        Blend One OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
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
            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            float _OutlineWidth;
            float _RGBAnimationSpeed;

            v2f vert(appdata_t IN)
            {
                v2f OUT;
                OUT.vertex = UnityObjectToClipPos(IN.vertex);
                OUT.texcoord = IN.texcoord;
                OUT.color = IN.color * _Color;
                return OUT;
            }

            fixed4 frag(v2f IN) : SV_Target
            {
                fixed4 c = tex2D(_MainTex, IN.texcoord);
                
                // Outline logic (Inner outline to prevent MeshType bounds issues)
                float2 texel = _MainTex_TexelSize.xy * _OutlineWidth;
                
                float alpha_min = c.a;
                alpha_min = min(alpha_min, tex2D(_MainTex, IN.texcoord + float2(texel.x, 0)).a);
                alpha_min = min(alpha_min, tex2D(_MainTex, IN.texcoord - float2(texel.x, 0)).a);
                alpha_min = min(alpha_min, tex2D(_MainTex, IN.texcoord + float2(0, texel.y)).a);
                alpha_min = min(alpha_min, tex2D(_MainTex, IN.texcoord - float2(0, texel.y)).a);
                
                alpha_min = min(alpha_min, tex2D(_MainTex, IN.texcoord + float2(texel.x, texel.y)).a);
                alpha_min = min(alpha_min, tex2D(_MainTex, IN.texcoord - float2(texel.x, texel.y)).a);
                alpha_min = min(alpha_min, tex2D(_MainTex, IN.texcoord + float2(-texel.x, texel.y)).a);
                alpha_min = min(alpha_min, tex2D(_MainTex, IN.texcoord - float2(-texel.x, -texel.y)).a);
                
                // If it's an opaque pixel near a transparent one (inner edge)
                if (c.a > 0.5 && alpha_min < 0.5)
                {
                    // Calculate RGB over time
                    float t = _Time.y * _RGBAnimationSpeed;
                    fixed4 rgbColor = fixed4(
                        sin(t) * 0.5 + 0.5, 
                        sin(t + 2.094) * 0.5 + 0.5, 
                        sin(t + 4.188) * 0.5 + 0.5, 
                        1.0
                    );
                    
                    // Premultiply alpha for the outline
                    return rgbColor * c.a * IN.color.a;
                }

                c.rgb *= c.a; // Premultiply alpha for the actual sprite
                return c * IN.color;
            }
            ENDCG
        }
    }
}
