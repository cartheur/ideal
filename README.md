# ideal

![CI](https://github.com/cartheur/ideal/actions/workflows/ci.yml/badge.svg?branch=05-radical-interactionism)

An ideal algorithm for control in the manner of Cybernetics. This branch contains details of radical interactionism.

## Code module

This branch contains `Existence050` and the alternative implementations
`Existence0501` and `Existence0502`, building on the preceding sections. The
principal lesson and maze tests use `Existence050`; the alternatives have
short characterization traces and have not been established as equivalent.

# Section 5: An introduction to radical interactionism

§4.3 introduced three concepts:

1) the _proactive_ and,
2) the _reactive_ parts of the existence, and,
3) the _cognitive coupling_ between them. The cognitive coupling works as a succession of _decision cycles_.

At the beginning of each decision cycle, the proactive part decides on an intended sensorimotor interaction to try to enact with reference to the reactive part. At the end of the decision cycle, the reactive part returns the actually enacted sensorimotor interaction to the proactive part (Figure 4.3).

In Section 5, we redesign the policy coupling (agent/environment) to be more consistent with the cognitive coupling. We replace the concepts of primitive _experiments_ and _results_ with the concepts of primitive _intended interactions_ and _enacted interactions_. We call this change the _Radical Interactionism_ (RI) conceptual commitment. Figure 5.1 compares the RI model with the embodied model introduced in §1.2 that we have been using thus far.

![Figure-51](/images/051-1.png)
Figure 5.1: From embodiment (left) to radical interactionism (right).

There are several differences in terminology between the embodied model (Figure 5.1-left) and the RI model (Figure 5.1-right). The agent's output data has been renamed $i$ for _intended interaction_ instead of $e$ for _experiment_. The agent's input data has been renamed $e$ for _enacted interaction_ instead of $r$ for _result_. Besides the terminology, the only formal difference is that the agent's output data and the agent's input data now belong to the same set $I$ instead of two different sets $E$ and $R$. This means that the primitive data of the model is only of one kind: sensorimitor interactions. This is the key concept of RI and of Section 5:

`Use sensorimotor interactions as primitives of the model.`

Model primitives are analogous to a mathematical system's primitives, which are used in axioms and theorems to define more complex structures, but which are themselves undefined within the system. Traditional cognitive models take _percepts_ and _actions_ as primitive notions. We, in the previous sections, took _experiments_ and _results_ as primitive notions, and derived the notion of _sensorimotor interaction_ from them. The RI conceptual commitment implies an inversion of this reasoning, taking instead _interactions_ as the primitive notions and deriving _experiments_ and _results_ from interactions.

In §4.4, we already introduced the problem of constructing experiments and results from interactions. RI generalizes this idea by removing primitive experiments and results from the model, and considering all experiments and results as abstract. This generalization will simplify our algorithms and help us address the programming problems pending in §4.5. RI will also impact the way we design developmental robots as we are going to see in §5.3.

Figure 5.1-right presents the RI process in a similar way as the sensorimotor process in §2.1 and the cognitive coupling process in §4.3. At the beginning of cycle $t$, the agent chooses an intended primitive interaction it to enact on the environment. The attempt to enact it may change the environment or not. At the end of cycle $t$, the agent receives the enacted primitive interaction $e_t$. If $e_t = i_t$, then we consider the agent's enaction as a success. If $e_t ≠ i_t$, then we consider the agent's attempt to enact it as a failure.

As an example, the primitive interaction $i_t$ may correspond to actively feeling (through touching) an object in front of the agent, involving both a movement and a sensory feedback. The tentative enaction of $i_t$ may indeed result in feeling an object, in which case $e_t = i_t$. It may, however, result in feeling nothing if there is no object in front of the agent. In this case the enacted interaction $e_t$ corresponds to a different interaction: moving while feeling nothing. The agent constructs knowledge about its environment and organizes its behavior through regularities observed in the sequences of enacted interactions.

In Section 6, we will rely on RI to move us toward designing agents that can learn spatio-sequential regularities of interaction instead of only-sequential regularities as we have been doing thus far. We will achieve this by designing a cognitive architecture that can localize enacted interactions in space.

