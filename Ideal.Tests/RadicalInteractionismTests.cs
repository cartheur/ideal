using Ideal.Agent;
using Ideal.Coupling;
using Ideal.Coupling.Interaction;
using Ideal.Existence;
using Ideal.Environment;
using Xunit.Abstractions;

[assembly: CollectionBehavior(DisableTestParallelization = true)]

public class RadicalInteractionismTests(ITestOutputHelper output)
{
    [Fact]
    public void ExperienceDerivedSequenceIsSelectedAndItsFailureRecorded()
    {
        var existence = new Existence050();
        var original = Console.Out;
        using var trace = new StringWriter();
        try
        {
            Console.SetOut(trace);
            for (int step = 0; step < 9; step++)
                Console.WriteLine($"Iteration {step}: {existence.Step()}");
        }
        finally { Console.SetOut(original); }

        var text = trace.ToString();
        output.WriteLine(text);
        output.WriteLine("Analysis: Iterations 0–6 form and reinforce interactions from experience. " +
            "At iteration 7 the agent selects and successfully enacts a learned composite; " +
            "at iteration 8 its first component fails and the composite is interrupted. " +
            "This deterministic trace demonstrates recursive selection and interruption, " +
            "not gap detection or general emergent adaptation.");
        Assert.Contains("Intended <e1r2e1r1>", text);
        Assert.Contains("Enacted <e1r2e1r1>", text);
        Assert.Contains("Intended <e1r2e1r1> valence 0 weight 1\nEnacted e1r1", text.Replace("\r\n", "\n"));
        var composite = existence.AddOrGetCompositeInteraction(
            existence.AddOrGetPrimitiveInteraction("e1r2", 1),
            existence.AddOrGetPrimitiveInteraction("e1r1", -1));
        var experiment = (Experiment050)composite.GetExperience();
        Assert.Contains(experiment.GetEnactedInteractions(), i => i.GetLabel() == "e1r1");
    }

    [Fact]
    public void AlternativeOutcomeChangesContextualProclivityOnce()
    {
        var existence = new InspectableExistence();
        var context = existence.AddOrGetPrimitiveInteraction("context", 0);
        var intended = existence.AddOrGetPrimitiveInteraction("intended", 2);
        var alternative = existence.AddOrGetPrimitiveInteraction("alternative", -1);
        var experiment = existence.AddOrGetAbstractExperience(intended);
        existence.AddOrGetAndReinforceCompositeInteraction(context, intended);
        existence.AddOrGetAndReinforceCompositeInteraction(context, alternative);
        existence.SetContext(context);
        var before = Proclivity(existence, experiment);
        experiment.AddEnactedInteraction(alternative);
        experiment.AddEnactedInteraction(alternative);
        var after = Proclivity(existence, experiment);
        output.WriteLine($"Context: {context.GetLabel()}; intended: {intended.GetLabel()}; alternative: {alternative.GetLabel()}");
        output.WriteLine($"Proclivity before: {before}; after recording alternative twice: {after}; recorded alternatives: {experiment.GetEnactedInteractions().Count}");
        output.WriteLine("Analysis: With the same activated memories, the recorded alternative contributes its weight times valence (1 × -1). " +
            "Recording the same interaction twice does not double-count it. This controlled comparison characterizes anticipation, not candidate generation.");
        Assert.Equal(2, before);
        Assert.Equal(1, after);
        Assert.Single(experiment.GetEnactedInteractions());
    }

    [Fact]
    public void ContrastingSensedContextsCanChangeTheSelectedInteraction()
    {
        var existence = new InspectableMaze();
        var clear = existence.AddOrGetPrimitiveInteraction("-f", -1);
        var wall = existence.AddOrGetPrimitiveInteraction("-t", -1);
        var move = existence.AddOrGetPrimitiveInteraction(">t", 5);
        var bump = existence.AddOrGetPrimitiveInteraction(">f", -10);
        var experiment = existence.AddOrGetAbstractExperience(move);
        experiment.AddEnactedInteraction(bump);
        existence.AddOrGetAndReinforceCompositeInteraction(clear, move);
        existence.AddOrGetAndReinforceCompositeInteraction(wall, bump);
        var original = Console.Out;
        using var trace = new StringWriter();
        Experiment clearChoice, wallChoice;
        int clearScore, wallScore;
        try
        {
            Console.SetOut(trace);
            existence.SetContext(clear);
            clearScore = Proclivity(existence, experiment);
            clearChoice = existence.SelectExperience(existence.Anticipate());
            Console.WriteLine($"Clear context: move proclivity {clearScore}, selected {clearChoice.GetLabel()}");
            existence.SetContext(wall);
            wallScore = Proclivity(existence, experiment);
            wallChoice = existence.SelectExperience(existence.Anticipate());
            Console.WriteLine($"Wall context: move proclivity {wallScore}, selected {wallChoice.GetLabel()}");
        }
        finally { Console.SetOut(original); }
        output.WriteLine(trace.ToString());
        output.WriteLine("Analysis: The same stored interactions are compared under two controlled sensory contexts. " +
            "A remembered successful move contributes +5 after clear sensing, whereas the associated bump contributes -10 after wall sensing. " +
            "The selected experiment changes accordingly. These memories were supplied by the test: this demonstrates a possible mechanism, " +
            "not that the maze agent independently learned active perception or that sensing improved its performance.");
        Assert.Equal(5, clearScore);
        Assert.Equal(-10, wallScore);
        Assert.Same(experiment, clearChoice);
        Assert.NotSame(experiment, wallChoice);
    }

