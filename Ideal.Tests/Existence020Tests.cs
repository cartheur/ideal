using Cartheur.Ideal.Coupling;
using Cartheur.Ideal.Environment;
using Cartheur.Ideal.Existence;
using Xunit.Abstractions;

namespace Cartheur.Ideal.Tests;

public sealed class Existence020Tests
{
    private readonly ITestOutputHelper output;

    public Existence020Tests(ITestOutputHelper output)
    {
        this.output = output;
    }

    [Fact]
    public void Step_ProducesTheDocumentedInteractionalMotivationTrace()
    {
        IExistence existence = new Existence020();
        string[] trace = Enumerable.Range(0, 7).Select(cycle =>
        {
            string step = existence.Step();
            output.WriteLine("{0}: {1}", cycle, step);
            return step;
        }).ToArray();

        output.WriteLine("Analysis: e1r1 has negative valence, so the agent is PAINED and switches to e2.");
        output.WriteLine("e2r2 has positive valence, so the agent is PLEASED and continues choosing e2.");

        Assert.Equal(
        [
            "e1r1 PAINED", "e2r2 PLEASED", "e2r2 PLEASED", "e2r2 PLEASED",
            "e2r2 PLEASED", "e2r2 PLEASED", "e2r2 PLEASED"
        ], trace);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void Step_StaysWithFirstExperimentWhenItsInteractionIsNonNegative(int valence)
    {
        IExistence existence = new Existence020(e1r1Valence: valence);

        string[] trace = Enumerable.Range(0, 4).Select(cycle =>
        {
            string step = existence.Step();
            output.WriteLine("{0}: {1}", cycle, step);
            return step;
        }).ToArray();
        output.WriteLine("Analysis: e1r1 has valence {0}; zero and positive valences are pleasing, so e1 is repeated.", valence);
        Assert.All(trace, step => Assert.Equal("e1r1 PLEASED", step));
    }

    [Fact]
    public void Step_AlternatesWhenBothEnactedInteractionsArePainful()
    {
        IExistence existence = new Existence020(e2r2Valence: -1);

        string[] trace = Enumerable.Range(0, 3).Select(cycle =>
        {
            string step = existence.Step();
            output.WriteLine("{0}: {1}", cycle, step);
            return step;
        }).ToArray();
        output.WriteLine("Analysis: both enacted interactions have negative valence, so pain causes a switch after each cycle.");
        Assert.Equal(["e1r1 PAINED", "e2r2 PAINED", "e1r1 PAINED"], trace);
    }

    [Fact]
    public void Step_UsesValenceOfTheResultActuallyReceived()
    {
        IExistence existence = new Existence020(environment: new ReversedEnvironment());

        string[] trace = Enumerable.Range(0, 3).Select(cycle =>
        {
            string step = existence.Step();
            output.WriteLine("{0}: {1}", cycle, step);
            return step;
        }).ToArray();

        output.WriteLine("Analysis: the reversed environment returns r2 for e1.");
        output.WriteLine("e1r2 has positive valence, so the agent is PLEASED and continues choosing e1.");

        Assert.Equal(["e1r2 PLEASED", "e1r2 PLEASED", "e1r2 PLEASED"], trace);
    }

    [Fact]
    public void ReversedEnvironment_WithNegativeValencesAlternatesExperiments()
    {
        IExistence existence = new Existence020(e1r2Valence: -1, environment: new ReversedEnvironment());
        string[] trace = Enumerable.Range(0, 4).Select(cycle =>
        {
            string step = existence.Step();
            output.WriteLine("{0}: {1}", cycle, step);
            return step;
        }).ToArray();

        output.WriteLine("Analysis: both e1r2 and e2r1 have negative valence; each painful result causes the next experiment to change.");
        Assert.Equal(["e1r2 PAINED", "e2r1 PAINED", "e1r2 PAINED", "e2r1 PAINED"], trace);
    }

    [Fact]
    public void Step_RejectsResultsWithoutDefinedValencedInteractions()
    {
        IExistence existence = new Existence020(environment: new UnknownResultEnvironment());

        var error = Assert.Throws<InvalidOperationException>(() => existence.Step());
        output.WriteLine("Environment response: e1 produces r3. Error: {0}", error.Message);
        output.WriteLine("Analysis: without a predefined valence for e1r3, the agent cannot determine pleasure or pain.");
        Assert.Contains("experiment 'e1' and result 'r3'", error.Message);
    }

    private sealed class UnknownResultEnvironment : IEnvironment
    {
        public string GetResultLabel(Experiment experiment) => "r3";
    }
}
