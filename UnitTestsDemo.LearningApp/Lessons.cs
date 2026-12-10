using System.Reflection;
using Markdig;

namespace UnitTestsDemo.LearningApp;

/// <summary>
/// A lesson is a theory page and, optionally, an assignment page. Its texts are Content/{Number}-teoria.md,
/// Content/{Number}-zadanie.md and Content/{Number}-odpovede.md. The assignment code is on branches
/// lesson-{Number}-start and lesson-{Number}-solved.
/// </summary>
public record Lesson(string Number, string Slug, string Title, bool HasAssignment = true, bool HasAnswers = false)
{
    private const string RepoUrl = "https://github.com/kle-codium/UnitTestsDemo";

    public string StartBranch => $"lesson-{Number}-start";
    public string SolvedBranch => $"lesson-{Number}-solved";
    public string ZipUrl(string branch) => $"{RepoUrl}/archive/refs/heads/{branch}.zip";
}

/// <summary>One page of a lesson: its theory or its assignment.</summary>
public record LessonPart(Lesson Lesson, bool IsAssignment)
{
    public string File => $"{Lesson.Number}-{(IsAssignment ? "zadanie" : "teoria")}.md";
    public string Href => IsAssignment ? $"{Lesson.Slug}/zadanie" : Lesson.Slug;
}

public static class Lessons
{
    public static readonly Lesson[] All =
    [
        new("00", "druhy-testov", "Druhy testov", HasAssignment: false),
        new("01", "prvy-unit-test", "Prvý unit test"),
        new("02", "preco-sa-to-neda-testovat", "Prečo sa to nedá testovať", HasAnswers: true),
        new("03", "testovatelny-navrh", "Testovateľný návrh", HasAnswers: true),
        new("04", "testovacie-nahrady", "Testovacie náhrady", HasAnswers: true),
        new("05", "dobry-a-zly-test", "Dobrý a zlý test", HasAnswers: true),
        new("06", "test-first", "Oprava chyby test-first"),
    ];

    /// <summary>All pages in reading order, for the sidebar and Back/Next links.</summary>
    public static readonly LessonPart[] Parts =
        All.SelectMany(l => l.HasAssignment ? new[] { new LessonPart(l, false), new LessonPart(l, true) } : [new LessonPart(l, false)])
           .ToArray();

    public static LessonPart? Find(string relativePath) =>
        Parts.FirstOrDefault(p => p.Href == relativePath.Split('?', '#')[0]);

    private static readonly MarkdownPipeline Pipeline = new MarkdownPipelineBuilder().UseAdvancedExtensions().Build();

    public static string ToHtml(string file)
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(file)
            ?? throw new InvalidOperationException($"Lesson file '{file}' is not embedded.");
        using var reader = new StreamReader(stream);
        return Markdown.ToHtml(reader.ReadToEnd(), Pipeline);
    }
}
