using Ideal.Agent;
using Ideal.Coupling;
using Ideal.Coupling.Interaction;
using Ideal.Existence;
using Xunit.Abstractions;

namespace Ideal.Tests;

public sealed class Existence033Tests
{
    private readonly ITestOutputHelper output;

    public Existence033Tests(ITestOutputHelper output) => this.output = output;

    [Fact]
    public void Step_ReportsValenceAndPredictionAsSeparateDimensions()
    {
        var existence = new Scripted033();
        Assert.Null(existence.InteractionMood);
        Assert.Null(existence.PredictionMood);

        TextWriter original = Console.Out;
        using var captured = new StringWriter();
        string first;
        string second;
        try
        {
            Console.SetOut(captured);
            first = existence.Step();
            second = existence.Step();
        }
        finally
        {
            Console.SetOut(original);
        }

        output.WriteLine("Intended e1r1; received r1: {0}", first);
        output.WriteLine("Intended e1r1; received r2: {0}", second);
        output.WriteLine("Analysis: a correctly anticipated painful interaction can be Pained and SelfSatisfied.");
        output.WriteLine("An unexpected pleasing interaction can be Pleased and Frustrated; neither response replaces the other.");
        Assert.Equal("Pained | SelfSatisfied", first);
        Assert.Equal("Pleased | Frustrated", second);
        Assert.Equal(Existence010.Mood.Pleased, existence.InteractionMood);
        Assert.Equal(Existence010.Mood.Frustrated, existence.PredictionMood);
        Assert.Equal(Existence010.Mood.Frustrated, existence.GetMood());
        Assert.False(existence.WasBored);
        Assert.Equal(0, existence.GetSelfSatisfactionCounter());
    }

    [Fact]
    public void Step_ReportsBoredomWhenSatisfactionChangesTheSelection()
    {
        var existence = new Predictable033();
        TextWriter original = Console.Out;
        using var captured = new StringWriter();
        var trace = new List<string>();
        var boredom = new List<bool>();
        try
        {
            Console.SetOut(captured);
            for (int cycle = 0; cycle < 6; cycle++)
            {
                string step = existence.Step();
                trace.Add(step);
                boredom.Add(existence.WasBored);
                output.WriteLine("{0}: {1}", cycle, step);
            }
        }
        finally
        {
            Console.SetOut(original);
        }

        output.WriteLine("Experiments: {0}", string.Join(", ", existence.Experiments));
        output.WriteLine("Analysis: four correct anticipations trigger the boredom selection on the next step.");
        output.WriteLine("The next candidate is chosen, while its pleasure and prediction responses remain visible.");
        Assert.All(trace.Take(4), step => Assert.Equal("Pleased | SelfSatisfied", step));
        Assert.Equal("Pleased | SelfSatisfied | Bored", trace[4]);
        Assert.Equal("Pleased | SelfSatisfied", trace[5]);
        Assert.Equal(["e1", "e1", "e1", "e1", "e2", "e1"], existence.Experiments);
        Assert.Equal([false, false, false, false, true, false], boredom);
        Assert.False(existence.WasBored);
        Assert.Equal(2, existence.GetSelfSatisfactionCounter());
    }

    private sealed class Scripted033 : Existence033
    {
        private int resultIndex;
        public override Interaction032 SelectInteraction(List<IAnticipation> anticipations) => (Interaction032)Interactions["e1r1"];
        protected override Result GetEnvironmentResult(Experiment experience) => CreateOrGetResult(resultIndex++ == 0 ? "r1" : "r2");
    }

    private sealed class Predictable033 : Existence033
    {
        public List<string> Experiments { get; } = [];

        public override List<IAnticipation> Anticipate() =>
        [
            new Anticipation032((Interaction032)Interactions["e1r2"], 5),
            new Anticipation032((Interaction032)Interactions["e2r2"], 2)
        ];

        protected override Result GetEnvironmentResult(Experiment experience)
        {
            Experiments.Add(experience.GetLabel());
            return CreateOrGetResult("r2");
        }
    }
}
