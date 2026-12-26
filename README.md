# ideal

![CI](https://github.com/cartheur/ideal/actions/workflows/ci.yml/badge.svg?branch=03-constructivist-epistemology)

An ideal algorithm for control in the manner of Cybernetics. This branch contains details of constructivist epistemology.

## Code module

This branch contains the `Existence030`, `Existence031`, `Existence032`, and `Existence033` variants, which extend the examples from the previous branches.

# Section 3: An introduction to constructivist epistemology (theory of knowledge)

The key concept to convey in Section 3 is:

`Cognitive agents must discover, learn, and exploit regularities of interaction.`

_Regularities of interaction_ -- or simply, _regularities_ -- are patterns of interaction that occur consistently. Regularities depend on the coupling between the agent and the environment. That is, they depend both on the structure of the environment and on the possibilities of interaction that the agent has at its disposal.

This statement emanates from Immanuel Kant, whose _Critique of Pure Reason_ and refinements by Arthur Schopenhauer _On the Fourfold Root of the Principle of Sufficient Reason_ and _The World as Will and Representation_, of the proof that cognitive systems can never know "the world as such" but only the world as it appears to them through sensorimotor interactions. For example, in some situations, if you extend your forarm at your elbow repeatedly where you consistently experience the same sensorimotor pattern, you will infer that there is something constant _out there_ -- an environemnt exteral to the self that consistently makes this same sensorimotor pattern possible. Regularities can be experienced through arbitrarily complex _instruments_, which may range from a stick or rope in your hand (depending on your contextual expression) to complex experimental settings such as those used by physicists to interact with _something out there_, phenomena known as electromagnetism.

These philosophical ideas translate into machine intelligence when we acknowledge the fact that knowledge is constructed from regularities of interactions rather than recorded from input data. Designing a system that would construct complete knowledge of the world out there and exploit this model is the lesser-known but more powerful long-term objective. To absorb this problem gradually, Section 3 begins with implementing an agent that can detect simple sequential regularities and exploit them to satisfy its rudimentary motivational system.

## 3.1: Learning regularities of interaction

Figure 3.1 presents the principles of a rudimentary system that learns and exploits two-step regularities of interaction.

![Figure-32](/images/032-1.png)
Figure 3.1: Rudimentary learning of regularities of interaction.

On time step $t$, the agent _enacts_ the interaction $i_t = ⟨e_t,r_t⟩$. Enacting it means experimenting $e_t$ and receiving a result $r_t$ (§2.1). The agent records the two-step sequence $⟨i_t-1,i_t⟩$ made by the previously enacted interaction $i_t-1$ and of $i_t$. The sequence of interactions $⟨i_t-1,i_t⟩$ is called a _composite interaction_. $i_t-1$ is called $⟨i_t-1,i_t⟩$'s _pre-interaction_, and it is called $⟨i_t-1,i_t⟩$'s _post-interaction_. Low-level interactions $i = ⟨e,r⟩$ will be called _primitive interactions_ to differentiate them from composite interactions.

The enacted primitive interaction it activates previously learned composite interactions when it matches their pre-interaction. For example, if $i_t = a$ and if the composite interaction $⟨a,b⟩$ has been learned before time $t$, then the composite interaction $⟨a,b⟩$ is activated, meaning it is recalled from memory. Activated composite interactions propose their post-interaction's experiment, in this case: $b$'s experiment. If the sequence $⟨a,b⟩$ corresponds to a regularity of interaction, then it is probable that the sequence $⟨a,b⟩$ can be enacted again. Therefore, the agent can anticipate that performing $b$'s experiment will likely produce $b$'s result. The agent can thus base its choice of the next experiment on this anticipation.

Note that the enacted primitive interaction it may activate more than one composite interaction, each of them proposing different experiments. We create an interactionally-motivated agent by implementing a decision mechanism that uses the agent's capacity of anticipation to choose experiments that will likely result in interactions that have a positive valence, and avoid experiments that will likely result in interactions that have a negative valence.

## 3.2: Algorithm for learning regularities of interaction

Here is a rudimentary interactionally motivated algorithm that enables the agent to learn and exploit two-step regularities of interaction.

Table 3.1 presents its main loop while Tables 3.2 and 3.3 present subroutines.

In Table 3.1, we chose a set of valences and a particular environment to demonstrate this learning mechanism. The agent is pleased when it receives result `r2`. After the first cycle, the environment returns `r2` when the current experiment differs from the previous one; with two experiments, this requires alternating `e1` and `e2` on successive cycles. The programming activities include examining other environments and valences.

```
Table 3.1: Main loop of an interactionally motivated algorithm that learns two-step sequences of interaction.

01  createPrimitiveInteraction(e1, r1, -1)
02  createPrimitiveInteraction(e1, r2, 1)
03  createPrimitiveInteraction(e2, r1, -1)
04  createPrimitiveInteraction(e2, r2, 1)
05  while()
06     contextInteraction = enactedInteraction
07     anticipations = anticipate(enactedInteraction)
08     experiment = selectExperiment(anticipations)

09     if (experiment = previousExperiment)
10        result = r1
11     else
12        result = r2
13     previousExperiment = experiment

14     enactedInteraction = getInteraction(experiment, result)
15     if (enactedInteraction.valence ≥ 0)
16        mood = PLEASED
17     else
18        mood = PAINED
19     learnCompositeInteraction(contextInteraction, enactedInteraction)
```

Table 3.1, lines 01 to 04 initialize the primitive interactions (similar to §2.3) to specify the agent's preferences. In this particular configuration, interactions whose result is `r1` have a negative valence, and interactions whose result is `r2` have a positive valence. 06: the previously enacted interaction is memorized as the _context interaction_. 07: computes anticipations in the context of the previous enacted interaction. 08: selects an experiment from the anticipations.

Lines 09 to 13 implement the environment. This new environment was designed to demonstrate the benefit of learning two-step regularities of interaction. If the experiment equals the previous experiment then result is `r1`, otherwise the result is `r2`.

Lines 14 to 18: the enacted interaction is retrieved from memory; the agent is pleased if its valence is non-negative (similar to §2.3). Line 19: when a previous interaction exists, the agent records the composite interaction as a tuple `‹contextInteraction, enactedInteraction›` in memory.

Table 3.2 presents a simple version of the `learnCompositeInteraction()`, `anticipate()`, and `selectExperiment()` functions.

```
Table 3.2: Pseudocode of a simple version.

01   function learnCompositeInteraction(contextInteraction, enactedInteraction)
02      compositeInteraction = create new tuple(contextInteraction, enactedInteraction)
03      if compositeInteraction already in the list of known interactions 
04         do nothing
05      else
06         add compositeInteraction to the list of known interactions

10   function anticipate(enactedInteraction)
11      for each interaction in the list of known interactions
12          if interaction.preInteraction = enactedInteraction
13             create new anticipation(interaction.postInteraction)
14      return the list of anticipations

20   function selectExperiment(anticipations)
21      sort the list anticipations by decreasing valence of their proposed interaction.
22      if anticipation[0].interaction.valence ≥ 0
23         return anticipation[0].interaction.experiment
24      else
25         return another experiment than anticipation[0].interaction.experiment
```

The `anticipate()` function checks for known composite interactions whose pre-interactions match the last enacted primitive interaction; we call these the activated composite interactions. A new object, _anticipation_, is created for each activated composite interaction. The activated composite interaction's post-interaction is associated with this anticipation as the anticipation's _proposed interaction_. The `selectExperiment()` function sorts the list of anticipations by decreasing valence of their proposed interaction. It selects the experiment of the highest-valued proposed interaction when its valence is non-negative; otherwise it selects another experiment. Table 3.2 omits the empty-list case: `Existence030` falls back to a primitive interaction when no anticipation is available.

This solution works in a very simple environment that generates no competing anticipations. However, for environments that may generate competing anticipations, we want the agent to be able to balance competing anticipations based on their probabilities of realization. We may have an environment that, in a given context, makes all the four interactions likely to happen but with different probabilities. For example, in the context in which `e1r1` was enacted, both `e1` and `e2` may result sometimes in `r1` and sometimes in `r2`. But, e1 is more likely to result in `r2` than `e2`. To handle this kind of environment, we associate a weight to composite interactions, as shown in Table 3.3.

```
Table 3.3: Pseudocode for weighted anticipations.

01   function learnCompositeInteraction(contextInteraction, enactedInteraction)
02      compositeInteraction = create new tuple(contextInteraction, enactedInteraction)
03      if compositeInteraction already in the list of known interactions 
04         increment compositeInteraction's weight
05      else
06         add compositeInteraction to the list of known interactions with a weight of 1

10   function anticipate(enactedInteraction)
11      for each interaction in the list of known interactions
12         if interaction.preInteraction = enactedInteraction
13            proposedExperiment = interaction.postInteraction.experiment
14            proclivity = interaction.weight * interaction.postInteraction.valence
15            if an anticipation already exists for proposedExperience 
16               add proclivity to this anticipation's proclivity
17            else
18               create new anticipation(proposedExperiment) with proclivity proclivity
19      return the list of anticipations

20   function selectExperiment(anticipations)
21      sort the list anticipations by decreasing proclivity.
22      if anticipation[0].proclivity ≥ 0
23         return anticipation[0].experiment
24      else
25         return another experiment than anticipation[0].experiment
```

The `learnCompositeInteraction()` function either records or reinforces composite interactions. In `Existence031`, each experiment is proposed initially with proclivity zero. For each activated composite interaction, its weight multiplied by the post-interaction's valence is added to the proclivity of the corresponding experiment. The experiment with the highest resulting proclivity is selected. These weights are occurrence counts, and the sum is not a normalized probability estimate. The mechanism can therefore be examined as an accumulated, valence-weighted measure of experience; its behavior in a particular environment requires empirical investigation.

Table 3.3 presents a conceptual selection rule, whereas `Existence031.SelectExperience()` selects the highest-proclivity proposal directly. Since the implementation supplies a zero-proclivity proposal for each available experiment, its default proposals also influence selection when learned contributions are negative.

## 3.3: Implementing learning of regularities of interaction

If you have no interest in programming, you can skip to the next section.

Build and run the Section 3 example with the .NET 10 SDK:

```sh
dotnet build Ideal.sln --configuration Release
dotnet run --project Ideal.csproj --configuration Release --no-build
```

Run the regression tests with their traces and explanations:

```sh
dotnet test Ideal.sln --configuration Release --logger "console;verbosity=detailed"
```

Project 3, files to modify or to add to Project 2:

```
Program.cs ← Uncomment the instructions to instantiate Existence030 or Existence031.
existence / Existence030.cs ← The program that implements the algorithm in Tables 3.1 and 3.2.
existence / Existence031.cs ← The program that implements the algorithm in Tables 3.1 and 3.3.
agent / Anticipation.cs ← An anticipation generated by the method computeAnticipations().
agent / Anticipation030.cs ← A simple anticipation based on the afforded interactions.
agent / Anticipation031.cs ← A more complex anticipation based on weighted composite interactions.
coupling / interaction / Interaction030.cs ← Now, Interactions can be primitive or composite.
coupling / interaction / Interaction031.cs ← Interaction031s have a weight.
```

For Section 3, the programming activities are:

1. Run `Existence030`, the current selection in `Program.cs`, and compare its trace with Table 3.4.
2. Examine its environment rule in `ReturnResult030`. As an optional programming activity, substitute `ReturnResult010` and compare the resulting behavior. This branch implements these environments as methods rather than instantiated environment classes.
3. Change `Program.cs` to instantiate `Existence031`. Its default uses `ReturnResult010`; examine how the learned weights affect its proposals. To try the changing rule in `ReturnResult031`, override `GetEnvironmentResult`, as demonstrated by the changing-environment test.
4. As a further exercise, examine `Existence031` with `ReturnResult030` and compare its behavior with the other environment rules. Verify the resulting traces rather than assuming that a change in environment always produces successful adaptation.

The tests examine `Existence031` in the default environment and in one deterministic run with the changing `ReturnResult031` rule. They do not yet establish its behavior under `ReturnResult030` or its general capacity to adapt across environments. The model's learned composite interactions describe pairs of primitive interactions; environments whose useful regularities require longer histories motivate further investigation in later sections.

## 3.4: Behavioral analysis of a rudimentary constructivist agent

Table 3.4 shows the trace that you should see in your console if you ran Project 3. If you did not run it, refer to the pseudocode in Tables 3.1 and 3.2 to understand this trace.

```
Table 3.4: Activity trace of a rudimentary interactionally motivated regulartity learning agent.

Enacted e1r2,1
0: Pleased
Enacted e1r1,-1
learn e1r2e1r1
1: Pained
Enacted e1r1,-1
learn e1r1e1r1
2: Pained
afforded e1r1,-1
Enacted e2r2,1
learn e1r1e2r2
3: Pleased
Enacted e1r2,1
learn e2r2e1r2
4: Pleased
afforded e1r1,-1
Enacted e2r2,1
learn e1r2e2r2
5: Pleased
```

Your activity, for Section 3, is to understand the trace in Table 3.4. On Cycle 0, why did the agent choose `e1`? Why did it receive `r2`? On Cycle 1, why did it choose `e1` again? Why did it receive `r1`? On Cycle 3, why did it choose `e2` and received `r2`? What will the agent do after cycle 5, and what will be its mood?

In this example, no experiment has been performed before cycle 0. The agent initially chooses `e1`; because it differs from the absence of a previous experiment, the environment returns `r2`. On cycle 1 the agent has no learned sequence to guide its choice, chooses `e1` again, and receives `r1` because the experiment was repeated. After experiencing and recording `e1r1` followed by `e1r1`, the agent can anticipate the painful interaction when `e1r1` is its context. On cycle 3 it chooses the other experiment, `e2`, which produces `r2` because it differs from the previous experiment. The agent records further two-step interactions and, in this deterministic run, continues alternating experiments and receiving pleasing `r2` results after cycle 5.

In the console trace, a `learn` line indicates that the composite interaction was processed; it does not by itself establish that the sequence was new. In the weighted variant, a previously recorded composite interaction is reinforced when the sequence recurs.

The detailed test output prints this trace and its analysis. Weighted-learning tests also check that repeated outcomes change proclivity in the context in which they were learned, and that a different context does not inherit that evidence. In a separate deterministic run, `Existence031` favors `e2` before the environment changes, `e1` during the change, and `e2` again afterwards; the trace shows a painful cycle at each change before the agent responds. This is evidence for that particular run, not a guarantee of adaptation in every environment.

Further tests check how `Existence032` records and incorporates alternate outcomes. `Existence033` exposes two responses for each step: `InteractionMood` is `Pleased` or `Pained` according to valence, while `PredictionMood` is `SelfSatisfied` or `Frustrated` according to whether the intended interaction occurred. Its trace shows both, for example `Pained | SelfSatisfied` for a correctly anticipated painful interaction. The inherited `GetMood()` returns the prediction response for compatibility with the earlier single-mood API.

When four consecutive predictions have been correct, the next selection uses the boredom rule, resets the counter, and marks that step's trace with `Bored`. A controlled test demonstrates a change from `e1` to `e2` at that threshold; when several anticipations exist, the rule chooses the second candidate, which does not necessarily mean a different experiment in every situation. After selection, a correct prediction in that same step increments the counter again. These tests demonstrate the separate responses and selection rule, not a general guarantee that the agent balances motivations successfully. The Section 1 and 2 baseline traces remain regression checks.

### A research question: evidence of emergent behavior

The traces and tests above provide evidence about particular mechanisms and runs. They do not, by themselves, establish that a broader behavior is emergent, that the agent reliably balances its motivations, or that it will adapt in every environment. The relationship between the implemented rules and any behavior characterized as emergent remains a question for further investigation.

A study would first define the behavior of interest, the observations that would support or challenge the proposed interpretation, and the initial conditions. It could then compare the combined system with appropriate controls that isolate valence, prediction and satisfaction, and boredom. Such controls are a proposal for future work; they are not currently exposed as configuration switches. Comparisons across environment rules, changed mappings, and longer sequences would help distinguish behavior observed in one setting from a more general claim. If randomness is introduced, repeated runs and recorded seeds would be needed to examine variability.

The analysis should retain both successes and failures and relate enacted interactions, intended and actual results, valences, satisfaction counts, boredom decisions, and learned weights to the observed choices. The existing output and tests do not yet expose or systematically compare all of these measures. Further instrumentation and controlled experiments are therefore required before drawing a conclusion about emergent behavior.

## 3.5: Selected readings on constructivist epistemology for artificial intelligence

* An excellent introduction to constructivism in artificial intelligence: Riegler A. (2007) The radical constructivist dynamics of cognition. In: Wallace, B. (ed.) The Mind, the Body and the World: Psychology After Cognitivism? Imprint: London, pp. 91-115.
* Unfortunately, the English Wikipedia article on Constructivist epistemology is quite poor as compared to the French article which is excellent. I wonder if that is indicative of the relative weakness of American research in constructivist artificial intelligence. For those who can't read French, I would recommend trying to get a sense of the French article from an automatic translation rather than reading the English article.
* A nice argument in favor of constructivist learning in robotics, which paraphrases Piaget's famous book, is: Ziemke T. (2001). The Construction of 'Reality' in the Robot: Constructivist Perspectives on Situated Artificial Intelligence and Adaptive Robotics. Foundations of Science, special issue on "The Impact of Radical Constructivism on Science", edited by A. Riegler, 2001, vol. 6, no. 1-3: 163-233.
* For those who do read French, I hightly recommend Jean-Louis Le Moigne (1995). Les �pist�mologies constructivistes Que sais-je? Presse Universitaire de France. This short book discusses constructivist epistemology from a philosophical perspective, making it a helpful initial guide to constructivist thought and design.

This ends Section 3.
