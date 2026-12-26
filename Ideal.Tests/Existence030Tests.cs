using Ideal.Existence;
using Xunit.Abstractions;

namespace Ideal.Tests;

public sealed class Existence030Tests
{
    private readonly ITestOutputHelper output;

    public Existence030Tests(ITestOutputHelper output) => this.output = output;

    [Fact]
    public void Step_LearnsAndUsesTheDocumentedTwoStepRegularity()
    {
        IExistence existence = new Existence030();
        TextWriter original = Console.Out;
        using var captured = new StringWriter();
        var moods = new List<string>();
        try
        {
            Console.SetOut(captured);
            for (int cycle = 0; cycle < 10; cycle++)
            {
                moods.Add(existence.Step());
                Console.WriteLine("{0}: {1}", cycle, moods[cycle]);
            }
        }
        finally
        {
            Console.SetOut(original);
        }

        string trace = captured.ToString();
        output.WriteLine(trace);
        output.WriteLine("Analysis: the first e1 differs from no previous experiment, so it produces r2.");
        output.WriteLine("Repeating e1 produces r1; a learned painful anticipation prompts a switch to e2.");
        output.WriteLine("The learned sequences then support alternating e1 and e2 for pleasing r2 results.");
        Assert.Equal(["Pleased", "Pained", "Pained", "Pleased", "Pleased", "Pleased", "Pleased", "Pleased", "Pleased", "Pleased"], moods);
        string[] enacted = trace.Split('\n').Select(line => line.Trim()).Where(line => line.StartsWith("Enacted ")).ToArray();
        Assert.Equal(["Enacted e1r2,1", "Enacted e1r1,-1", "Enacted e1r1,-1", "Enacted e2r2,1", "Enacted e1r2,1", "Enacted e2r2,1", "Enacted e1r2,1", "Enacted e2r2,1", "Enacted e1r2,1", "Enacted e2r2,1"], enacted);
        Assert.Contains("learn e1r1e2r2", trace);
        Assert.Contains("learn e2r2e1r2", trace);
        Assert.Contains("afforded e1r1,-1", trace);
    }

    [Fact]
    public void Existence031_UsesWeightedAnticipationsInTheDefaultEnvironment()
    {
        IExistence existence = new Existence031();
        TextWriter original = Console.Out;
        using var captured = new StringWriter();
        var moods = new List<string>();
        try
        {
            Console.SetOut(captured);
            for (int cycle = 0; cycle < 12; cycle++)
            {
                moods.Add(existence.Step());
                Console.WriteLine("{0}: {1}", cycle, moods[cycle]);
            }
        }
        finally
        {
            Console.SetOut(original);
        }

        string trace = captured.ToString();
        output.WriteLine(trace);
        output.WriteLine("Analysis: positive and negative outcomes contribute to each experiment's proclivity.");
        output.WriteLine("In the default environment, e2 produces the pleasing r2 and is favored as interactions recur.");
        Assert.Contains("propose e1", trace);
        Assert.Contains("propose e2", trace);
        Assert.Contains("propose e2 proclivity 1", trace);
        Assert.Contains("propose e2 proclivity 2", trace);
        Assert.All(moods.Skip(6), mood => Assert.Equal("Pleased", mood));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void LaterVariants_CanBeginWithPrimitiveAnticipations(bool combinedMotivation)
    {
        Existence032 existence = combinedMotivation ? new Existence033() : new Existence032();
        var anticipations = existence.Anticipate();
        output.WriteLine("Initial anticipations: {0}", string.Join(", ", anticipations));
        output.WriteLine("Analysis: primitive interactions must be available as initial anticipations before any sequences are learned.");
        Assert.Equal(4, anticipations.Count);
        TextWriter original = Console.Out;
        using var captured = new StringWriter();
        var moods = new List<string>();
        try
        {
            Console.SetOut(captured);
            for (int cycle = 0; cycle < 20; cycle++)
            {
                moods.Add(existence.Step());
                Console.WriteLine("{0}: {1}", cycle, moods[cycle]);
            }
        }
        finally
        {
            Console.SetOut(original);
        }

        output.WriteLine(captured.ToString());
        output.WriteLine("Analysis: this run checks that the variant can continue through 20 interactions; it does not establish a learning guarantee.");
        Assert.Equal(20, moods.Count);
        Assert.Contains("Enacted ", captured.ToString());
    }
}
