using Cartheur.Ideal.Coupling;
using Cartheur.Ideal.Coupling.Interaction;

namespace Cartheur.Ideal.Tests;

public sealed class Interaction010Tests
{
    [Fact]
    public void ToString_FormatsInteractionThroughObjectReference()
    {
        var interaction = new Interaction010("e1r1");
        interaction.SetExperience(new Experiment("e1"));
        interaction.SetResult(new Result("r1"));
        object value = interaction;

        Assert.Equal("e1r1", value.ToString());
    }
}
