// Draws a flat colour on top of everything (ignores depth), so measurement lines and dots
// that lie on the model's surface are never hidden or flickering inside it.
Shader "Viewer/AlwaysOnTop"
{
    Properties
    {
        _Color ("Color", Color) = (0.48, 0.08, 0.2, 1)
    }

    SubShader
    {
        // Drawn after everything else.
        Tags { "Queue" = "Overlay" "RenderType" = "Transparent" "IgnoreProjector" = "True" }

        Pass
        {
            ZTest Always      // ignore what's in front: always visible
            ZWrite Off        // don't hide anything drawn later
            Cull Off          // visible from both sides
            Blend SrcAlpha OneMinusSrcAlpha

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            fixed4 _Color;

            struct appdata
            {
                float4 vertex : POSITION;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                return _Color;
            }
            ENDCG
        }
    }
}