Overall, RI helps better understand embodiment and sensorimotor learning by placing interactions at the core of the model, as these theories recommend. This helps us address the constuctivist learning problem of constructing knowledge of reality from regularities of sensorimotor interactions.

## 5.2: Recursive learning with radical interactionism

### Implementation checkpoint

The current default program runs `Existence050` with `Environment050`. Run
`dotnet run --configuration Release` for its 20 decision cycles, or
`dotnet run --configuration Release -- --maze` to run the maze instead. Use
`dotnet test Ideal.sln --configuration Release --logger "console;verbosity=detailed"`
for the tests and their accompanying analyses. In the deterministic default
trace, a composite formed from experienced interactions is selected and enacted
at iteration 7; at iteration 8 its first component fails and enaction is
interrupted. An experiment records that alternative outcome, and a controlled
test shows how an alternative can alter contextual anticipation.

These observations characterize the implemented mechanism in a particular
environment. They do not establish that the agent identifies a gap in its
representation, proposes an action to repair it, or exhibits general emergent
adaptation. Those remain questions for further experimental design, including
controls and alternative environments. In the 20-decision maze test, the agent
learns and re-enacts a move–turn composite, but also later bumps into a wall.
A separate controlled test supplies contrasting sensory memories and shows that
they can change the chosen interaction. Because those memories are supplied,
the test does not show that the agent learned active perception autonomously.
See [Section 5 test analysis](SECTION-5-ANALYSIS.md) for output and limitations.

Radical interactionism models the policy coupling, i.e., the agent/environment coupling in the same way as the cognitive coupling, e.g., the proactive/reactive coupling presented in §4.3, by using intended interactions and enacted interactions. This unification of the model helps better understand recursive self-programming. Figure 5.2 illustrates this recursivity.

![Figure-52](/images/052-1.png)
Figure 5.2: Recursive learning in radical interactionism.

At the beginning of decision cycle $t_d$ (dashed loop in Figure 5.2), the agent's decisional mechanism chooses the intended composite interaction $i_{cd}$ from amongst the set $C_d$ of composite interactions known at time $t_d$. The enaction of $i_{cd}$ consists of trying to enact the $k$ primitive interactions $i_{p1} ... i_{pk}$ that constitute $i_{cd} one after another (solid loops). If the enaction of $i_{pj}$ fails ($e_{pj} ≠ i_{pj}$) then the enaction of $i_{cd}$ is interrupted. The decisional mechanism then receives the actually enacted composite interaction $e_{cd}$ corresponding to the sequence $⟨e_{p1}, . . . , e_{pj}⟩, j ≤ k$. From the perspective of the decisional mechanism, $e_{cd}$ thus seems to be enacted as a single interaction in a virtual "environment known by the agent at time $t_d$" (dashed-line box). Because the primitive loop (plain line) and the decisional loop (dashed line) use the same entities (interactions), the learning mechanism that applies to the primitive loop can apply in the same way to the decisional loop, which allows recursive learning of increasingly complex composite interactions.

Because learned composite interactions depend on experience, different agents
may develop different interaction histories and make different decisions. The
theory of enaction interprets such individual histories in terms of sense-making
(see §4.7). Claims about free will are philosophical interpretations, not
conclusions established by the code or these tests.

### Deeper consideration: from a representational gap to an interaction proposal

Section 4 introduced a possible role for an abstract experiment beyond naming
an already experienced sequence: it could be the agent's own proposal for
addressing a gap in its representation. On this view, the agent would identify
an unresolved possibility in a context, construct an intended interaction
from its interaction history, attempt to enact it, and use the outcome to
revise later proposals. The experimenter would specify the primitive
interaction interface and environment, but would not supply the completed
candidate sequence as the agent's proposal.

Radical interactionism provides a way to express this possibility. The proposed
candidate is an intended interaction; the environment returns an enacted
interaction; and any difference between them can be retained as an alternative
outcome of the abstract experiment. Contextual anticipations can then take
remembered interactions and their valences into account. Because intended and
enacted interactions share the same kind of representation, the question can
be considered for learned composites as well as primitive interactions.

These ingredients do not by themselves implement the proposed process. In the
current program, composites are constructed from previously enacted
interactions and may subsequently be selected. A mismatch can be recorded and
can influence a later anticipation, but it does not automatically identify a
representational gap or cause the agent to construct a new candidate. An
unexpected outcome, uncertainty, and an absent representation are distinct
possibilities; an investigation must define which one constitutes the gap and
how it produces a proposal. A mismatch need not be a gap, and a gap need not
first appear as a mismatch.

