using Cartheur.Ideal.Existence;
using Xunit.Abstractions;

namespace Cartheur.Ideal.Tests;

public sealed class Existence010Tests
{
    private readonly ITestOutputHelper output;

    public Existence010Tests(ITestOutputHelper output)
    {
        this.output = output;
    }

    [Fact]
    public void Step_ProducesTheDocumentedTraceIncludingRememberedExperiment()
    {
        IExistence existence = new Existence010();

        string[] trace = Enumerable.Range(0, 11)
            .Select(cycle =>
            {
                string step = existence.Step();
                output.WriteLine("{0}: {1}", cycle, step);
                return step;
            })
            .ToArray();

        Assert.Equal(
        [
            "e1r1 FRUSTRATED",
            "e1r1 SELF_SATISFIED",
            "e1r1 SELF_SATISFIED",
            "e1r1 SELF_SATISFIED",
            "e1r1 BORED",
            "e2r2 FRUSTRATED",
            "e2r2 SELF_SATISFIED",
            "e2r2 SELF_SATISFIED",
            "e2r2 SELF_SATISFIED",
            "e2r2 BORED",
            "e1r1 SELF_SATISFIED"
        ],
        trace);
    }
}
