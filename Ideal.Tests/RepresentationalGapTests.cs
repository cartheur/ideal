using Ideal.Agent;
using Ideal.Coupling.Interaction;
using Ideal.Existence;
using Xunit.Abstractions;

namespace Ideal.Tests;

/// <summary>Characterizes the existing mechanisms relevant to the gap-driven proposal hypothesis.</summary>
public sealed class RepresentationalGapTests
{
    private readonly ITestOutputHelper output;

    public RepresentationalGapTests(ITestOutputHelper output) => this.output = output;

    [Fact]
    public void InitialContext_OffersPrimitiveExperimentsBeforeAnyCompositeIsLearned()
    {
        var existence = new Inspectable040();
        var proposals = existence.Anticipate().Cast<Anticipation031>().ToArray();

        output.WriteLine("Initial proposals: {0}", string.Join(", ", proposals.Select(p => p.GetExperience().GetLabel())));
        output.WriteLine("Analysis: before interaction, the available proposals are the two predefined primitive experiments.");
        output.WriteLine("This observation does not establish that the agent detects or responds to a representational gap.");
        Assert.Equal(["e1", "e2"], proposals.Select(p => p.GetExperience().GetLabel()));
        Assert.All(proposals, p => Assert.False(((Ideal.Coupling.Experiment040)p.GetExperience()).IsAbstract()));
    }

    [Fact]
    public void ExperiencedSequence_IsConstructedAndLaterEnactedWithoutAProvidedSequence()
    {
        var existence = new Inspectable040();
        TextWriter original = Console.Out;
        using var captured = new StringWriter();
        var enacted = new List<string>();
        try
        {
            Console.SetOut(captured);
            for (int cycle = 0; cycle < 8; cycle++)
            {
                string mood = existence.Step();
                var interaction = existence.GetEnactedInteraction();
                enacted.Add(interaction.GetLabel());
                output.WriteLine("{0}: {1}; {2}", cycle, interaction.GetLabel(), mood);
            }
        }
        finally
        {
            Console.SetOut(original);
        }

        var learned = existence.Interaction("<e1r2e1r1>");
        output.WriteLine("Analysis: the sequence was constructed from experienced interactions and later enacted as an abstract experiment; the test supplied no sequence.");
        output.WriteLine("The observation demonstrates re-enaction in this run, not a causal account of gap detection or general emergence.");
        Assert.Equal("<e1r2e1r1>", enacted[7]);
        Assert.Same(learned, existence.GetEnactedInteraction());
        Assert.True(learned.GetExperience().IsAbstract());
        Assert.Same(learned, learned.GetExperience().GetIntendedInteraction());
        Assert.Contains("propose <E1R2E1R1|", captured.ToString());
    }

    [Fact]
    public void FailedReenaction_IsRecordedAndAffectsTheProposalInItsContext()
    {
        var existence = new Inspectable040();
        TextWriter original = Console.Out;
        using var captured = new StringWriter();
        Interaction040 successful;
        Interaction040 failure;
        Interaction040 transition;
        bool failureActivated;
        int before;
        int after;
        try
        {
            Console.SetOut(captured);
            for (int cycle = 0; cycle < 8; cycle++)
                existence.Step();

            successful = existence.GetEnactedInteraction();
            var experiment = successful.GetExperience();
            var previousSuper = existence.GetLastSuperInteraction();
            // Hold the explicit context fixed for the before/after comparison.
            existence.SetLastSuperInteraction(null);
            before = existence.Anticipate().Cast<Anticipation031>()
                .Single(p => p.GetExperience() == experiment).GetProclivity();
            existence.SetLastSuperInteraction(previousSuper);

            existence.Step();
            failure = existence.GetEnactedInteraction();
            transition = existence.Interaction("<" + successful.GetLabel() + failure.GetLabel() + ">");
            existence.SetContext(successful);
            existence.SetLastSuperInteraction(null);
            failureActivated = existence.GetActivatedInteractions().Contains(transition);
            after = existence.Anticipate().Cast<Anticipation031>()
                .Single(p => p.GetExperience() == experiment).GetProclivity();
        }
        finally
        {
            Console.SetOut(original);
        }

        output.WriteLine("Successful interaction: {0}; subsequent recorded outcome: {1}.", successful.GetLabel(), failure.GetLabel());
        output.WriteLine("Recorded context/outcome: {0}; weight {1}; proposal proclivity before {2}, after {3} (same context, no super-context).", transition.GetLabel(), transition.GetWeight(), before, after);
        output.WriteLine("Analysis: an unexpected outcome is associated with the selected abstract experiment and contributes negative evidence in the recorded context.");
        output.WriteLine("This does not show that the failure caused a new gap-directed proposal; that mechanism remains to be specified.");
        Assert.Equal("<e1r2e1r1>", successful.GetLabel());
        Assert.Equal("<E1R2E1R1|E1R1>", failure.GetLabel());
        Assert.Same(successful.GetExperience(), failure.GetExperience());
        Assert.Same(successful, transition.GetPreInteraction());
        Assert.Same(failure, transition.GetPostInteraction());
        Assert.Equal(1, transition.GetWeight());
        Assert.Equal(-1, failure.GetValence());
        Assert.True(failureActivated);
        Assert.True(after < before);
    }

    private sealed class Inspectable040 : Existence040
    {
        public Interaction040 Interaction(string label) => (Interaction040)Interactions[label];
        public void SetContext(Interaction040 interaction) => SetEnactedInteraction(interaction);
    }
}
