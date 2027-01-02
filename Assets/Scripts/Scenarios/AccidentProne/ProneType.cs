using System.Collections.Generic;
using UnityEngine;

namespace Prone
{
    /// <summary>How Accident Prone writes and draws on the screen: by hand, in white, with a soft dark edge.</summary>
    public static class ProneType
    {
        static readonly Dictionary<int, GUIStyle> styles = new Dictionary<int, GUIStyle>();
        static readonly Vector2[] round = { new Vector2(-1f, 0f), new Vector2(1f, 0f), new Vector2(0f, -1f), new Vector2(0f, 1.6f), new Vector2(0f, 3.2f) };
        static Font font;

        static GUIStyle Style(int size)
        {
            if (font == null) { font = Resources.Load<Font>("Fonts/GochiHand-Regular"); styles.Clear(); }
            if (styles.TryGetValue(size, out var s)) return s;
            s = new GUIStyle { font = font, fontSize = size, alignment = TextAnchor.MiddleLeft, clipping = TextClipping.Overflow, wordWrap = false, richText = false };
            s.normal.textColor = Color.white;
            return styles[size] = s;
        }

        public static float Wide(string text, int size) => Style(size).CalcSize(new GUIContent(text)).x;

        /// <param name="side">0: it starts at x. 0.5: that is its middle. 1: it ends there.</param>
        /// <param name="y">Halfway down it.</param>
        public static void Write(string text, float x, float y, int size, Color c, float side = 0f)
        {
            if (string.IsNullOrEmpty(text) || c.a <= 0f) return;
            float wide = Wide(text, size), far = Mathf.Max(1.5f, size * 0.03f);
            var r = new Rect(x - wide * side, y - size, wide + 8f, size * 2f);
            var old = GUI.color;
            GUI.color = new Color(0f, 0f, 0f, 0.42f * c.a);
            foreach (var d in round) GUI.Label(new Rect(r.x + d.x * far, r.y + d.y * far, r.width, r.height), text, Style(size));
            GUI.color = c;
            GUI.Label(r, text, Style(size));
            GUI.color = old;
        }

        public static void Picture(Rect r, Texture t, Color c)
        {
            if (t == null) return;
            var old = GUI.color;
            GUI.color = c;
            GUI.DrawTexture(r, t);
            GUI.color = old;
        }

        /// <summary>Everything from here on is turned round a spot. Back() with what it gives, afterwards.</summary>
        public static Matrix4x4 Turn(Vector2 at, float degrees)
        {
            var was = GUI.matrix;
            GUI.matrix = was * Matrix4x4.TRS(at, Quaternion.Euler(0f, 0f, degrees), Vector3.one) * Matrix4x4.TRS(-at, Quaternion.identity, Vector3.one);
            return was;
        }

        public static void Back(Matrix4x4 was) => GUI.matrix = was;
    }
}
