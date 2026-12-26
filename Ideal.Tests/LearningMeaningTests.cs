using Ideal.Agent;
using Ideal.Coupling;
using Ideal.Coupling.Interaction;
using Ideal.Existence;
using Xunit.Abstractions;

namespace Ideal.Tests;

public sealed class LearningMeaningTests
{
    private readonly ITestOutputHelper output;

    public LearningMeaningTests(ITestOutputHelper output) => this.output = output;

    [Fact]
    public void WeightedLearning_ReinforcesOutcomesOnlyInTheirLearnedContext()
    {
        var existence = new Inspectable031();
        var context = existence.Primitive("e1r1");
        var otherContext = existence.Primitive("e1r2");
        var painful = existence.Primitive("e1r1");
        var pleasing = existence.Primitive("e2r2");

        existence.Record(context, painful);
        existence.Record(context, pleasing);
        existence.Record(context, pleasing);

        existence.Context(context);
        var learned = existence.Anticipate().Cast<Anticipation031>().ToArray();
        int e1 = learned.Single(a => a.GetExperience().GetLabel() == "e1").GetProclivity();
        int e2 = learned.Single(a => a.GetExperience().GetLabel() == "e2").GetProclivity();
        string selected = existence.SelectExperience(learned.Cast<IAnticipation>().ToList()).GetLabel();

        existence.Context(otherContext);
        var unfamiliar = existence.Anticipate().Cast<Anticipation031>().ToArray();
        output.WriteLine("Context e1r1: e1 proclivity {0}, e2 proclivity {1}; selected {2}.", e1, e2, selected);
        output.WriteLine("Context e1r2: {0}", string.Join(", ", unfamiliar.Select(a => a.ToString())));
        output.WriteLine("Analysis: two pleasing e2 outcomes outweigh one painful e1 outcome in the learned context; another context does not inherit that evidence.");

        Assert.Equal(-1, e1);
        Assert.Equal(2, e2);
        Assert.Equal("e2", selected);
        Assert.All(unfamiliar, anticipation => Assert.Equal(0, anticipation.GetProclivity()));
    }

    [Fact]
    public void AlternateOutcomes_ContributeToTheProclivityOfAnIntendedInteraction()
    {
        var existence = new Inspectable032();
        var context = existence.Primitive("e1r1");
        var painful = existence.Primitive("e2r1");
        var pleasing = existence.Primitive("e2r2");
        painful.AddAlternateInteraction(pleasing);

        existence.Record(context, painful);
        existence.Record(context, painful);
        existence.Record(context, pleasing);
        existence.Record(context, pleasing);
        existence.Record(context, pleasing);
        existence.Context(context);

        var anticipations = existence.Anticipate().Cast<Anticipation032>().ToArray();
        int painfulProclivity = anticipations.Single(a => a.GetInteraction() == painful).GetProclivity();
        int pleasingProclivity = anticipations.Single(a => a.GetInteraction() == pleasing).GetProclivity();
        output.WriteLine("Context e1r1: intended e2r1 proclivity {0}; intended e2r2 proclivity {1}.", painfulProclivity, pleasingProclivity);
        output.WriteLine("Analysis: e2r1 combines two painful outcomes (-2) and three recorded pleasing alternate outcomes (+3).");
        Assert.Equal(1, painfulProclivity);
        Assert.Equal(3, pleasingProclivity);
    }

    [Fact]
    public void UnexpectedResult_IsRememberedAsAnAlternateInteraction()
    {
        var existence = new ForcedIntention032();
        TextWriter original = Console.Out;
        using var captured = new StringWriter();
        string mood;
        try
        {
            Console.SetOut(captured);
            mood = existence.Step();
        }
        finally
        {
            Console.SetOut(original);
        }

        var intended = existence.Primitive("e1r2");
        var actual = existence.Primitive("e1r1");
        output.WriteLine("Intended e1r2; {0}; mood: {1}.", captured.ToString().Trim().Replace('\n', ' '), mood);
        output.WriteLine("Analysis: e1 produced r1 instead of the intended r2, so e1r1 is remembered as an alternate of e1r2.");
        Assert.Equal("Pained", mood);
        Assert.Contains(actual, intended.GetAlternateInteractions());
    }