The Section 5 tests illustrate parts of this account without assuming the
missing mechanism. The default trace shows an experience-derived composite
being selected and later interrupted; a controlled test shows that different
sensory contexts can change a choice when relevant memories are supplied. To
test gap-directed proposal itself, future experiments must specify an observable
gap, show that the agent constructs and proposes a candidate in response to it,
and compare the outcome with a suitable control that lacks the proposed
mechanism. The trace, any improvement, and disconfirming cases should all be
reported. Until then, this remains a research hypothesis rather than an
established explanation of the present agent.

## 5.3: A radical interactionist program

By building upon the self-programming architecture presented in Figure 4.3, Figure 5.3 presents the architecture of a developmental program based on RI.

![Figure-53](/images/053-1.png)
Figure 5.3: Architecture of a developmental program based on radical interactionism. The dashed arrows between the program and the physical world do not represent data transfer but physical effects.

Figure 5.3 modifies Figure 4.3 to incorporate RI: now, the coupling between the agent and the environment (Line 2) uses primitive interactions instead of experiments and results. In the case of a simulated environment, the designer designs the environment (below Line 2) to process _intended primitive interactions_ and to return _enacted primitive interactions_ illustrated in the implementation in §5.8.

If we developed an agent in a simulated environment that we then want to use to control an automata in the real world, we would retain all the program above Line 2 (since this is the agent), and modify the program below Line 2 to command the actuators and to read the sensors of the robot. The program below Line 2, thus, implements the _interface_ between the agent and the physical world. Developers may feel confused when programming the interface because they are used to thinking of the _sensor data_ as the _robot's perception_, and of the _actuator commands_ as the _robot's actions_, rather than thinking in terms of primitive interactions as RI recommends.

To understand how to program the interface, we must reject the idea that the robot "receives data from the physical world"; from where and by what would such data be sent anyway? Instead, the physical world simply has an effect on sensors, which modifies variables in the program. Interpreting the value of these variables as "data received from the physical world" is a choice that we do not make in the developmental approach.

In the developmental approach, the designer decides what primitive interactions will be available to the robot and programs the interface to control the enaction of these primitive interactions. The interface commands the actuators and reads the sensors until an end condition is reached. When an end condition is reached, the enaction is stopped, and the interface computes the enacted interaction on the basis of conditions that happened during the enaction, according to the designer's specifications. Video 5.3 illustrates this in an example.

