using Cartheur.Ideal.Coupling;
using Cartheur.Ideal.Coupling.Interaction;
using Xunit.Abstractions;

namespace Cartheur.Ideal.Tests;

public sealed class Interaction010Tests
{
    private readonly ITestOutputHelper output;

    public Interaction010Tests(ITestOutputHelper output)
    {
        this.output = output;
    }

    [Fact]
    public void ToString_FormatsInteractionThroughObjectReference()
    {
        var interaction = new Interaction010("e1r1");
        interaction.SetExperience(new Experiment("e1"));
        interaction.SetResult(new Result("r1"));
        object value = interaction;

        output.WriteLine("Interaction: {0}", value);
        output.WriteLine("Analysis: e1r1 combines experiment e1 and result r1 into one interaction.");
        Assert.Equal("e1r1", value.ToString());
    }
}
