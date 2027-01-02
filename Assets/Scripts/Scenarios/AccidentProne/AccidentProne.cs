using Prone;
using Prone.Sim;
using UnityEngine;

/// <summary>
/// A stormy morning, and one of you is late for work: four chores in four rooms, and out of the door by eight. The other one is Death, and nudges things
/// while nobody looks. Then they swap, in another house: what can go wrong, and where it stands, is shuffled every time. The rules are in
/// AccidentProne/Sim (numbers in Rules.cs), how it looks in AccidentProne/ProneView.cs. This fits it into the arena.
///
/// Online the whole game is sent, and the joiner's machine runs its own a little ahead of it, with their hands in it: see AccidentProne/Sim/Online.cs.
/// Only the host decides when a half is over.
/// </summary>
public class AccidentProne : Scenario
{
    public override string Title => "Accident Prone";
    public override Briefing Briefing => new Briefing
    {
        View = "Horror",
        Goal = "Do four chores and get out by 8:00. Then you are Death, and your rival is late.",
        TimeUp = "Out beats late, then the most chores",
        Rules = new[]
        {
            ("Look around first", "You get a few seconds in each room. Remember how things are: some are a mess, and always were."),
            ("Out of place", "Whatever has moved since will kill you while you work next to it. Put it back."),
            ("Anything shiny", "While you work, it shows you if Death is right behind you."),
            ("Death", $"Nudge things they aren't looking at. {Prone.Sim.Rules.Nudges} nudges, and only some things will do."),
            ("The house", "What's in it, where it is and what can kill you changes every time."),
        },
        Controls = new[]
        {
            new Briefing.Binding("Look around", "[Mouse]", "[Left stick]"),
            new Briefing.Binding("Do the chore", "Hold [Space]", "Hold [X]"),
            new Briefing.Binding("Put back, or nudge", "Hold [Click]", "Hold [A]"),
            new Briefing.Binding("Other rooms", "[1] to [4]", "[D-pad]"),
        },
    };
    /// <summary>Longer than both halves can take: they have a clock of their own.</summary>
    public override float TimeLimit => Prone.Sim.Rules.Longest + 20f;
    public override bool ShowsClock => false;
    public override bool BuiltByJoiner => true;
    public override bool UsesMouse => true;

    const float Frame = Prone.Sim.Rules.Frame;
    const float Ending = 7f; // how long the end is looked at

    Match sim;
    ProneView view;
    ProneHud hud;
    ProneAudio sound;
    Brain brain;
    Prone.Hands hands; // of whoever plays here
    Foresight.Hands line; // the host's, for what the joiner does
    ProneFollower follower; // the joiner's, and of whoever watches
    bool open;
    float acc, ending;
    int happened, stride;

    /// <summary>Who plays at this machine, or -1.</summary>
    static int Here => NetSession.Watching ? -1 : NetSession.Mode == NetSession.Role.Client ? 1 : 0;

    // ---------------------------------------------------------------- flow

    public override void BuildWorld()
    {
        int seed = Random.Range(1, 1000000);
        sim = new Match(seed, NetSession.Mode == NetSession.Role.Offline ? 0 : -1); // against a bot one is late first, and sees what it's about
        if (NetSession.Mode == NetSession.Role.Host) line = new Foresight.Hands(seed, Stick.Taps, wide: true);
        view = new ProneView(transform, sim, Here);
        hud = new ProneHud(Here);
        sound = new ProneAudio(gameObject, Here);
        if (Here >= 0) hands = new Prone.Hands(Here);
        if (Bot.Active) brain = new Brain(Bot.Skill, Random.Range(1, 1000000));
        Begin();
        Show(0.02f);
    }

    void Begin()
    {
        view.Reset(sim);
        hud.Reset(sim);
        sound.Reset();
        hands?.Reset();
    }

    void OnDestroy() { view?.Destroy(); Resources.UnloadUnusedAssets(); } // its pictures are large

    public override void StartRound() { base.StartRound(); open = true; }

    protected override void Update()
    {
        if (view == null) return;
        base.Update();

        float dt = Mathf.Min(0.1f, Time.deltaTime);
        if (open && hands != null && Time.timeScale > 0f) hands.Read(sim, view, Controls.LocalProne(), dt);
        if (NetSession.Mode == NetSession.Role.Client) { Follow(dt); return; }
        if (Mathf.Abs(dt - Frame) < 0.0012f) dt = Frame; // lock to 60 Hz displays: no dropped or doubled steps
        acc += dt;
        int n = 0;
        stride = Mathf.Max(1, Mathf.CeilToInt(dt / Frame - 0.001f));
        while (acc >= Frame - 0.00001f && n++ < 6) { acc -= Frame; Advance(); }
        if (n >= 6) acc = 0f;
        Show(dt);

        if (sim.Over && IsPlaying && Time.timeScale > 0f && (ending += Time.unscaledDeltaTime) >= Ending) DeclareWinner(sim.Winner);
    }

    /// <summary>One frame of the joiner's, or of whoever watches.</summary>
    void Follow(float dt)
    {
        if (follower == null) { Show(dt); return; }
        follower.Run(dt, open && hands != null ? hands.Take().Pack() : sim.Held[1].Held().Pack());
        if (!follower.Ready) { Show(dt); return; }
        if (sim != follower.Sim)
        {
            sim = follower.Sim;
            happened = follower.EventCount;
            Begin();
        }
        open = sim.Tick > 0 || follower.Pace > 0f;
        view.Before(follower.Before);
        int most = follower.Events.Length;
        for (happened = Mathf.Max(happened, follower.EventCount - most); happened < follower.EventCount; happened++) Happen(follower.Events[happened % most]);
        Show(open ? dt * follower.Pace : dt);
    }

    void Advance()
    {
        if (!open) return;
        view.Before(sim);
        sim.Step(hands.Take(), brain != null ? brain.Think(sim, 1) : line != null ? Stick.Unpack(line.For(sim.Tick + 1, sim.Held[1].Pack())) : sim.Held[1].Held());
        foreach (var e in sim.Events) Happen(e);
        sim.Events.Clear();
    }

    void Happen(in Prone.Sim.Event e)
    {
        if (e.Kind == Ev.Begin) hands?.Reset();
        view.Happen(sim, e); hud.Happen(sim, e); sound.Happen(sim, view, e);
    }

    void Show(float dt)
    {
        view.Draw(sim, hands != null ? hands.Gaze : (Vector2?)null, Mathf.Clamp01(follower != null && follower.Ready ? follower.Blend : acc / Frame), dt);
        hud.Update(dt);
        sound.Update(sim, view, open, dt);
    }

    /// <summary>Drawn from the whole game on both machines, so not from data.</summary>
    public override void DrawHud(float[] data)
    {
        if (view != null && UnityEngine.Event.current.type == EventType.Repaint && open) hud.Draw(sim, view, hands);
    }

    /// <summary>It ends by itself. Should its clocks and the arena's ever disagree, nobody has won.</summary>
    protected override int DecideOnTimeout() => sim.Over ? sim.Winner : -1;

    // ---------------------------------------------------------------- online

    public override float[] JoinerData() => follower?.Send();
    public override void JoinerSent(float[] data) => line?.Hear(data, sim.Tick);
    public override float[] HudData() => line?.Write(sim, open ? Time.timeScale : 0f, Mathf.Max(0f, acc), stride);

    public override void Mirrored(float[] data)
    {
        if (data == null || view == null) return;
        (follower = follower ?? new ProneFollower(NetSession.Watching)).Receive(data);
    }
}
