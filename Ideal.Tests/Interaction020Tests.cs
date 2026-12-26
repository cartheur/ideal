using Cartheur.Ideal.Coupling;
using Cartheur.Ideal.Coupling.Interaction;

namespace Cartheur.Ideal.Tests;

public sealed class Interaction020Tests
{
    [Fact]
    public void Interaction_RetainsItsExperimentResultAndValence()
    {
        var interaction = new Interaction020("e1r1");
        var experiment = new Experiment("e1");
        var result = new Result("r1");
        interaction.SetExperience(experiment);
        interaction.SetResult(result);
        interaction.SetValence(-1);

        Assert.Same(experiment, interaction.GetExperience());
        Assert.Same(result, interaction.GetResult());
        Assert.Equal(-1, interaction.GetValence());
        Assert.Equal("e1r1,-1", ((object)interaction).ToString());

        interaction.SetValence(1);
        Assert.Equal(1, interaction.GetValence());
        Assert.Equal("e1r1,1", interaction.ToString());
    }
}
