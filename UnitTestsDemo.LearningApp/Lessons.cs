using System.Reflection;
using Markdig;

namespace UnitTestsDemo.LearningApp;

/// <param name="Branch">Branch the assignment starts from; null for a reading-only lesson.</param>
/// <param name="AnswersFile">Markdown file shown as the solution, for lessons whose answer is text, not code.</param>
public record Lesson(string Slug, string Title, string File, string? Branch = null, string? AnswersFile = null);

public static class Lessons
{
    public static readonly Lesson[] All =
    [
        new("druhy-testov", "Druhy testov", "00-test-kinds.md"),
        new("nastroje", "Nástroje", "00-tools-setup.md"),
        new("skus-to-otestovat", "1. Skús to otestovať", "01-feel-the-pain.md", "start"),
        new("testovatelny-kod", "2. Sprav kód testovateľným", "02-make-it-testable.md", "start"),
        new("napis-testy", "3. Napíš unit testy", "03-write-tests.md", "after-refactor"),
        new("najdi-chybu", "4. Nájdi chybu v testoch", "04-spot-the-flaw.md", "after-refactor", "04-spot-the-flaw-answers.md"),
        new("test-first", "5. Oprava chyby test-first", "05-test-first-bug-fix.md", "after-refactor"),
    ];

    private static readonly MarkdownPipeline Pipeline = new MarkdownPipelineBuilder().UseAdvancedExtensions().Build();

    public static string ToHtml(string file)
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(file)
            ?? throw new InvalidOperationException($"Lesson file '{file}' is not embedded.");
        using var reader = new StreamReader(stream);
        return Markdown.ToHtml(reader.ReadToEnd(), Pipeline);
    }
}
