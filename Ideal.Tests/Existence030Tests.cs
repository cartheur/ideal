using Ideal.Existence;
using Xunit.Abstractions;

namespace Ideal.Tests;

public sealed class Existence030Tests
{
    private readonly ITestOutputHelper output;

    public Existence030Tests(ITestOutputHelper output) => this.output = output;

    [Fact]
    public void Step_RetainsTheSection3RegularityLearningTrace()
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
        output.WriteLine("Analysis: repeated e1 produces a painful interaction; learned sequences support switching and alternating experiments.");
        string[] enacted = trace.Split('\n').Select(line => line.Trim()).Where(line => line.StartsWith("Enacted ")).ToArray();
        Assert.Equal(["Pleased", "Pained", "Pained", "Pleased", "Pleased", "Pleased", "Pleased", "Pleased", "Pleased", "Pleased"], moods);
        Assert.Equal(["Enacted e1r2,1", "Enacted e1r1,-1", "Enacted e1r1,-1", "Enacted e2r2,1", "Enacted e1r2,1", "Enacted e2r2,1", "Enacted e1r2,1", "Enacted e2r2,1", "Enacted e1r2,1", "Enacted e2r2,1"], enacted);
    }
}