    [Fact]
    public void CombinedMotivation_ChangesChoiceAfterSatisfactionThreshold()
    {
        var existence = new Inspectable033();
        var first = existence.Primitive("e1r2");
        var second = existence.Primitive("e2r2");
        List<IAnticipation> MakeAnticipations() => [new Anticipation032(first, 5), new Anticipation032(second, 2)];

        existence.SetSelfSatisfactionCounter(3);
        var before = existence.SelectInteraction(MakeAnticipations());
        existence.SetSelfSatisfactionCounter(4);
        var after = existence.SelectInteraction(MakeAnticipations());
        int counter = existence.GetSelfSatisfactionCounter();

        output.WriteLine("At satisfaction count 3: {0}; at count 4: {1}; reset count: {2}.", before.GetLabel(), after.GetLabel(), counter);
        output.WriteLine("Analysis: the threshold changes selection from the strongest anticipation to the next candidate and resets the count.");
        Assert.Same(first, before);
        Assert.Same(second, after);
        Assert.Equal(0, counter);
    }

    [Fact]
    public void WeightedAgent_RespondsWhenEnvironmentChangesAndReturns()
    {
        var existence = new ChangingEnvironment031();
        TextWriter original = Console.Out;
        using var captured = new StringWriter();
        try
        {
            Console.SetOut(captured);
            for (int cycle = 0; cycle < 30; cycle++)
            {
                string mood = existence.Step();
                Console.WriteLine("{0}: {1}", cycle, mood);
            }
        }
        finally
        {
            Console.SetOut(original);
        }

        string[] enacted = captured.ToString().Split('\n').Select(line => line.Trim())
            .Where(line => line.StartsWith("Enacted ")).ToArray();
        for (int cycle = 0; cycle < enacted.Length; cycle++)
            output.WriteLine("{0}: {1}", cycle, enacted[cycle]);
        output.WriteLine("Analysis: the environment favors e2 in cycles 0–7, e1 in 8–14, and e2 again from cycle 15.");
        output.WriteLine("In this run, the agent favors e2 before the change, then recovers a pleasing result one cycle after each change.");
        Assert.Equal(30, enacted.Length);
        Assert.All(enacted.Skip(5).Take(3), line => Assert.StartsWith("Enacted e2r2", line));
        Assert.StartsWith("Enacted e2r1", enacted[8]);
        Assert.All(enacted.Skip(9).Take(6), line => Assert.StartsWith("Enacted e1r2", line));
        Assert.StartsWith("Enacted e1r1", enacted[15]);
        Assert.All(enacted.Skip(16).Take(5), line => Assert.StartsWith("Enacted e2r2", line));
    }

    private sealed class Inspectable031 : Existence031
    {
        public Interaction031 Primitive(string label) => (Interaction031)Interactions[label];
        public void Context(Interaction031 interaction) => SetEnactedInteraction(interaction);
        public void Record(Interaction031 context, Interaction031 outcome)
        {
            Context(context);
            LearnCompositeInteraction(outcome);
        }
    }

    private sealed class Inspectable032 : Existence032
    {
        public Interaction032 Primitive(string label) => (Interaction032)Interactions[label];
        public void Context(Interaction032 interaction) => SetEnactedInteraction(interaction);
        public void Record(Interaction032 context, Interaction032 outcome)
        {
            Context(context);
            LearnCompositeInteraction(outcome);
        }
    }

    private sealed class Inspectable033 : Existence033
    {
        public Interaction032 Primitive(string label) => (Interaction032)Interactions[label];
    }

    private sealed class ForcedIntention032 : Existence032
    {
        public Interaction032 Primitive(string label) => (Interaction032)Interactions[label];
        public override Interaction032 SelectInteraction(List<IAnticipation> anticipations) => Primitive("e1r2");
    }

    private sealed class ChangingEnvironment031 : Existence031
    {
        protected override Result GetEnvironmentResult(Experiment experience) => ReturnResult031(experience);
    }
}
