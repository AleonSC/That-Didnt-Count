using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using NUnit.Framework;
using UnityEngine;

/// <summary>
/// Tests.csproj puts all the games into one assembly, where `internal` keeps nobody out and everybody sees everybody. Unity gives every .asmdef
/// its own, with only the references it names. So this compiles them like that too, in memory, with Unity.cs for Unity.
/// </summary>
public class AssembliesTests
{
    class Asmdef
    {
        public string Name, Folder;
        public string[] References, Precompiled;
        public bool NoEngine, Unsafe, Everywhere; // Everywhere: the game itself sees it without asking
        public List<SyntaxTree> Files = new List<SyntaxTree>();
        public Lazy<CSharpCompilation> Compiled;
    }

    static readonly string Root = Path.GetDirectoryName(Application.dataPath);
    static readonly CSharpParseOptions Parsing = new CSharpParseOptions(LanguageVersion.CSharp9, DocumentationMode.None,
        preprocessorSymbols: new[] { "UNITY_INCLUDE_TESTS", "UNITY_EDITOR", "UNITY_6000_0_OR_NEWER", "ENABLE_INPUT_SYSTEM" });
    static readonly CSharpCompilationOptions Library = new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary);

    /// <summary>.NET's own, not what else this runs with: Tests.dll has all the games in it.</summary>
    static readonly MetadataReference[] DotNet = Directory.GetFiles(Path.GetDirectoryName(typeof(object).Assembly.Location), "*.dll")
        .Where(IsManaged).Select(f => (MetadataReference)MetadataReference.CreateFromFile(f)).ToArray();
    static readonly MetadataReference NUnitItself = MetadataReference.CreateFromFile(typeof(TestAttribute).Assembly.Location);

    List<Asmdef> all;
    Asmdef game; // what has no .asmdef: Unity's Assembly-CSharp

    static bool IsManaged(string dll)
    {
        try { AssemblyName.GetAssemblyName(dll); return true; }
        catch (BadImageFormatException) { return false; }
    }

    static SyntaxTree Parse(string file) => CSharpSyntaxTree.ParseText(File.ReadAllText(file), Parsing, Path.GetRelativePath(Root, file).Replace('\\', '/'));

    static Asmdef Read(string file)
    {
        using var json = JsonDocument.Parse(File.ReadAllText(file));
        bool Is(string key, bool or) => json.RootElement.TryGetProperty(key, out var v) ? v.GetBoolean() : or;
        string[] List(string key) => json.RootElement.TryGetProperty(key, out var v) ? v.EnumerateArray().Select(e => e.GetString()).ToArray() : new string[0];
        return new Asmdef
        {
            Name = json.RootElement.GetProperty("name").GetString(), Folder = Path.GetDirectoryName(file),
            References = List("references"), Precompiled = List("precompiledReferences"),
            NoEngine = Is("noEngineReferences", false), Unsafe = Is("allowUnsafeCode", false), Everywhere = Is("autoReferenced", true),
        };
    }

    [OneTimeSetUp]
    public void ReadEverything()
    {
        string scripts = Path.Combine(Application.dataPath, "Scripts");
        all = Directory.GetFiles(scripts, "*.asmdef", SearchOption.AllDirectories).Select(Read).ToList();
        game = new Asmdef { Name = "Assembly-CSharp", References = all.Where(a => a.Everywhere).Select(a => a.Name).ToArray(), Precompiled = new string[0] };

        // A script belongs to the nearest .asmdef above it.
        var at = all.ToDictionary(a => a.Folder);
        Asmdef Owner(string folder) => folder.Length < scripts.Length ? game : at.TryGetValue(folder, out var a) ? a : Owner(Path.GetDirectoryName(folder));
        foreach (var (owner, tree) in Directory.GetFiles(scripts, "*.cs", SearchOption.AllDirectories).AsParallel().AsOrdered().Select(f => (Owner(Path.GetDirectoryName(f)), Parse(f))))
            owner.Files.Add(tree);

        var engine = CSharpCompilation.Create("UnityEngine", new[] { Parse(Path.Combine(Root, "Tools", "Tests", "Unity.cs")) }, DotNet.Append(NUnitItself), Library).ToMetadataReference();
        var named = all.ToDictionary(a => a.Name);
        foreach (var a in all.Append(game))
            a.Compiled = new Lazy<CSharpCompilation>(() =>
            {
                var references = DotNet.ToList();
                if (!a.NoEngine) references.Add(engine);
                if (a.Precompiled.Contains("nunit.framework.dll")) references.Add(NUnitItself);
                references.AddRange(a.References.Where(named.ContainsKey).Select(r => named[r].Compiled.Value.ToMetadataReference()));
                return CSharpCompilation.Create(a.Name, a.Files, references, Library.WithAllowUnsafe(a.Unsafe));
            });
    }

    static string Say(Asmdef a, Diagnostic d)
    {
        var line = d.Location.GetLineSpan();
        return $"{line.Path}({line.StartLinePosition.Line + 1}): {d.Id} {d.GetMessage(CultureInfo.InvariantCulture)} [{a.Name}]";
    }

    static void NoneOf(List<string> wrong)
    {
        if (wrong.Count > 0) Assert.Fail("Unity won't compile this, and then won't go into Play mode:\n" + string.Join("\n", wrong));
    }

    [Test]
    public void EveryAsmdefCompilesOnItsOwn()
    {
        Assert.That(all.Count, Is.GreaterThan(100));
        var wrong = all.AsParallel().AsOrdered()
            .SelectMany(a => a.Compiled.Value.GetDiagnostics().Where(d => d.Severity == DiagnosticSeverity.Error).Select(d => Say(a, d))).ToList();
        NoneOf(wrong);
    }

    /// <summary>The rest of the game needs far more of Unity than Unity.cs has, so it doesn't compile here. But what it may not touch still shows.</summary>
    [Test]
    public void TheGameKeepsOutOfWhatIsInternal()
    {
        var wrong = game.Compiled.Value.GetDiagnostics()
            .Where(d => d.Id == "CS0122" || d.Id == "CS0271" || d.Id == "CS0272") // the thing itself, its get, its set
            .Select(d => Say(game, d)).ToList();
        NoneOf(wrong);
    }
}