    private static int Proclivity(Existence050 existence, Experiment050 experiment) =>
        existence.Anticipate().Cast<Anticipation031>().Single(a => ReferenceEquals(a.GetExperience(), experiment)).GetProclivity();

    [Fact]
    public void MazeSensingDoesNotMoveAndForwardStopsAtWall()
    {
        var existence = new Existence050();
        var maze = new EnvironmentMaze(existence);
        var trace = new StringWriter();
        var original = Console.Out;
        var labels = new List<string>();
        try
        {
            Console.SetOut(trace);
            foreach (var label in new[] { "-t", "-t", ">t", ">t", ">t", ">t" })
            {
                var enacted = maze.Enact(existence.AddOrGetPrimitiveInteraction(label, 0));
                labels.Add(enacted.GetLabel());
                Console.WriteLine($"Intended {label}; enacted {enacted.GetLabel()}");
            }
        }
        finally { Console.SetOut(original); }
        output.WriteLine(trace.ToString());
        output.WriteLine("Analysis: Repeated forward sensing reports empty space while the displayed position remains fixed. " +
            "Three forward interactions reach the end of the corridor; the fourth reports a bump at the wall. " +
            "This checks one corridor, not every orientation or a demonstration of learned navigation.");
        Assert.Equal(new[] { "-f", "-f", ">t", ">t", ">t", ">f" }, labels);
        var boards = trace.ToString().Replace("\r\n", "\n").Split("Intended ");
        Assert.Contains("x   vx", boards[0]);
        Assert.Contains("x   vx", boards[1]);
    }

    [Fact]
    public void MazeTurnAndSideSensingRespectOrientation()
    {
        var existence = new Existence050();
        var maze = new EnvironmentMaze(existence);
        var trace = new StringWriter();
        var original = Console.Out;
        var labels = new List<string>();
        try
        {
            Console.SetOut(trace);
            foreach (var label in new[] { "^t", "-t", "\\t", "/t", ">t", "vt", "-t" })
            {
                var enacted = maze.Enact(existence.AddOrGetPrimitiveInteraction(label, 0));
                labels.Add(enacted.GetLabel());
                Console.WriteLine($"Intended {label}; enacted {enacted.GetLabel()}");
            }
        }
        finally { Console.SetOut(original); }
        output.WriteLine(trace.ToString());
        output.WriteLine("Analysis: Turning left from south faces the eastern wall: forward and left sensing report walls, " +
            "right sensing reports the open southern corridor, and moving forward bumps. Turning right restores " +
            "the original orientation and forward sensing again reports open space. This is a local orientation check.");
        Assert.Equal(new[] { "^t", "-t", "\\f", "/t", ">f", "vt", "-f" }, labels);
    }

    [Fact]
    public void MazeSensesEachDirectionWithoutMoving()
    {
        var existence = new Existence050();
        var maze = new EnvironmentMaze(existence);
        var trace = new StringWriter();
        var original = Console.Out;
        var observed = new List<string>();
        try
        {
            Console.SetOut(trace);
            foreach (var direction in new[] { "south", "east", "north", "west" })
            {
                foreach (var label in new[] { "-t", "\\t", "/t" })
                {
                    var actual = maze.Enact(existence.AddOrGetPrimitiveInteraction(label, 0));
                    observed.Add(actual.GetLabel());
                    Console.WriteLine($"Facing {direction}, intended {label}, enacted {actual.GetLabel()}");
                }
                maze.Enact(existence.AddOrGetPrimitiveInteraction("^t", 0));
            }
        }
        finally { Console.SetOut(original); }
        output.WriteLine(trace.ToString());
        output.WriteLine("Analysis: At the initial cell, south and west are open; north and east are walls. " +
            "Sensing in all four orientations reports the corresponding relative neighbors, and the agent remains in the same cell. " +
            "This verifies local sensor geometry, not all maze positions.");
        Assert.Equal(new[] { "-f", "\\f", "/t", "-t", "\\f", "/t", "-t", "\\t", "/f", "-f", "\\t", "/f" }, observed);
        var boards = trace.ToString().Replace("\r\n", "\n").Split('\n').Where(line => line.Length == 6 && line[0] == 'x');
        Assert.Equal(16, boards.Count(line => line is "x   vx" or "x   >x" or "x   ^x" or "x   <x"));
    }

