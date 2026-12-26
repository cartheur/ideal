using Cartheur.Ideal.Coupling;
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

        Assert.All(Enumerable.Range(0, 4), _ => Assert.Equal("e1r1 PLEASED", existence.Step()));
    }

    [Fact]
    public void Step_AlternatesWhenBothEnactedInteractionsArePainful()
    {
        IExistence existence = new Existence020(e2r2Valence: -1);

        Assert.Equal("e1r1 PAINED", existence.Step());
        Assert.Equal("e2r2 PAINED", existence.Step());
        Assert.Equal("e1r1 PAINED", existence.Step());
    }

    [Fact]
    public void Step_UsesValenceOfTheResultActuallyReceived()
    {
        IExistence existence = new ReversedResultsExistence();

        Assert.Equal("e1r2 PLEASED", existence.Step());
        Assert.Equal("e1r2 PLEASED", existence.Step());
    }

    private sealed class ReversedResultsExistence : Existence020
    {
        public override Result ReturnResult010(Experiment experience)
        {
            return CreateOrGetResult(experience.GetLabel() == LABEL_E1 ? LABEL_R2 : LABEL_R1);
        }
    }
}
