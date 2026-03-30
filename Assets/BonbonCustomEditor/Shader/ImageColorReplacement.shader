Shader "BBCustom/ImageColorReplacement"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        
        // Color replacement properties
        [MaterialToggle(CHANGECOLOR_ON)] _EnableColorChange("Enable Color Change", Float) = 0
        _ColorChangeTolerance("Color Tolerance", Range(0,1)) = 0.1
        _ColorChangeTarget("Selected Color", Color) = (1,0,0,1)
        [HDR] _ColorChangeNewCol("Replacement Color", Color) = (0,1,0,1)
        _ColorSensitivity("Color Sensitivity", Range(0.1,2.0)) = 1.0
        _ColorMatchPrecision("Color Match Precision", Range(0,1)) = 0.5

        [Space]
        [MaterialToggle(CHANGECOLOR2_ON)] _EnableColorChange2("Enable Color Change 2", Float) = 0
        _ColorChangeTolerance2("Color Tolerance 2", Range(0,1)) = 0.1
        _ColorChangeTarget2("Selected Color 2", Color) = (0,1,0,1)
        [HDR] _ColorChangeNewCol2("Replacement Color 2", Color) = (1,0,1,1)

        [Space]
        [MaterialToggle(CHANGECOLOR3_ON)] _EnableColorChange3("Enable Color Change 3", Float) = 0
        _ColorChangeTolerance3("Color Tolerance 3", Range(0,1)) = 0.1
        _ColorChangeTarget3("Selected Color 3", Color) = (0,0,1,1)
        [HDR] _ColorChangeNewCol3("Replacement Color 3", Color) = (1,1,0,1)
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }
        LOD 100
        
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma shader_feature CHANGECOLOR_ON
            #pragma shader_feature CHANGECOLOR2_ON
            #pragma shader_feature CHANGECOLOR3_ON
            // make fog work
            #pragma multi_compile_fog

            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;

            #if CHANGECOLOR_ON
            half4 _ColorChangeNewCol, _ColorChangeTarget;
            half _ColorChangeTolerance, _ColorSensitivity, _ColorMatchPrecision;
            #endif
            #if CHANGECOLOR2_ON
            half4 _ColorChangeNewCol2, _ColorChangeTarget2;
            half _ColorChangeTolerance2;
            #endif
            #if CHANGECOLOR3_ON
            half4 _ColorChangeNewCol3, _ColorChangeTarget3;
            half _ColorChangeTolerance3;
            #endif

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                UNITY_FOG_COORDS(1)
                float4 vertex : SV_POSITION;
                float4 color : COLOR;
            };

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.color = v.color;
                UNITY_TRANSFER_FOG(o,o.vertex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // sample the texture
                fixed4 col = tex2D(_MainTex, i.uv) * i.color;

                #if CHANGECOLOR_ON
                // Skip fully transparent pixels
                if (col.a < 0.001) {
                    UNITY_APPLY_FOG(i.fogCoord, col);
                    return col;
                }

                // Get the actual color
                float3 sourceColor = col.rgb;

                // Clamp sourceColor to prevent oversaturation
                sourceColor = saturate(sourceColor);

                // Calculate color distance with multiple methods for better accuracy
                float3 colorDiff = abs(sourceColor - _ColorChangeTarget.rgb);

                // Use both Euclidean and Manhattan distance for better matching
                float euclideanDistance = length(colorDiff);
                float manhattanDistance = (colorDiff.r + colorDiff.g + colorDiff.b) / 3.0;

                // Combine both distances with sensitivity
                float colorDistance = lerp(euclideanDistance, manhattanDistance, _ColorMatchPrecision) * _ColorSensitivity;

                // Calculate blend factor with smoother transition
                float blendFactor = 1.0 - smoothstep(0.0, _ColorChangeTolerance, colorDistance);
                blendFactor = smoothstep(0.0, 1.0, blendFactor); // Double smoothing for better transition

                // Apply color replacement
                float3 replacedColor = lerp(sourceColor, _ColorChangeNewCol.rgb, blendFactor);

                // Apply second color replacement
                #if CHANGECOLOR2_ON
                colorDiff = abs(replacedColor - _ColorChangeTarget2.rgb);
                euclideanDistance = length(colorDiff);
                manhattanDistance = (colorDiff.r + colorDiff.g + colorDiff.b) / 3.0;
                colorDistance = lerp(euclideanDistance, manhattanDistance, _ColorMatchPrecision) * _ColorSensitivity;
                blendFactor = 1.0 - smoothstep(0.0, _ColorChangeTolerance2, colorDistance);
                blendFactor = smoothstep(0.0, 1.0, blendFactor);
                replacedColor = lerp(replacedColor, _ColorChangeNewCol2.rgb, blendFactor);
                #endif

                // Apply third color replacement
                #if CHANGECOLOR3_ON
                colorDiff = abs(replacedColor - _ColorChangeTarget3.rgb);
                euclideanDistance = length(colorDiff);
                manhattanDistance = (colorDiff.r + colorDiff.g + colorDiff.b) / 3.0;
                colorDistance = lerp(euclideanDistance, manhattanDistance, _ColorMatchPrecision) * _ColorSensitivity;
                blendFactor = 1.0 - smoothstep(0.0, _ColorChangeTolerance3, colorDistance);
                blendFactor = smoothstep(0.0, 1.0, blendFactor);
                replacedColor = lerp(replacedColor, _ColorChangeNewCol3.rgb, blendFactor);
                #endif

                // Apply the replaced color
                col.rgb = replacedColor;
                #endif

                // apply fog
                UNITY_APPLY_FOG(i.fogCoord, col);
                return col;
            }
            ENDCG
        }
    }
}
