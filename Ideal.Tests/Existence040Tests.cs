using Ideal.Agent;
using Ideal.Coupling;
using Ideal.Coupling.Interaction;
using Ideal.Existence;
using Xunit.Abstractions;

namespace Ideal.Tests;

public sealed class Existence040Tests
{
    private readonly ITestOutputHelper output;

    public Existence040Tests(ITestOutputHelper output) => this.output = output;

    [Fact]
    public void PrimitiveEnaction_ReturnsTheActualInteraction()
    {
        var existence = new Inspectable040();
        var intended = existence.Primitive("e1r2");
        var actual = existence.Enact(intended);

        output.WriteLine("Intended: {0}; enacted: {1}.", intended.GetLabel(), actual.GetLabel());
        output.WriteLine("Analysis: the environment determines the result; an intended result is not guaranteed.");
        Assert.Equal("e1r1", actual.GetLabel());
    }

    [Fact]
    public void CompositeEnaction_ExecutesBothPartsWhenTheFirstMatches()
    {
        var existence = new Inspectable040();
        var intended = existence.AddOrGetCompositeInteraction(existence.Primitive("e1r1"), existence.Primitive("e1r2"));
        var actual = existence.Enact(intended);

        output.WriteLine("Intended: {0}; enacted: {1}.", intended.GetLabel(), actual.GetLabel());
        output.WriteLine("Analysis: e1r1 matches the intended first interaction; the second e1 then yields r2 and completes the sequence.");
        Assert.Same(intended, actual);
        Assert.Equal(0, actual.GetValence());
    }

    [Fact]
    public void CompositeEnaction_StopsWhenTheFirstPartDoesNotMatch()
    {
        var existence = new Inspectable040();
        var intended = existence.AddOrGetCompositeInteraction(existence.Primitive("e1r2"), existence.Primitive("e2r1"));
        var actual = existence.Enact(intended);

        output.WriteLine("Intended: {0}; enacted before interruption: {1}.", intended.GetLabel(), actual.GetLabel());
        output.WriteLine("Analysis: the first result differs from the intended interaction, so the second experiment is not enacted.");
        Assert.Equal("e1r1", actual.GetLabel());
        Assert.Equal("e1", existence.GetPreviousExperience().GetLabel());
        Assert.Null(existence.Penultimate());
    }

    [Fact]
    public void CompositeEnaction_RecordsTheActualSequenceWhenTheSecondPartDiffers()
    {
        var existence = new Inspectable040();
        var intended = existence.AddOrGetCompositeInteraction(existence.Primitive("e1r1"), existence.Primitive("e1r1"));
        var actual = existence.Enact(intended);

        output.WriteLine("Intended: {0}; actual sequence: {1}.", intended.GetLabel(), actual.GetLabel());
        output.WriteLine("Analysis: the first e1 yields r1 as intended, but the second yields r2; the actual composite records both outcomes.");
        Assert.Equal("<e1r1e1r2>", actual.GetLabel());
        Assert.NotSame(intended, actual);
        Assert.Equal(0, actual.GetValence());
    }

    [Fact]
    public void NestedCompositeEnaction_ExecutesPrimitiveInteractionsInOrder()
    {
        var existence = new Inspectable040();
        var inner = existence.AddOrGetCompositeInteraction(existence.Primitive("e1r2"), existence.Primitive("e2r1"));
        var intended = existence.AddOrGetCompositeInteraction(existence.Primitive("e1r1"), inner);
        var actual = existence.Enact(intended);

        output.WriteLine("Intended and enacted: {0}.", actual.GetLabel());
        output.WriteLine("Analysis: the composite recursively enacts e1r1, then the nested sequence e1r2 followed by e2r1.");
        Assert.Same(intended, actual);
        Assert.Equal(-1, actual.GetValence());
        Assert.Equal("e2", existence.GetPreviousExperience().GetLabel());
    }

    [Fact]
    public void RepeatedCompositeLearning_ReinforcesOneRememberedSequence()
    {
        var existence = new Inspectable040();
        var pre = existence.Primitive("e1r1");
        var post = existence.Primitive("e1r2");
        var first = existence.AddOrGetAndReinforceCompositeInteraction(pre, post);
        var second = existence.AddOrGetAndReinforceCompositeInteraction(pre, post);

        output.WriteLine("Sequence: {0}; weight after two occurrences: {1}.", second.GetLabel(), second.GetWeight());
        output.WriteLine("Analysis: repeated occurrences reinforce the same composite interaction rather than creating duplicate memories.");
        Assert.Same(first, second);
        Assert.Equal(2, second.GetWeight());
    }

    [Fact]
    public void LearnedComposite_IsActivatedByItsContext()
    {
        var existence = new Inspectable040();
        var context = existence.Primitive("e1r1");
        var learned = existence.AddOrGetAndReinforceCompositeInteraction(context, existence.Primitive("e2r2"));
        existence.SetContext(context);
        var activated = existence.GetActivatedInteractions();
        existence.SetContext(existence.Primitive("e1r2"));
        var otherContext = existence.GetActivatedInteractions();

        output.WriteLine("Context: {0}; learned: {1}; activated: {2}.", context.GetLabel(), learned.GetLabel(), string.Join(", ", activated.Select(i => i.GetLabel())));
        output.WriteLine("With context e1r2, the same sequence is not activated.");
        output.WriteLine("Analysis: a learned sequence is activated when its pre-interaction matches the current context.");
        Assert.Contains(learned, activated);
        Assert.DoesNotContain(learned, otherContext);
        Assert.True(learned.GetExperience().IsAbstract());
        Assert.Same(learned, learned.GetExperience().GetIntendedInteraction());
    }

