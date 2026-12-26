# ideal

![CI](https://github.com/cartheur/ideal/actions/workflows/ci.yml/badge.svg?branch=01-embodied-paradigm)

### -----   *I*mplementation of *DE*velopment*A*l *L*earning    -----


An _ideal_ algorithm for intuitive control in the manner of Cybernetics - specifically W. Ross Ashby in _Design for a Brain_, 2nd Edition, 1960.

This branch contains the foundational module. Where we start is the concept of the _embodied paradigm_.

Be forwarned that it is not _exactly_ like reinforcement learning, a shade that yields significantly different effects.

## Table of Contents

This wiki is organized into seven separate sections that have a code repository for each part. The subseqeunt four have code that builds upon the previous section as concepts are added together. This is a better approach than presenting everything at once because it is very easy to get lost in contemplating the meaning expressed by the algorithm and its program. Therefore, each of the seven sections appear in branches to this repository and by procedually navigating to each, you will obtain the knowledge of the ideal system.

* 01-embodied-paradigm
* [02-interactional-motivation](https://github.com/cartheur/ideal/tree/02-interactional-motivation)
* [03-constructivist-epistemology](https://github.com/cartheur/ideal/tree/03-constructivist-epistemology)
* [04-self-programming](https://github.com/cartheur/ideal/tree/04-self-programming)
* [05-radical-interactionism](https://github.com/cartheur/ideal/tree/05-radical-interactionism)
* [06-cognitive-architectures](https://github.com/cartheur/ideal/tree/06-cognitive-architectures)
* [07-research-pathway](https://github.com/cartheur/ideal/tree/07-research-pathway)

It is strongly recommended to fully understand each section before moving on to the next.

## Code module

Below you will find a description of the code base where and how to begin programming the _ideal_ algorithm in its entirety by building intellectual concepts of how and _why_ it works as it does.

# Section 1: An introduction to the embodied paradigm

The primary "take home" message that establishes the paradigm is:

`Do not consider the agent's input data as the agent's perception of its environment.`

The agent is not a passive observer of reality, but rather constructs a perception of reality through active interaction. The term _embodied_ means that the agent must be a part of reality for this active interaction to happen.

Those of you who have a background in cognitive science or psychology are probably already familiar with this idea theoretically. In Section 1, however, we wish to introduce how this idea translates into the practical design of artificial agents, robots, and automata that are, in essence, a running program executed on computer hardware.

## 1.2: Agent, robot, and automata design according to the embodied paradigm

The embodied paradigm suggests shifting perspective from:
- the traditional view in which the agent interprets input data as if it represented the environment (Figure 1.2/left),
to:
- the embodied view in which the agent constructs a perception of the environment through the active experience of interaction (Figure 1.2/right).

![Figure-12](/images/012-1.png)
Figure 1.2: Embodied model (right) compared to the traditional model (left). In the traditional model, the cycle conceptually starts with observing the environment (black circle on the environment) and ends by acting on the environment (black arrow on the environment). In the embodied model, the cycle conceptually starts with the agent performing an experiment (black circle on the agent), and ends by the agent receiving the result of the experiment (black arrow on the agent).

Most representations of the cycle agent/environment do not make explicit the conceptual starting point and end point of the cycle. Since the cycle revolves indefinitely, why should we care anyway?

We should care because, depending on the conceptual starting and end points, we design the agent's algorithm, the robot's sensors, or the simulated environment differently.

In the traditional view, we design the agent's input, called observation $o$ in Figure 1.2/left, as if it represented the environment's state. In the case of simulated environments, we implement $o$ as a function of $s$, where $s$ is the state of the environment, as $o = f(s)$ in Figure 1.2/left. In the case of automata, we process the sensor data as if it represented the state of the real world, even though this state is not accessible. This is precisely what the embodied paradigm suggests to avoid because it amounts to considering the agent's input as a representation of the world.

In the embodied view, we design the agent's input, called result $r$ in Figure 1.2/right, as a result of an experiment initiated by the agent. In simulated environments, we implement $r$ as a function of the experiment and of the state $r = f (e,s)$ in Figure 1.2/right. In a given state of the environment, the result may vary according to the experiment. We may even implement environments that have no state, as is propopsed in the next section. When designing robots and automata (those kinds of programs in Smart Cities), we process the sensor data as representing the result of an experiment initiated by the system.

## 1.3: Agent implementation according to the embodied paradigm

Table 1.3 presents the algorithm of a rudimentary embodied system.

```
Table 1.3: Algorithm of a rudimentary embodied system.

01   experiment = e1
02   Loop(cycle++)
03      if (mood = BORED)
04         selfSatisfiedDuration = 0
05         experiment = pickOtherExperiment(experiment)
06      anticipatedResult = anticipate(experiment)
07      if (experiment = e1)
08         result = r1
09      else
10         result = r2
11      recordTuple(experiment, result)
12      if (result = anticipatedResult)
13         mood = SELF-SATISFIED
14         selfSatisfiedDuration++
15      else
16         mood = FRUSTRATED
17         selfSatisfiedDuration = 0
18      if (selfSatisfiedDuration > 3)
19         mood = BORED
20      print cycle, experiment, result, mood
```

Table 1.3, Lines 03 to 05: if the agent is `BORED`, it picks another experiment arbitrarily from amongst the predefined list of experiments at its disposal. Line 06: the `anticipate(experiment)` function searches memory for a previously learned tuple that matches the chosen experiment, and returns its result as the next anticipated result. Lines 07 to 10 implement the environment: `e1` always yields `r1` and other experiments always yield `r2`. Line 11: the agent records (posits) the tuple `⟨experiment, result⟩` into memory. Lines 12 to 17: if the result was anticipated correctly then the agent is `SELF-SATISFIED`, otherwise it is `FRUSTRATED`. Lines 18 and 19: if the agent has been self-satisfied for too long -- arbitrarily set to three cycles -- then it becomes `BORED`.

Notably, this system implements a single program called _Existence_ which does not explicitly differentiate the agent from the environment. Lines 07 to 10 are considered the environment, and the other lines the agent. The environment does not have a state, as promised in the previous section.

If you have no interest in programming, then you can skip the rest of this section and proceed to the next.

If you an have interest in programming, but do not wish to do the optional programming activities, it is recommended you browse through Project 1 below, just to get a sense of the meaning inherent in the code.

If you wish to do the optional programming activities, then your activity for Section 1 is to install Project 1 in your favorite development environment -- any IDE, for example VSCode, and run it. You should get a trace similar to that shown in the subsequent section.

To install Project 1, clone this repository using the command `git clone https://github.com/cartheur/ideal`. Note that it is on the `01-embodied-paradigm` branch.

Build and run Project 1 with the .NET 10 SDK:

```
dotnet build Ideal.sln --configuration Release
dotnet run --project Ideal.csproj --configuration Release --no-build
```

Run the tests and display each iteration of the documented trace:

```
dotnet test Ideal.sln --configuration Release --logger "console;verbosity=detailed"
```

Project 1:

```
Program.cs
existence / Existence.cs
existence / Existence010.cs ← the main program that implements the algorithm in Table 1.3.
coupling / Experiment.cs
coupling / Result.cs
coupling / interaction / Interaction.cs ← a tuple ‹experiment, result› is called an interaction.
coupling / interaction / Interaction010.cs
```
## 1.4: Behavioral analysis of an embodied system based on its activity trace

Table 1.4 shows the trace checked by the test and printed by the program for its first 11 cycles. If you did not run it, review the algorithm presented in the previous section to understand the trace.

```
Table 1.4: activity trace of a rudimentary embodied system.

0: e1r1 FRUSTRATED
1: e1r1 SELF_SATISFIED
2: e1r1 SELF_SATISFIED
3: e1r1 SELF_SATISFIED
4: e1r1 BORED
5: e2r2 FRUSTRATED
6: e2r2 SELF_SATISFIED
7: e2r2 SELF_SATISFIED
8: e2r2 SELF_SATISFIED
9: e2r2 BORED
10: e1r1 SELF_SATISFIED
```

Your activity, for Section 1, is to understand the trace in Table 1.4. What does `e1r1` mean on Cycle 0? Why is the agent `FRUSTRATED` on Cycles 0 and 5? Why is it `BORED` on Cycle 4? Why is it not `FRUSTRATED` on Cycle 10?

The test verifies this trace, including the return to the first experiment. With the detailed test command above, the trace appears under `Standard Output Messages`; the test run reports two passing tests.

- **Cycle 0:** `e1r1` means experiment `e1` produced result `r1`. The agent has no previous result for `e1` to anticipate, so it is `FRUSTRATED` and records the interaction.
- **Cycles 1–4:** The agent anticipates `r1` correctly. After four consecutive correct anticipations, it becomes `BORED` on cycle 4.
- **Cycle 5:** Boredom causes the agent to switch to `e2`. Its result, `r2`, has not yet been learned for that experiment, so the agent is `FRUSTRATED` and records the interaction.
- **Cycles 6–9:** The agent correctly anticipates `r2` four times and becomes `BORED` again.
- **Cycle 10:** The agent switches back to `e1` and correctly anticipates `r1` from its earlier interaction. It is `SELF_SATISFIED`, demonstrating that the interaction was retained.

This trace demonstrates anticipation, memory, and boredom in the embodied model. It does not yet demonstrate the valence-driven motivation introduced in Section 2.

### Preparing for Section 2

Section 2 builds on the interaction `⟨experiment, result⟩` by assigning it a valence: a negative valence is painful, while zero or positive valence is pleasing. Its introductory example uses that valence to select experiments; it does not combine valence with Section 1's anticipation and boredom in the baseline algorithm. The Section 2 programming activity invites the learner to combine those motivational principles, and allows more than one solution.

When moving to the `02-interactional-motivation` branch, first verify its documented trace and the effect of changing an interaction's valence. Keep the Section 1 trace as a regression check where the earlier implementation is retained, and treat the combined-motivation activity as an exercise rather than an assumed baseline behavior.

## 1.5: Readings about the embodied paradigm

For more information about the embodied paradigm, here is a short list of selected readings:

The Wikipedia article on Embodied Cognition.
* Georgeon & Cordier (2014). Inverting the interaction cycle to model embodied agents. Fifth International Conference on Biologically Inspired Cognitive Architectures (BICA2014). Boston.

This paper develops the same ideas as this section in a deeper and more academic form. It will also point you to other classical references in the domain of developmental learning.
* A book often considered as one of the founding references for embodied cognition: Varela, Thompson, and Rosch (1991). The Embodied Mind: Cognitive Science and Human Experience Cambridge, MA: The MIT Press.

In contrast, here is the famous book that you do NOT need to read, but it is interesting.

* Russell and Norvig's Artificial Intelligence: A Modern Approach is arguably the first book everybody interested in AI should acquire for their library.

You will find that it is at odds with the embodied paradigm by page iv (of the preface) where it posits "_the problem of AI is to describe and build agents that receive percepts from the environment and perform actions_" - if you don't see the conflict, please read §1.2 again.

This ends Section 1.
