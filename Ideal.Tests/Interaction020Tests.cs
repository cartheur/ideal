using Cartheur.Ideal.Coupling;
using Cartheur.Ideal.Coupling.Interaction;
using Xunit.Abstractions;

namespace Cartheur.Ideal.Tests;

public sealed class Interaction020Tests
{
    private readonly ITestOutputHelper output;

    public Interaction020Tests(ITestOutputHelper output)
    {
        this.output = output;
    }

    [Fact]
    public void Interaction_RetainsItsExperimentResultAndValence()
    {
        var interaction = new Interaction020("e1r1");
        var experiment = new Experiment("e1");
        var result = new Result("r1");
        interaction.SetExperience(experiment);
        interaction.SetResult(result);
        interaction.SetValence(-1);
        output.WriteLine("Interaction: {0}", interaction);
        output.WriteLine("Analysis: e1r1 pairs an experiment and result with valence -1, a painful interaction.");

        Assert.Same(experiment, interaction.GetExperience());
        Assert.Same(result, interaction.GetResult());
        Assert.Equal(-1, interaction.GetValence());
        Assert.Equal("e1r1,-1", ((object)interaction).ToString());

        interaction.SetValence(1);
        output.WriteLine("Interaction after changing valence: {0}", interaction);
        output.WriteLine("Analysis: the same experiment-result pair now has positive valence and is pleasing.");
        Assert.Equal(1, interaction.GetValence());
        Assert.Equal("e1r1,1", interaction.ToString());
    }
}
