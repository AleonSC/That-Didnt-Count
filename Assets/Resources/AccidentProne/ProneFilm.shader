// What you see in Accident Prone. Everything is a picture already (Art/AccidentProne/render.py took them): the room all round you, your hands at work with your
// head down, and the room as Death sees it. This turns your head, dims the light and puts a little grain on it.
Shader "Arena/Prone Film"
{
    Properties
    {
        _MainTex ("Picture", 2D) = "black" {}
        _Room ("Room", 2D) = "black" {}
        _Flat ("Head down, or from above", 2D) = "black" {}
        _Flat2 ("Head down, next", 2D) = "black" {}
        _Eye ("Yaw, pitch, half the width at 1 m, width over height", Vector) = (0, 0, 0.75, 1.78)
        _Area ("Half the room's width, its bottom and its height in degrees, roll", Vector) = (100, -58, 96, 0)
        _Look ("Flat instead of the room, blur, rush, next flat one", Vector) = (0, 0, 0, 0)
        _Lie ("Zoom, shift, cold, fear", Vector) = (1, 0, 0, 0)
        _Light ("Lamp, all of it, white, size of the grain", Vector) = (1, 1, 0, 900)
        _Dust ("Place of the grain", Vector) = (0, 0, 0, 0)
    }
    CGINCLUDE
    #include "UnityCG.cginc"
    sampler2D _MainTex, _Room, _Flat, _Flat2;
    float4 _MainTex_TexelSize, _Eye, _Area, _Look, _Lie, _Light, _Dust;

    float3 Lin(float3 c) { return pow(max(c, 0.0), 2.2); }
    #define GET(t, at) tex2Dlod(t, float4(at, 0.0, 0.0)).rgb

    // The room, in this direction. Where the picture of it ends it gets dark
    float3 Up(float2 p)
    {
        float3 d = normalize(float3(p.x * _Eye.z, 1.0, p.y * _Eye.z / _Eye.w));
        float c = cos(_Area.w), s = sin(_Area.w);
        d.xz = float2(d.x * c - d.z * s, d.x * s + d.z * c);
        c = cos(_Eye.y); s = sin(_Eye.y);
        d.yz = float2(d.y * c - d.z * s, d.y * s + d.z * c);
        float2 at = degrees(float2(atan2(d.x, d.y) + _Eye.x, asin(d.z)));
        at = float2(at.x / _Area.x, (at.y - _Area.y) / _Area.z);
        float edge = smoothstep(1.06, 0.97, abs(at.x)) * smoothstep(-0.06, 0.03, at.y) * smoothstep(1.06, 0.97, at.y);
        return Lin(GET(_Room, clamp(float2(at.x * 0.5 + 0.5, at.y), 0.001, 0.999))) * edge;
    }

    // A flat one, as large as it fits
    float3 Down(float2 p)
    {
        float wide = _Eye.w / 1.7778;
        p = wide > 1.0 ? float2(p.x, p.y / wide) : float2(p.x * wide, p.y);
        p = p / _Lie.x + float2(0.0, _Lie.y);
        p = clamp(p * 0.5 + 0.5, 0.001, 0.999);
        return Lin(lerp(GET(_Flat, p), GET(_Flat2, p), _Look.w));
    }

    float Dust(float2 p) { p = frac(p * float2(123.34, 456.21)); p += dot(p, p + 45.32); return frac(p.x * p.y); }

    float4 Film(v2f_img i) : SV_Target
    {
        float2 p = i.uv * 2.0 - 1.0, grain = floor(i.uv * _Light.w * float2(_Eye.w, 1.0)) + _Dust.x;
        float3 c = 0.0;
        float many = _Look.y > 0.001 || _Look.z > 0.001 ? 9.0 : 1.0, more = many > 1.0 ? Dust(grain + 31.0) - 0.5 : 0.0; // or it would be nine pictures
        for (int n = 0; n < 9; n++)
        {
            if (n >= many) break;
            float k = (n + more - (many - 1.0) * 0.5) / 9.0;
            float2 q = p * (1.0 + k * _Look.z) + float2(0.0, k * _Look.y);
            if (_Look.x < 1.0) c += Up(q) * (1.0 - _Look.x);
            if (_Look.x > 0.0) c += Down(q) * _Look.x;
        }
        c /= many;
        float e = dot(p * float2(0.5, 0.45), p * float2(0.5, 0.45));
        c *= 1.0 - e * (0.95 + _Lie.w);
        c = lerp(c, dot(c, float3(0.3, 0.59, 0.11)) * float3(0.72, 0.95, 1.22), _Lie.z) * _Light.x;
        c = pow(max(c, 0.0), 1.0 / 2.2);
        c += (Dust(grain) - 0.5) * 0.045;
        c = saturate(lerp(c * _Light.y, float3(0.93, 0.96, 1.0), _Light.z));
        #ifndef UNITY_COLORSPACE_GAMMA
        c = GammaToLinearSpace(c);
        #endif
        return float4(c, 1.0);
    }
    ENDCG
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        Pass { CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert_img
            #pragma fragment Film
            ENDCG }
    }
}
