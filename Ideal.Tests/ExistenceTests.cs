using Ideal.Existence;
using Xunit.Abstractions;

namespace Ideal.Tests;

public sealed class ExistenceTests
{
    private readonly ITestOutputHelper output;

    public ExistenceTests(ITestOutputHelper output) => this.output = output;

    [Fact]
    public void Existence010_RetainsTheSection1Trace()
    {
        IExistence existence = new Existence010();
        string[] trace = Trace(existence, 11);
        output.WriteLine("Analysis: unanticipated results frustrate; four correct predictions lead to boredom and a switch.");
        output.WriteLine("The return to e1 is self-satisfied because e1r1 was remembered.");
        Assert.Equal(["e1r1 Frustrated", "e1r1 SelfSatisfied", "e1r1 SelfSatisfied", "e1r1 SelfSatisfied", "e1r1 Bored", "e2r2 Frustrated", "e2r2 SelfSatisfied", "e2r2 SelfSatisfied", "e2r2 SelfSatisfied", "e2r2 Bored", "e1r1 SelfSatisfied"], trace);
    }

    [Fact]
    public void Existence020_RetainsTheSection2Trace()
    {
        IExistence existence = new Existence020();
        string[] trace = Trace(existence, 3);
        output.WriteLine("Analysis: painful e1r1 causes a switch; pleasing e2r2 is repeated.");
        Assert.Equal(["e1r1 Pained", "e2r2 Pleased", "e2r2 Pleased"], trace);
    }

    private string[] Trace(IExistence existence, int count) => Enumerable.Range(0, count).Select(cycle =>
    {
        string step = existence.Step();
        output.WriteLine("{0}: {1}", cycle, step);
        return step;
    }).ToArray();
}
