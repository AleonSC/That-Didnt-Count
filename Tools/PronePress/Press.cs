// Lets two bots play, or stands in a room, and writes down what the view shows at some moments, for press.js, which says how to use it.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Prone;
using Prone.Sim;
using UnityEngine;

/// <summary>Puts what the view has glued together since the last picture before the film itself.</summary>
sealed class Gluer : MonoBehaviour
{
    public readonly List<Graphics.Step> Before = new List<Graphics.Step>();
    public ProneFilm Film;
    void OnRenderImage(RenderTexture a, RenderTexture b) { Graphics.Steps.AddRange(Before); GameObject.Say(Film, "OnRenderImage", a, b); }
}

static class Pictures
{
    static string into;
    static string Env(string what) => Environment.GetEnvironmentVariable("PRONE_" + what);

    static void Main(string[] args)
    {
        System.Globalization.CultureInfo.DefaultThreadCurrentCulture = System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;
        Paper.Begin(into = args[1]);
        Resources.Folder = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../Assets/Resources"));
        Resources.Pictures = Read;
        File.Copy(Path.Combine(Resources.Folder, "Fonts/GochiHand-Regular.ttf"), Path.Combine(into, "font.ttf"), true);
        Letters.Load(Path.Combine(into, "font.ttf"));
        Screen.width = int.Parse(args[2]); Screen.height = int.Parse(args[3]);
        int who = int.Parse(args[4]), seed = int.Parse(args[5]);
        var world = new GameObject("Game").transform;
        new GameObject("Sun"); // Paper wants one
        var g = new Match(seed, 0);
        var look = (Env("LOOK") ?? "0,-6").Split(',').Select(float.Parse).ToArray();
        int still = Array.IndexOf(ProneBoxes.Rooms, Env("SHOW"));
        Vector2? gaze = null;
        if (still >= 0)
        {
            while (g.Phase == Phase.Look) { g.Step(default, default); }
            g.Events.Clear();
            g.You.Room = (Room)still; g.It.Room = Env("BEHIND") != null || who == 1 ? (Room)still : (Room)((still + 1) % 4);
            foreach (string t in (Env("OFF") ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries)) { int i = Array.IndexOf(ProneBoxes.Things, t); g.Items[i].Here = g.Items[i].Armed = g.Items[i].Off = true; }
            if (Env("SECOND") != null) for (int i = 0; i < Rules.All; i++) g.Items[i].Second = !g.Items[i].Second;
            if (Env("ALL") != null) for (int i = 0; i < Rules.All; i++) g.Items[i].Here = true;
            if (Env("MESS") != null) g.Mess = int.Parse(Env("MESS"));
            g.You.Head = Env("WORK") != null ? 1f : 0f; g.You.Yaw = look[0]; g.You.Pitch = look[1]; gaze = new Vector2(look[0], look[1]);
            g.Held[0] = new Stick { Work = Env("WORK") != null };
        }
        var brains = new[] { new Brain(0.7f, seed), new Brain(0.7f, seed + 7) };
        var view = new ProneView(world, g, who);
        var hud = new ProneHud(who);
        var hands = who < 0 ? null : new Prone.Hands(who);
        var glue = view.Camera.gameObject.AddComponent<Gluer>(); glue.Film = view.Camera.GetComponent<ProneFilm>();
        hud.Reset(g);
        var counts = new Dictionary<string, int>();
        var wanted = args.Skip(6).Select(w => { var more = w.Split('+'); var which = more[0].Split(':'); return (Name: w.Replace(':', '-'), What: which[0], Count: which.Length > 1 ? int.Parse(which[1]) : 1, After: more.Length > 1 ? float.Parse(more[1]) : 0.05f); }).ToList();
        var due = new List<(string Name, float At)>();
        foreach (var w in wanted.ToList()) if (float.TryParse(w.What, out float at)) { due.Add((w.Name, at)); wanted.Remove(w); }
        float now = 0f;
        Vector2 Aim()
        {
            if (Env("OVER") is string over && view.Box(Array.IndexOf(ProneBoxes.Things, over), out var at)) return at.center;
            if (g.Phase == Phase.Day && hands != null && !view.Late && g.It.On != Thing.None && view.Box((int)g.It.On, out var box)) return box.center;
            return new Vector2(UI.W * 0.55f, UI.H * 0.45f);
        }
        void Frame()
        {
            view.Before(g);
            if (still < 0)
            {
                var a = brains[0].Think(g, 0); var b = brains[1].Think(g, 1);
                g.Step(a, b);
                foreach (var e in g.Events)
                {
                    view.Happen(g, e); hud.Happen(g, e);
                    string what = e.Kind.ToString(); counts[what] = counts.TryGetValue(what, out int n) ? n + 1 : 1;
                    Console.WriteLine($"{now:F1} {what} {(e.Kind == Ev.End ? ((How)e.N).ToString() : e.Kind == Ev.Nudge || e.Kind == Ev.Fixed || e.Kind == Ev.Creak ? ((Thing)e.N).ToString() : e.N.ToString())}");
                    foreach (var w in wanted.Where(w => w.What == what && w.Count == counts[what]).ToList()) { due.Add((w.Name, now + w.After)); wanted.Remove(w); }
                }
                g.Events.Clear();
            }
            now += Rules.Frame;
            Time.deltaTime = Rules.Frame; Time.time = Time.unscaledTime = Time.time + Time.deltaTime;
            if (hands != null)
            {
                var to = (Aim() - hands.Pointer) / UI.H;
                hands.Read(g, view, new ProneInput { Move = new Vector2(to.x, -to.y), Room = -1, Hold = g.It.On != Thing.None && !view.Late }, Rules.Frame);
            }
            Graphics.Steps.Clear();
            view.Draw(g, gaze, 1f, Time.deltaTime);
            hud.Update(Time.deltaTime);
        }
        while (now < 230f && due.Count + wanted.Count > 0)
        {
            Frame();
            foreach (var d in due.Where(d => d.At <= now).ToList())
            {
                due.Remove(d);
                glue.Before.Clear(); glue.Before.AddRange(Graphics.Steps);
                UI.Drawn.Clear(); hud.Draw(g, view, hands);
                Paper.Shoot(view.Camera, d.Name, $"{now:F1} s  {g.Phase} {g.Time:F1}  late in {g.You.Room} head {g.You.Head:F1}  Death in {g.It.Room}", glue);
            }
        }
        Paper.End("Accident Prone", true);
    }

