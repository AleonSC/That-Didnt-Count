// Puts the rooms of Accident Prone together: first the room with nothing in it, and then a piece of it for each thing that is there. A piece says what the
// thing does to the picture behind it: how much of that is left (its lower half), and what comes on top (its upper half). See Art/AccidentProne/pack.py.
Shader "Arena/Prone Piece"
{
    Properties
    {
        _MainTex ("Picture", 2D) = "black" {}
        _Box ("Where it goes", Vector) = (0, 0, 1, 1)
        _Half ("Height of a half, where the upper one starts, how much of it is there", Vector) = (0.5, 0.5, 1, 0)
    }
    CGINCLUDE
    #include "UnityCG.cginc"
    sampler2D _MainTex;
    float4 _MainTex_TexelSize, _Box, _Half;

    float4 All(v2f_img i) : SV_Target { return float4(tex2D(_MainTex, i.uv).rgb, 0.0); }
    float4 Piece(v2f_img i) : SV_Target
    {
        float2 q = (i.uv - _Box.xy) / _Box.zw, in1 = step(0.0, q) * step(q, 1.0);
        float on = in1.x * in1.y * _Half.z;
        q = saturate(q);
        float3 top = tex2Dlod(_MainTex, float4(q.x, _Half.y + q.y * _Half.x, 0.0, 0.0)).rgb;
        float left = tex2Dlod(_MainTex, float4(q.x, q.y * _Half.x, 0.0, 0.0)).r;
        return float4(top * on, 1.0 - on + on * left);
    }
    ENDCG
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        Pass { Blend One Zero
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert_img
            #pragma fragment All
            ENDCG }
        Pass { Blend One SrcAlpha
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert_img
            #pragma fragment Piece
            ENDCG }
    }
}
