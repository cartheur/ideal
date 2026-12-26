using Ideal.Agent;
using Ideal.Coupling;
using Xunit.Abstractions;

namespace Ideal.Tests;

public sealed class Anticipation031Tests
{
    private readonly ITestOutputHelper output;

    public Anticipation031Tests(ITestOutputHelper output) => this.output = output;

    [Fact]
    public void Anticipations_KeepExperimentsAndProclivitiesSeparate()
    {
        var e1 = new Experiment("e1");
        var e2 = new Experiment("e2");
        var first = new Anticipation031(e1, 2);
        var second = new Anticipation031(e2, -1);
        second.AddProclivity(3);

        output.WriteLine("First: {0}; second after an additional contribution: {1}", first, second);
        output.WriteLine("Analysis: each proposed experiment retains its own proclivity, which aggregates evidence for that experiment.");
        Assert.Same(e1, first.GetExperience());
        Assert.Same(e2, second.GetExperience());
        Assert.Equal(2, first.GetProclivity());
        Assert.Equal(2, second.GetProclivity());
    }
}
