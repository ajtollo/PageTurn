// A page that rolls around the spine. Works in the Built-in and Universal pipelines.
Shader "PageTurn/PageTurn"
{
    Properties
    {
        _Front ("Page seen from the front", 2D) = "white" {}
        _Back ("Page seen from the back", 2D) = "white" {}
        _Angle ("Angle at the spine", Float) = 0.36
        _Curl ("Curl along the page", Float) = -0.72
        _Lift ("Lifted corner", Range(0,0.3)) = 0
        _Size ("Page width and height", Vector) = (1,1.3,0,0)
        [Enum(Paper,0,Glossy,1,Parchment,2,Comic,3,Night,4)] _Paper ("Paper", Float) = 0
        [Toggle] _Cover ("Draw as the cover", Float) = 0
        _CoverColor ("Cover colour", Color) = (0.55,0.16,0.2,1)
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        Cull Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"
            sampler2D _Front, _Back; float _Angle, _Curl, _Lift, _Paper, _Cover; float4 _Size; half4 _CoverColor;
            struct V { float4 pos : SV_POSITION; float2 s : TEXCOORD0; float3 n : TEXCOORD1; };
            float Hash(float2 p) { p = frac(p * float2(123.34, 456.21)); p += dot(p, p + 45.32); return frac(p.x * p.y); }
            float Noise(float2 p) { float2 i = floor(p), f = frac(p); f = f * f * (3 - 2 * f); return lerp(lerp(Hash(i), Hash(i + float2(1,0)), f.x), lerp(Hash(i + float2(0,1)), Hash(i + 1), f.x), f.y); }
            V vert(float4 p : POSITION)
            {
                V o; o.s = p.xy;
                if (_Cover > 0.5) { float x = p.x * 2 - 1; o.n = UnityObjectToWorldNormal(float3(0, 0, -1)); o.pos = UnityObjectToClipPos(float3(x * (_Size.x + 0.05), p.y * (_Size.y + 0.10), 0)); return o; }
                // The angle changes steadily along the page, which has an exact solution.
                float s = p.x * _Size.x, up = saturate(p.x * 0.6 + (0.5 - p.y) * 0.6 - 0.45); float k = abs(_Curl) < 1e-3 ? 1e-3 : _Curl, a = _Angle + k * p.x + _Lift * up * 6;
                float2 xz = float2(sin(_Angle + k * p.x) - sin(_Angle), cos(_Angle + k * p.x) - cos(_Angle)) / k * _Size.x; float3 n = float3(-sin(a), 0, -cos(a));
                o.n = UnityObjectToWorldNormal(n); o.pos = UnityObjectToClipPos(float3(xz.x - _Lift * up * up * 0.5, p.y * _Size.y, xz.y - _Lift * up * 1.6)); return o;
            }
            half4 frag(V i, fixed face : VFACE) : SV_Target
            {
                if (_Cover > 0.5) { float2 c = i.s * float2(2 * _Size.x, _Size.y); return half4(_CoverColor.rgb * (0.85 + 0.2 * Noise(c * 60)), 1); }
                bool front = face > 0; float2 uv = float2(front ? i.s.x : 1 - i.s.x, i.s.y + 0.5), q = float2(uv.x * _Size.x + (front ? 0 : 7), uv.y * _Size.y); half3 col = front ? tex2D(_Front, uv).rgb : tex2D(_Back, uv).rgb;
                float3 n = normalize(i.n) * (front ? 1 : -1), eye = normalize(mul((float3x3)UNITY_MATRIX_V, n)); float light = saturate(dot(eye, normalize(float3(-0.45, 0.45, 0.77)))), shine = 0; half g = dot(col, half3(0.3, 0.55, 0.15));
                if (_Paper < 0.5) col *= 0.94 + 0.08 * Noise(q * float2(140, 38)) + 0.03 * Noise(q * 9);
                else if (_Paper < 1.5) shine = pow(saturate(dot(eye, normalize(float3(-0.30, 0.10, 0.95)))), 60) * 0.35;
                else if (_Paper < 2.5) { float e = min(min(uv.x, 1 - uv.x) * _Size.x, min(uv.y, 1 - uv.y) * _Size.y), old = Noise(q * 5) * 0.55 + Noise(q * 17) * 0.3; col = lerp(g.xxx, col, 0.45) * lerp(half3(0.80, 0.60, 0.36), half3(1, 0.90, 0.68), smoothstep(-0.05, 0.25, e + old * 0.16 - 0.05)); col *= 0.85 + 0.2 * Noise(q * float2(70, 110)); }
                else if (_Paper < 3.5) { float2 d = q * 62; d = float2(d.x + d.y, d.x - d.y) * 0.7071; float2 f = frac(d) - 0.5; float dotr = 0.62 * sqrt(saturate(1 - sqrt(g))), a = saturate((dotr - length(f)) / max(fwidth(d.x), 1e-4) + 0.5); half3 flat3 = floor(sqrt(col) * 4.5 + 0.5) / 4.5; flat3 *= flat3; col = lerp(saturate(flat3 * 1.25 + 0.05), flat3 * 0.5, a * 0.75); }
                else { col = lerp(half3(0.010, 0.014, 0.05), half3(0.50, 0.85, 1), pow(sqrt(g), 1.7) * 0.85) + col * 0.12; }
                col *= 0.70 + 0.38 * light; col *= lerp(0.55, 1, smoothstep(0, 0.16, i.s.x)); return half4(col + shine, 1);
            }
            ENDCG
        }
    }
}