[VIDEO](https://www.youtube.com/watch?v=t1RO5S4mBEY)
Video 5.3: Developmental e-puck robot implementing a self-programming algorithm.

Now there exist three levels of coupling:

* The _cognitive coupling_ in which the robot's decisions are made (Line 1 in Figure 5.3). We expect this coupling to evolve as the program develops, to allow the program to make increasingly intelligent decisions.
* The _policy coupling_ at the level of which the program's policy is carried out (Line 2 in Figure 5.3). This coupling is defined by the set of primitive interactions specified by the designer of the program. It is determined by the interface program and by the actuators and sensors of the program. It is not intended to change during the program's life.
* The _physical coupling_ between the program and the physical world (dashed arrows at the bottom of Figure 5.3). This coupling is determined by the laws of physics and by the motors and sensors. It can be continuous as opposed to discrete, noisy, and complex.

The interface hides the complexity of the physical coupling for the agent's policy. The policy can, thus, control programs in an environment as complex as the physical world. The physical world in Video 5.3 was limited to an e-puck robot in a box, but it could have been arbitrarily more complex. For example, it could have included any kind of object. Those objects would just have appeared to the robot as walls, as long as it had no other way of interacting with them.

Still, the question of designing robots that can manage more complex interactions remains. In particular, this robot has no notion of space; it learns regularities in time but not in space. Section 6 will address the problem of managing more complex interactions in space and learning more sophisticated behaviors.

This example also raises again the question of how to design a developmental program to perform a specific task. As introduced in §2.2, a developmental program has no internal data generated by a direct function of the state of the world, which the designer could exploit to program the program for performing a specific task. Instead, a developmental program can be considered as an animal that has predefined tastes and drives, and that you must train if you want it to perform a specific task. The issue of training a developmental agent will be addressed in §5.5.

## 5.4: Implementing radical interactionism

Table 5.4 presents our radical interactionist algorithm, by introducing a few modifications in our previous algorithms of §4.3. These modifications have impacts on the `learn()` and `anticipate()` functions. The participants interested in programming will find the details in §5.7.

```
Table 5.4: Radical interactionist algorithm.

001   i1 = createPrimitiveInteraction("i1", -1)
002   i2 = createPrimitiveInteraction("i2", 1)
003   i3 = createPrimitiveInteraction("i3", -1)
004   i4 = createPrimitiveInteraction("i4", 1)
      ... Other interactions afforded by the agent/environment coupling
      
005   constructExperiment(i1)
006   constructExperiment(i3)
      ... Other experiments constructed by default
       
007   while()
008      anticipations = anticipate()
009      experiment = selectExperiment(anticipations)
010      intendedInteraction = experiment.intendedInteraction()
011      enactedInteraction = enact(intendedInteraction)
012      learn()
013      if (enactedInteraction.valence ≥ 0)
014         mood = PLEASED
015      else
016         mood = PAINED

101   function enact(intendedInteraction)
102      if intendedInteraction.isPrimitive 
103         return environment.enact(intendedInteraction)
104      else
105         enactedPreInteraction = enact(intendedInteraction.preInteraction)
106         if (enactedPreInteraction ≠ intendedInteraction.preInteraction)
107            return enactedPreInteraction
108         else
109            enactedPostInteraction = enact(intendedInteraction.postInteraction)
110            return getOrLearn(enactedPreInteraction, enactedPostInteraction)
```

Table 5.4, Lines 001 to 004: Now, primitive interactions are created as primitive objects rather than being the product of experiments and results. Lines 005 and 006: Default experiments are created as secondary constructs from primitive interactions. Default experiments generate initial anticipations that can be picked by default when the agent begins.

Lines 007 to 016: The main loop is the same as in §4.3.

Lines 101 to 110: The `enact()` function is identical to that in §4.3, except for Line 103, which calls the `enact(primitiveInteraction)` method of the environment. The `enact(primitiveInteraction)` method replaces the previous `GiveResult(experiment)` method; it tries to enact the primitive interaction in the environment and returns the actually enacted interaction. Participants interested in programming will find an environment implemented with this principle in §5.8.

The next video explains and illustrates how this algorithm works.

## 5.5: Demonstrating the emergence of perception and action from interaction

Instead of using plain-text traces to analyze the agent's activity as done in the previous sections, examine the details presented in Video 5.5.

Video 5.5 presents an interpretation of active perception as the agent finds
regularities of interaction and programs itself. This developmental account
considers perception as a functional adaptation rather than merely an
interpretation of input data. The local tests do not independently establish
the emergence of active perception in the demonstration or this implementation.

Video 5.5 also presents a summary explanation of our fully recursive self-programming algorithm based upon Figure 4.2 and the evolution of work. The experiment was designed to demonstrate this recursivity by offering hierarchical regularities of interaction in the policy coupling between the agent and the environment.

[VIDEO](https://www.youtube.com/watch?v=LVZ0cPpmSu8)
Video 5.5: Demonstrating the emergence of active perception from regularities of interaction.

The proposed account is that the agent learns to use sensorimotor interactions
with slightly negative valence to identify contexts in which it can enact
strongly positive interactions and avoid strongly negative ones. Testing this
account requires observing the learned use of sensing and comparing outcomes
with appropriate controls.

You can also play with the online demo in this section: [Small Loop](http://liris.cnrs.fr/ideal/demo/small-loop/). It allows you to remodel the environment by changing walls into empty cells and vice versa by clicking on the grid. If you rerun the agent in a different environment, you will observe that it may learn different behaviors. This is because it may program itself differently depending on its individual experience. This training effect, made possible by self-programming, is also shown in this video.

At the end of Section 5, participants interested in programming to reproduce this experiment with the algorithm provided in §5.8.

## 5.6: Selected readings on radical interactionism

* This paper is recommended as an introduction to cognitive architectures, the topic that will be addressed in Section 6. It gives a comprehensive overview of the subject and presents challenges that remain. One serious limitation of this review is that it does not list ontogenetic development as one of these challenges. Sun (2004) Desiderata for Cognitive Architectures Philosophical psychology, 17(3).
* An article that reports the experiments shown in Video 5.3 and Video 5.5. Georgeon, Wolf, & Gay (2013). An Enactive Approach to Autonomous Agent and Robot Learning. IEEE Third Joint International Conference on Development and Learning and on Epigenetic Robotics (EPIROB2013). Osaka, Japan.
* The Radical Interactionism is a quite new approach that raises debates and questions.

If you have no interest in programming, then you may stop here. If you have an interest in programming, you can find the self-programming RI algorithm below.

## 5.7: More algorithms to implement radical interactionism

Radical interactionism implies a conceptual inversion of the roles of interactions and experiments. There are no _concrete_ experiments that the environment can process. Instead, the environment can only process primitive interactions, and all experiments are _abstract_.

Like in the algorithm in §4.4 and the code in §4.5, experiments have an _intended interaction_. When the agent chooses an experiment to perform, it tries to enact this experiment's intended interaction.

Now, experiments also have a list of _enacted interactions_. When the enacted interaction differs from the intended interaction, the enacted interaction is added to the experiment's list of enacted interactions. As a result, the next time the agent considers choosing this experiment, it can anticipate this possible outcome among others, and balance its decision on the basis of these different anticipations. Table 5.7 reports the algorithm that implements this mechanism.

```
Table 5.7: constructing and exploiting experiments from interactions.

101   Learn()
102      if enactedInteraction ≠ intendedInteraction
103         experiment.addEnactedInteraction(enactedInteraction)
104      superInteraction = learnCompositeInteraction(previousEnactedInteraction, enactedInteraction)
105      learnCompositeInteraction(previousSuperInteraction, enactedInteraction)
106      learnCompositeInteraction(previousSuperInteraction.preInteraction, superInteraction)

201   Anticipate()
202      activatedInteractions = getActivatedInteractions()
203      for each activatedInteraction in activatedInteractions
204         proclivity = activatedInteraction.weight * activatedInteraction.postInteraction.valence
205         addAnticipation(activatedInteraction.postInteraction.experiment, proclivity) 
206      for each anticipation in anticipations
207         for each interaction in anticipation.experiment.enactedInteractions
208            for each activatedInteraction in activatedInteractions
209               if interaction = activatedInteraction.postInteraction	
210                  proclivity = activatedInteraction.weight * interaction.valence
211                  anticipation.addProclivity(proclivity)
212      return anticipations
```

Lines 102 and 103: If the enacted interaction is not the intended interaction, add the enacted interaction to the experiment's list of enacted interactions.

Lines 104 to 106: Learn the three higher-level composite interactions as explained in Figure 4.4.

Lines 201 to 212: Anticipation combines contributions from activated intended
interactions and remembered alternative outcomes. The implementation uses
interaction weight multiplied by valence; these scores are not calibrated
probabilities of the outcomes. As discussed in §5.2, recording and anticipating
an alternative may be relevant to a future gap-directed proposal mechanism, but
does not itself construct such a proposal.

## 5.8: Implementation of radical interactionist agents

Project 5 implements the algorithm described in §5.4 and §5.7 to let you run your first fully recursive RI agent.

The original exercise proposes using `EnvironmentMaze` to investigate behavior
similar to Video 5.5. The current default is `Environment050`; the maze is not
yet validated as a reproduction of that demonstration. The relationship
between any observed trace and active perception requires further investigation.

Project 5: modified or new files since Project 4.

```
Program.cs ← Change to instantiate Existence050.
existence / Existence050.cs ← The main loop of the algorithm.
coupling / Experiment050.cs ← Now, an Experiment has a list of enacted interactions.
environment / Environment.cs ← The interface for the environments.
environment / Environment050.cs ← A new implementation of Environment040.
environment / EnvironmentMaze.cs ← The Maze environment.
```

An extension of the Section 5 programming activity is to run `Existence050` in
the maze and analyze its trace against explicit behavioral criteria. This is
not yet a validated reproduction of the behavior in Video 5.5.

Project 5 could also be used to replicate our various demonstrations as they are shown in Video 4.1, Video 5.3, and Video 5.5. However, you would have to reimplement the corresponding environments or program. The section below provides, nonetheless, a few indications on how to proceed, in case you would like to do it:

1. Video 4.1 was recorded using revision 238 of the Vacuum Environment Project, and revision 313 of the Ernest Agent Project. To replicate these demonstrations, checkout these two revisions in VSCode. Include the Ernest project in the Java Build Path of the Vacuum project. Run the Program.cs class of the Vacuum Project.

2. You can also replicate the demonstrations in Video 4.1 using Project 5 in the Vacuum Environment. In Project 5, create the `EnvironmentVacuum238` class as an implementation of the Environment interface. Implement the `Environment­Vacuum238.enact(intended­Interaction)` method so that it calls revision 238 of the Vacuum Project to execute the intended interaction in the Vacuum Environment and to return the enacted interaction.

3. You can also replicate the demonstration in Video 5.3 using Project 5. Create the `EnvironmentRobot` class as an implementation of the Environment interface. Implement the `EnvironmentRobot.enact(intendedInteraction)` method to control the enaction of the primitive interactions by activating motors and reading sensors, and to return the actually enacted interaction. Recall the discussion on how to implement a robot interface in §5.3.

4. You can replicate the demonstration in Video 5.5 using revision 203 of the [Vacuum Environment Project](https://code.google.com/archive/p/vacuum-sg-continuum/), and revision 296 of the [Ernest Agent Project](https://github.com/OlivierGeorgeon/ernest).

5. You can also replicate the demonstration in Video 5.5 using the Ernest Project in the [NetLogo](https://ccl.northwestern.edu/netlogo/) environment. Follow the instructions provided on the Online Demonstration Page. You can also re-implement our [NetLogo extension](https://code.google.com/archive/p/imos-netlogo/) to use Project 5.

Note that the Ernest project was a previous version of the algorithm which no longer complies with the notation and vocabulary used in this course. You may, thus, have difficulties to find your way around it. Be  aware that the Vacuum Environment was developed anarchically over the years to test various experiments as they went. It is not a standardized environment and you may find it abhorrent.

## 5.9: From interaction learning to a cognitive architecture

The longer-term goal of this course can be stated as follows: to develop an
agent that constructs and revises its own useful understanding of the world
from motivated interactions, and uses that understanding to propose and enact
increasingly appropriate interactions in new situations. This is a research
direction, not an outcome that the present implementation has established.

Sections 1–5 have provided a foundation for investigating that goal. The
Section 5 agent can retain sequences of enacted interactions, select and
recursively enact learned composites, record unexpected outcomes, and use
remembered outcomes in context-sensitive anticipation. The tests demonstrate
these mechanisms in particular settings. The maze trace shows a learned
move–turn sequence being re-enacted and later interrupted by a bump; the
sensory-context comparison shows how a choice can change when relevant
memories are supplied. Neither observation establishes general adaptation or
the autonomous learning of active perception. The evidence and its limits are
discussed in [Section 5 test analysis](SECTION-5-ANALYSIS.md).

Section 4 also proposed that an abstract experiment might be the agent's own
candidate for addressing a gap in its representation. Section 5 expresses
both the intended candidate and its outcome as interactions, providing a
common vocabulary for investigating that possibility. The present agent does
not yet identify a defined gap or generate a candidate in response to one:
its composites are constructed from previously enacted interactions, and a
mismatch alone is not evidence of gap-directed proposal.

Section 6 extends the question from sequential to spatio-sequential learning.
Its proposed developmental cognitive architecture combines the sequential
system with short-term spatial memory relative to the agent. It considers how
interactions observed in overlapping regions might be grouped into bundles,
and how spatial and sequential knowledge might jointly inform behavior
selection. Such bundles are intended to support the agent's construction of
practical categories grounded in its own interactions, rather than to provide
direct knowledge of entities' intrinsic nature.

Thus, Section 5 establishes interaction-based learning as a foundation;
Section 6 asks how to organize and extend it toward spatially grounded
knowledge. Section 6 presents a conceptual architecture and does not provide
an implementation in this repository. Spatial memory, interaction bundling,
and any connection to gap-directed proposals remain to be designed and tested.

This ends Section 5.