    [Fact]
    public void InitialAnticipations_RetainDistinctExperiments()
    {
        var existence = new Inspectable040();
        var proposals = existence.Anticipate().Cast<Anticipation031>().ToArray();

        output.WriteLine("Initial proposals: {0}", string.Join(", ", proposals.Select(p => p.GetExperience().GetLabel())));
        output.WriteLine("Analysis: the two primitive experiments are separate choices before sequences have been learned.");
        Assert.Equal(["e1", "e2"], proposals.Select(p => p.GetExperience().GetLabel()));
    }

    [Fact]
    public void FailedAbstractEnaction_RecordsTheActualResultOfTheSelectedExperiment()
    {
        var existence = new ForcedAbstract040();
        var intended = existence.AddOrGetCompositeInteraction(existence.Primitive("e1r2"), existence.Primitive("e2r1"));
        existence.Proposed = intended.GetExperience();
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

        var recorded = existence.GetEnactedInteraction();
        output.WriteLine("Intended: {0}; recorded abstract interaction: {1}; mood: {2}.", intended.GetLabel(), recorded.GetLabel(), mood);
        output.WriteLine("Analysis: the first primitive outcome is e1r1, so enaction stops and that outcome is recorded as the abstract experiment's result.");
        Assert.Equal("<E1R2E2R1|E1R1>", recorded.GetLabel());
        Assert.Same(existence.Proposed, recorded.GetExperience());
        Assert.Equal("E1R1>", recorded.GetResult().GetLabel());
        Assert.Equal("Pained", mood);
        Assert.Equal("e1", existence.GetPreviousExperience().GetLabel());
        Assert.Null(existence.Penultimate());
    }

    [Fact]
    public void DecisionCycle_LearnsThenSelectsAndEnactsAComposite()
    {
        IExistence existence = new Existence040();
        TextWriter original = Console.Out;
        using var captured = new StringWriter();
        try
        {
            Console.SetOut(captured);
            for (int cycle = 0; cycle < 8; cycle++)
            {
                string mood = existence.Step();
                Console.WriteLine("{0}: {1}", cycle, mood);
            }
        }
        finally
        {
            Console.SetOut(original);
        }

        string trace = captured.ToString();
        output.WriteLine(trace);
        output.WriteLine("Analysis: this run learns <e1r2e1r1>, later proposes its abstract experiment, and enacts that sequence on decision 7.");
        output.WriteLine("This provides evidence of sequence re-enaction in this deterministic run, not general proof of emergent behavior.");
        int learned = trace.IndexOf("learn <e1r2e1r1>", StringComparison.Ordinal);
        int enacted = trace.IndexOf("Enacted <e1r2e1r1>", StringComparison.Ordinal);
        Assert.True(learned >= 0 && enacted > learned);
        Assert.Contains("propose <E1R2E1R1|", trace);
        Assert.Contains("7: Pleased", trace);
    }

    [Fact]
    public void DecisionCycle_RecordsLongerRunForBehavioralAnalysis()
    {
        IExistence existence = new Existence040();
        TextWriter original = Console.Out;
        using var captured = new StringWriter();
        var moods = new List<string>();
        try
        {
            Console.SetOut(captured);
            for (int cycle = 0; cycle < 26; cycle++)
                moods.Add(existence.Step());
        }
        finally
        {
            Console.SetOut(original);
        }

        string[] enacted = captured.ToString().Split('\n').Select(line => line.Trim())
            .Where(line => line.StartsWith("Enacted ")).ToArray();
        for (int cycle = 0; cycle < enacted.Length; cycle++)
            output.WriteLine("{0}: {1}; {2}", cycle, enacted[cycle], moods[cycle]);
        output.WriteLine("Analysis: on decisions 23–25, learned composite sequences are enacted; each has aggregate valence zero.");
        output.WriteLine("The Pleased mood is assigned to that aggregate and does not mean every primitive interaction was pleasing.");
        output.WriteLine("This finite trace is evidence for this run only; it does not establish sustained adaptation or emergence.");
        Assert.Equal(26, enacted.Length);
        Assert.StartsWith("Enacted <e2r1e2r2> valence 0", enacted[23]);
        Assert.StartsWith("Enacted <e1r1e1r2> valence 0", enacted[24]);
        Assert.StartsWith("Enacted <e2r1e2r2> valence 0", enacted[25]);
        Assert.All(moods.Skip(23), mood => Assert.Equal("Pleased", mood));
    }

    private class Inspectable040 : Existence040
    {
        public Interaction040 Primitive(string label) => (Interaction040)Interactions[label];
        public void SetContext(Interaction040 interaction) => SetEnactedInteraction(interaction);
        public object Penultimate() => GetPenultimateExperience();
    }

    private sealed class ForcedAbstract040 : Inspectable040
    {
        public Experiment040? Proposed { get; set; }
        public override List<IAnticipation> Anticipate() =>
            [new Anticipation031(Proposed ?? throw new InvalidOperationException("Set the intended abstract experiment before stepping."), 1)];
    }
}