    static Texture2D Read(string path)
    {
        string from = new[] { ".png", ".jpg" }.Select(e => Path.Combine(Resources.Folder, path + e)).FirstOrDefault(File.Exists), raw = Path.Combine(into, Path.GetFileName(path) + ".raw");
        if (from == null) { Console.WriteLine("missing: " + path); return null; }
        var start = new System.Diagnostics.ProcessStartInfo("python3") { RedirectStandardOutput = true };
        foreach (string s in new[] { "-c", "import sys; from PIL import Image; p = Image.open(sys.argv[1]).convert('RGBA').transpose(Image.FLIP_TOP_BOTTOM); open(sys.argv[2], 'wb').write(p.tobytes()); print(p.width, p.height)", from, raw }) start.ArgumentList.Add(s);
        using var run = System.Diagnostics.Process.Start(start);
        var size = run.StandardOutput.ReadToEnd().Split(' ').Select(int.Parse).ToArray();
        var all = File.ReadAllBytes(raw); File.Delete(raw);
        var px = new Color32[size[0] * size[1]];
        for (int i = 0; i < px.Length; i++) px[i] = new Color32(all[i * 4], all[i * 4 + 1], all[i * 4 + 2], all[i * 4 + 3]);
        var t = new Texture2D(size[0], size[1]) { filterMode = path.Contains("/Hud/") ? FilterMode.Trilinear : FilterMode.Bilinear };
        t.SetPixels32(px);
        t.name = Paper.Image(t);
        return t;
    }
}
