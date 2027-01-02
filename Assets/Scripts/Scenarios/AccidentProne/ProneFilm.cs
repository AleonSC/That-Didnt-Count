using System.Collections.Generic;
using UnityEngine;

namespace Prone
{
    /// <summary>Draws the whole picture: see ProneFilm.shader. ProneView says what is on it.</summary>
    [RequireComponent(typeof(Camera))]
    public sealed class ProneFilm : MonoBehaviour
    {
        public Material Paint;

        void OnRenderImage(RenderTexture source, RenderTexture destination)
        {
            if (Paint != null) Graphics.Blit(source, destination, Paint);
        }
    }

    /// <summary>A picture that is put together from others: the empty room, and a piece of it for each thing that is there (Art/AccidentProne/pack.py). It is only done again when something in it changes.</summary>
    public sealed class Sheet
    {
        struct Piece { public Texture2D Picture; public Vector4 Box, Half; public float Much, Far; }

        static readonly int boxId = Shader.PropertyToID("_Box"), halfId = Shader.PropertyToID("_Half");
        readonly Material glue;
        readonly int wide, high;
        readonly List<Piece> want = new List<Piece>(), have = new List<Piece>();
        Texture2D under, had;
        RenderTexture sheet;

        public RenderTexture Picture => sheet;

        public Sheet(Material glue, int wide, int high, string name)
        {
            this.glue = glue; this.wide = wide; this.high = high;
            sheet = new RenderTexture(wide, high, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear) { name = name, useMipMap = false, wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.DontSave };
        }

        public void Destroy() { if (sheet != null) { sheet.Release(); Object.Destroy(sheet); } sheet = null; }

        public void Begin(Texture2D under) { this.under = under; want.Clear(); }

        /// <param name="much">0 to 1: how much of it is there already.</param>
        /// <param name="far">What is further away goes behind.</param>
        public void Put(Texture2D picture, RectInt at, float much, float far)
        {
            if (picture == null || much <= 0f) return;
            float all = at.height * 2 + ProneBoxes.Gap;
            want.Add(new Piece
            {
                Picture = picture, Much = Mathf.Round(Mathf.Min(1f, much) * 32f) / 32f, Far = far,
                Box = new Vector4((float)at.x / wide, 1f - (float)(at.y + at.height) / high, (float)at.width / wide, (float)at.height / high),
                Half = new Vector4(at.height / all, (at.height + ProneBoxes.Gap) / all, 0f, 0f),
            });
        }

        static bool Same(in Piece a, in Piece b) => a.Picture == b.Picture && a.Much == b.Much;

        /// <summary>Would this be the same picture as it is now?</summary>
        public bool Is(Sheet other)
        {
            if (other.had != under || other.have.Count != want.Count || !other.sheet.IsCreated()) return false;
            for (int i = 0; i < want.Count; i++) if (!Same(want[i], other.have[i])) return false;
            return true;
        }

        /// <summary>What this one should be, the other one is already: they change places.</summary>
        public void Swap(Sheet other)
        {
            (sheet, other.sheet) = (other.sheet, sheet); (had, other.had) = (other.had, had);
            var mine = have.ToArray(); have.Clear(); have.AddRange(other.have); other.have.Clear(); other.have.AddRange(mine);
        }

        public void Sort()
        {
            for (int i = 1; i < want.Count; i++) for (int k = i; k > 0 && want[k].Far > want[k - 1].Far; k--) (want[k], want[k - 1]) = (want[k - 1], want[k]);
        }

        public void Show()
        {
            if (Is(this) || under == null) return;
            if (!sheet.IsCreated()) sheet.Create();
            var was = RenderTexture.active;
            Graphics.Blit(under, sheet, glue, 0);
            foreach (var p in want)
            {
                glue.SetVector(boxId, p.Box); glue.SetVector(halfId, new Vector4(p.Half.x, p.Half.y, p.Much, 0f));
                Graphics.Blit(p.Picture, sheet, glue, 1);
            }
            RenderTexture.active = was;
            had = under; have.Clear(); have.AddRange(want);
        }
    }
}
