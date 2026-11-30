// The floor grid behind the model: drawn on a large flat quad, with no texture.
// 1. Minor lines every cell, major lines every N cells, and two darker axis lines through the quad's centre.
// 2. Line widths are in screen pixels, so lines stay sharp and the same thickness at any zoom.
// 3. Minor lines fade out where cells get too small on screen, so far-away lines don't shimmer.
// 4. Far from the camera, everything fades into the horizon colour, so the floor has no hard edge.
// The grid's origin is the quad's own position: put the quad under the model's centre.
// It is always drawn behind everything (like wallpaper), so a rotated model never goes "through" the floor.
Shader "Viewer/Grid"
{
    Properties
    {
        _FloorColor ("Floor colour", Color) = (0.910, 0.925, 0.949, 1)
        _MinorColor ("Minor line colour", Color) = (0.835, 0.855, 0.886, 1)
        _MajorColor ("Major line colour", Color) = (0.737, 0.765, 0.804, 1)
        _AxisColor ("Axis line colour", Color) = (0.690, 0.718, 0.761, 1)
        _HorizonColor ("Horizon colour (fade)", Color) = (0.933, 0.949, 0.969, 1)

        _CellSize ("Cell size (world units)", Float) = 0.4
        _MajorEvery ("Major line every N cells", Float) = 10

        _MinorWidth ("Minor line width (pixels)", Float) = 1
        _MajorWidth ("Major line width (pixels)", Float) = 1.5
        _AxisWidth ("Axis line width (pixels)", Float) = 2

        _FadeStart ("Fade starts at distance", Float) = 30
        _FadeEnd ("Fully faded at distance", Float) = 150
    }

    SubShader
    {
        // Background queue: drawn first, before the model and the measure overlays.
        Tags { "RenderType" = "Opaque" "Queue" = "Background" }

        Pass
        {
            Cull Off      // visible from below too, in case the camera ever goes under the floor
            ZWrite Off    // writes no depth: the model is never hidden by the floor
            ZTest Always  // ignores depth: always painted, even where it is "behind" something

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            fixed4 _FloorColor;
            fixed4 _MinorColor;
            fixed4 _MajorColor;
            fixed4 _AxisColor;
            fixed4 _HorizonColor;
            float _CellSize;
            float _MajorEvery;
            float _MinorWidth;
            float _MajorWidth;
            float _AxisWidth;
            float _FadeStart;
            float _FadeEnd;

            struct appdata
            {
                float4 vertex : POSITION;
            };

            struct v2f
            {
                float4 position : SV_POSITION;
                float3 worldPosition : TEXCOORD0;
            };

            v2f vert(appdata input)
            {
                v2f output;
                output.position = UnityObjectToClipPos(input.vertex);
                output.worldPosition = mul(unity_ObjectToWorld, input.vertex).xyz;
                return output;
            }

            // How much of a line covers this pixel (0 = none, 1 = fully), for lines at every whole number of 'coord'.
            // fwidth = how much 'coord' changes from one pixel to the next, so dividing by it turns
            // "distance to the nearest line" into pixels. That is what keeps the width in pixels at any zoom.
            float GridLine(float2 coord, float widthPixels)
            {
                float2 pixelsPerUnit = fwidth(coord);
                float2 distanceToLine = abs(frac(coord - 0.5) - 0.5) / pixelsPerUnit;
                float nearest = min(distanceToLine.x, distanceToLine.y);
                // Full inside the line, a one-pixel soft edge outside it (anti-aliasing).
                return 1.0 - saturate(nearest - widthPixels * 0.5 + 0.5);
            }

            // Same idea, but only for the two lines through the origin (x = 0 and z = 0).
            float AxisLine(float2 coord, float widthPixels)
            {
                float2 pixelsPerUnit = fwidth(coord);
                float2 distanceToLine = abs(coord) / pixelsPerUnit;
                float nearest = min(distanceToLine.x, distanceToLine.y);
                return 1.0 - saturate(nearest - widthPixels * 0.5 + 0.5);
            }

            fixed4 frag(v2f input) : SV_Target
            {
                // The grid's origin is the quad's position, so moving the quad moves the grid's centre.
                float3 quadCentre = mul(unity_ObjectToWorld, float4(0, 0, 0, 1)).xyz;
                float2 floorPosition = input.worldPosition.xz - quadCentre.xz;

                float2 cellCoord = floorPosition / _CellSize;
                float2 majorCoord = cellCoord / _MajorEvery;

                float minor = GridLine(cellCoord, _MinorWidth);
                float major = GridLine(majorCoord, _MajorWidth);
                float axis = AxisLine(floorPosition, _AxisWidth);

                // When a cell is smaller than about 6 pixels on screen, minor lines would blur into stripes:
                // fade them out between 8 and 4 pixels per cell.
                float2 cellsPerPixel = fwidth(cellCoord);
                float pixelsPerCell = 1.0 / max(cellsPerPixel.x, cellsPerPixel.y);
                minor = minor * saturate((pixelsPerCell - 4.0) / 4.0);

                // Paint in order: floor, then minor, major and axis lines on top.
                fixed4 colour = _FloorColor;
                colour = lerp(colour, _MinorColor, minor);
                colour = lerp(colour, _MajorColor, major);
                colour = lerp(colour, _AxisColor, axis);

                // Far from the camera, blend into the horizon colour.
                float distanceToCamera = distance(input.worldPosition, _WorldSpaceCameraPos);
                float fade = saturate((distanceToCamera - _FadeStart) / (_FadeEnd - _FadeStart));
                colour = lerp(colour, _HorizonColor, fade);

                colour.a = 1;
                return colour;
            }
            ENDCG
        }
    }
}