    [Fact]
    public void MazeAgentLearnsAndAttemptsAnObservedComposite()
    {
        var existence = new ExistenceMaze();
        var original = Console.Out;
        using var trace = new StringWriter();
        try
        {
            Console.SetOut(trace);
            for (var cycle = 0; cycle < 20; cycle++)
                Console.WriteLine($"Iteration {cycle}: {existence.Step()}");
        }
        finally { Console.SetOut(original); }
        var text = trace.ToString();
        output.WriteLine(text);
        output.WriteLine("Analysis: In this deterministic 20-decision maze run, the agent learns and later selects " +
            "the move-then-turn composite <>t^t>. It successfully enacts it and later encounters a bump " +
            "when attempting the same composite. Individual primitive outcomes are printed above, " +
            "including those inside composites. This single run does not establish that sensing causes " +
            "better navigation or demonstrates active perception; comparison with controlled alternatives is required.");
        var learned = text.IndexOf("learn <>t^t>", StringComparison.Ordinal);
        var selected = text.IndexOf("Intended <>t^t>", StringComparison.Ordinal);
        Assert.True(learned >= 0 && selected > learned);
        Assert.Contains("Enacted <>t^t>", text);
        Assert.Contains("Maze intended >t; enacted >f", text);
        Assert.Contains("Iteration 19:", text);
    }

    [Fact]
    public void StringEnvironmentDistinguishesFeelingFromStepping()
    {
        var existence = new StringExistence();
        var initialProposals = existence.Anticipate().Cast<Anticipation031>().Select(a => ((Experiment050)a.GetExperience()).GetIntendedInteraction()!.GetLabel()).ToArray();
        var feel = existence.AddOrGetPrimitiveInteraction("-t", -4);
        var step = existence.AddOrGetPrimitiveInteraction(">t", 4);
        var downFeel = existence.Enact(feel);
        var downStep = existence.Enact(step);
        var upFeel = existence.Enact(feel);
        var repeatedFeel = existence.Enact(feel);
        var upStep = existence.Enact(step);
        output.WriteLine($"Available intended interactions: {string.Join(", ", initialProposals)}");
        output.WriteLine($"Feel downhill: {downFeel.GetLabel()}; step downhill: {downStep.GetLabel()}; feel uphill twice: {upFeel.GetLabel()}, {repeatedFeel.GetLabel()}; step uphill: {upStep.GetLabel()}");
        output.WriteLine("Analysis: Feeling preserves position and returns a feeling interaction, while stepping advances and returns a step interaction. " +
            "The test checks the first two transitions in the fixed string; it does not establish learned use of sensing.");
        Assert.Equal(new[] { ">t", "-t", "it" }, initialProposals);
        Assert.Equal(new[] { "-f", ">f", "-t", "-t", ">t" }, new[] { downFeel, downStep, upFeel, repeatedFeel, upStep }.Select(i => i.GetLabel()));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public void AlternateImplementationsProduceLearnedInteractions(int implementation)
    {
        Existence050 existence = implementation == 1 ? new Existence0501() : new Existence0502();
        var original = Console.Out;
        using var trace = new StringWriter();
        try
        {
            Console.SetOut(trace);
            for (var cycle = 0; cycle < 6; cycle++)
                Console.WriteLine($"Iteration {cycle}: {existence.Step()}");
        }
        finally { Console.SetOut(original); }
        output.WriteLine(trace.ToString());
        output.WriteLine($"Analysis: Existence050{implementation} enacts interactions and forms at least one composite in these six decisions. " +
            "This short characterization does not establish equivalence to Existence050, effective use of alternatives, or general adaptation.");
        Assert.Contains("learn <", trace.ToString());
        Assert.Contains("Iteration 5:", trace.ToString());
    }

    private sealed class InspectableExistence : Existence050
    {
        public void SetContext(Interaction040 interaction) => SetEnactedInteraction(interaction);
    }

    private sealed class StringExistence : Existence050
    {
        protected override IEnvironment CreateEnvironment() => new EnvironmentString(this);
    }

    private sealed class InspectableMaze : ExistenceMaze
    {
        public void SetContext(Interaction040 interaction) => SetEnactedInteraction(interaction);
    }
}
