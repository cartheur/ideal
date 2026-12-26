# ideal

![CI](https://github.com/cartheur/ideal/actions/workflows/ci.yml/badge.svg?branch=02-interactional-motivation)

An ideal algorithm for control in the manner of Cybernetics. This branch contains details of interactional motivation.

## Code module

This branch contains the module 020 that expands upon the code to create continuity from the previous branch.

# Section 2: An introduction to the sensorimotor paradigm

The key concept to convey in Section 2 is:

`Focus on sensorimotor interactions rather than separating perception from action.`

In Section 1, we saw that the agent's input data should not be confused with the agent's perception. Now, we need to better understand how exactly we should consider the input data. If input data is not perception, then what is it?

The sensorimotor paradigm suggests that input data should be taken in association with output data, by combining both of them into a single entity called a sensorimotor interaction. With the formalism introduced in §1.2, this gives $i = ⟨e,r⟩$: An interaction $i$ is a tuple `⟨experiment, result⟩`.

In his theory of mental development, Jean Piaget coined the term sensorimotor scheme to refer to a pattern of interaction between the agent and its environment. In this model, an interaction is a chunk of data that represents a primitive sensorimotor scheme.

From now on, we use the expression _to enact an interaction_ to refer to performing the experiment and receiving the result that compose a given interaction. The expression _to intend to enact_ interaction $⟨e,r⟩$ means that the agent performs experiment $e$ while expecting result $r$. As a result of this intention, the agent may _actually enact_ interaction $⟨e,r'⟩$ if it receives result $r'$ instead of $r$.

## 2.2: Interactional motivation in agents and robots

The sensorimotor paradigm allows implementing a type of motivation called _interactional motivation_. Using the embodied model introduced on §1.2, Figure 2.2 compares traditional reinforcement learning (left) with interactional motivation (right).

![Figure-22](/images/022-1.png)
Figure 2.2: Interactional motivation (right) compared to traditional reinforcement learning (left).

In reinforcement learning (Figure 2.2/left), the agent receives a reward $r$ that specifies desirable goals to reach. In the case of simulated environments, the designer programs the reward function $r(s)$ as a function of the environment's state. In the case of robots and automata, a "reward button" is pressed either automatically when the goal is reached, or manually by the experimenter to train the automata to reach the goal. The agent's policy is designed to choose actions based on their estimated utility for getting the reward. As a result, to an observer of the agent's behavior, the agent appears motivated to reach the goal defined by the experimenter. For example, to model an agent that seeks food, the designer assigns a positive reward to states of the world in which the agent reaches food.

In interactional motivation (Figure 2.2/right), the agent has no predefined goal to reach. The environment may even lack a state, as discussed in §1.3 and revisted in the next section. However, the agent has predefined interactions that it can enact. The designer may associate a scalar valence $v(i)$ with interactions and design the agent's policy to try to enact interactions that have a positive valence. To model an agent that seeks food, the designer specifies an interaction corresponding to eating -- the experiment of biting with the result of tasting good food -- and assigns a positive valence to this interaction. In doing so, the designer predefines the agent's preferences of interaction without predefining which states or entities of the world constitute food.

Overall, the sensorimotor paradigm allows designing self-motivated agents without modeling the world as a predefined set of states. Instead, the agent is left alone to construct its own model of the world through its individual experience of interaction. Since there is no predefined model of the world, the agent is not bound to a predefined set of goals. For example, it can discover/categorize new edible entities in the world.

Interactional motivation is not the only possible motivational drive for sensorimotor agents. Recall that we introduced the drive to learn to predict the result of experiments in §1.4. Importantly, since there is no data in a sensorimotor agent that directly represents the environment's state, a sensorimotor agent can hardly be pre-programmed to perform a predefined task. If you want them to perform a predefined task, you will have to train them rather than program them.

Since sensorimotor agents in these examples are not programmed to seek predefined goals, the lessons examine their behavior through the interactions they enact. Behavioral analysis can support investigations of emergent cognitive behavior, but the trace of this elementary example alone does not establish emergence or general adaptation. Section 1 introduced behavioral analysis, which the subsequent sections develop further.

## 2.3: Implementation of interactional motivation

Interactional motivation is compatible with the motivation to predict results introduced in §1.3. We can imagine agents implemented with the two motivational principles concurrently. For simplicity, however, the algorithm in Table 2.3 only implements interactional motivation.

```
Table 2.3: Algorithm of a rudimentary interactionally motivated system.

01   createPrimitiveInteraction(e1, r1, -1)
02   createPrimitiveInteraction(e2, r2, 1)
03   experiment = e1
04   While()
05      if (mood = PAINED)
06         experiment = getOtherExperiment(experiment) 
07      if (experiment = e1)
08         result = r1
09      else
10         result = r2        
11      enactedInteraction = getInteraction(experiment, result)
12      if (enactedInteraction.valence ≥ 0)
13         mood = PLEASED
14      else
15         mood = PAINED
16      print experiment, result, mood
```

Table 2.3, line 01: Interaction `⟨e1,r1⟩` is stored in memory and set with a negative valence `(-1)`. 02: Interaction `⟨e2,r2⟩` is stored in memory and set with a positive valence `(1)`. 05–06: If the agent is pained then it picks another experiment. Lines 07 to 10 implement the same environment as in §1.3. Line 11 retrieves the enacted interaction from the experiment and the result. Lines 12 to 15 set the mood to `PLEASED` for a non-negative valence and `PAINED` for a negative valence.

Table 2.3 lists the two interactions that occur in the default environment. The implementation also assigns valences to `e1r2` and `e2r1`, allowing the optional changed-environment exercise to use all four experiment–result combinations.

In this two-experiment example, the agent repeats its experiment after a non-negative interaction and selects the other experiment after a negative interaction. If both enacted interactions are negative, it alternates between the experiments; if a non-negative interaction is reached in this deterministic environment, it continues with that experiment. This is a simple decision rule, not evidence that the agent evaluates every available interaction or will find a pleasing interaction in every environment. Later sections consider more complex behavior.

If you have no interest in programming, then you can skip the rest of this section and proceed to the next.

If you are doing the programming activities, then begin with running Existence020, which implements the algorithm in Table 2.3, and observe that you obtain the trace shown in Table 2.4.

Build and run with the .NET 10 SDK:

```sh
dotnet build Ideal.sln --configuration Release
dotnet run --project Ideal.csproj --configuration Release --no-build
```

Run the Section 1 and Section 2 tests, including their traces and explanations
of what each case demonstrates:

```sh
dotnet test Ideal.sln --configuration Release --logger "console;verbosity=detailed"
```

Project 2 files to modify or to add to Project 1:

```
Program.cs ← Selects Existence020 for this branch.
existence / Existence020.cs ← Overrides Existence010 and implements the algorithm in Table 2.3.
coupling / interaction / Interaction020.cs ← Overrides Interaction010 and adds a valence attribute.
```

Additionally, your programming activity is to modify Existence020.cs so that the agent implements self-satisfaction, as illustrated in §1.3, in addition to interactional motivation.

In a possible combined implementation, the agent could choose experiments that lead to pleasing interactions until it becomes `BORED`, then try another experiment even if that experiment may result in a painful interaction. The baseline trace in Table 2.4 does not include boredom.

You will find that there is not a unique solution to associate these two motivational principles. For example, you will have to choose where the boredom comes from; it may come from enacting always the same interaction or simply from always being pleased. It is likely that different developers will implement different agents that generate different behaviors, and this is perfectly fine. Regardless of your approach, follow the _ideal guideline_: Implement the simplest you can.

Note that it is not necessary to reproduce the hierarchy of classes in a single codebase by combining the branches. You can simply modify your previous version to integrate the changes shown in Project 2, or select each of the branches in VSCode. The hierarchy of classes is done for pedagogical purposes to highlight the changes from one version to the next making knowledge more bit-wise. This incremental approach will be followed throughout the next sections.

## 2.4: Behavioral analysis of an interactionally motivated agent

Table 2.4 shows the trace you should see in the console if you ran Existence020. If you did not run it, you can refer to the pseudocode presented in Table 2.3 to understand this trace.

```
Table 2.4: Activity trace of a rudimentary interactionally motivated agent.

0: e1r1 PAINED
1: e2r2 PLEASED
2: e2r2 PLEASED
3: e2r2 PLEASED
4: e2r2 PLEASED
5: e2r2 PLEASED
6: e2r2 PLEASED
```

For Section 2, your activity is to understand the trace listed in Table 2.4. Why is the agent `PAINED` on Cycle 0? What does the agent do on Cycle 1? What will be the agent's mood after Cycle 6? If we initialize the interaction `e1r1` with a positive valence and re-run the algorithm, what behavior do we obtain?

The test prints and checks the seven cycles above, followed by their analysis in detailed test output. On cycle 0, `e1` produces `r1`; interaction `e1r1` has valence `-1`, so the agent is `PAINED`. On cycle 1, it switches to `e2`, receives `r2`, and is `PLEASED` because `e2r2` has valence `1`. It continues to choose `e2` and remains pleased after cycle 6, provided the environment and valences stay the same.

To explore the final question, construct `new Existence020(e1r1Valence: 1)`: the agent remains with `e1` because its interaction is pleasing. A valence of zero is also pleasing. The tests additionally check two painful interactions, a changed environment result, and the behavior of `Interaction020` itself. This simple policy switches after pain and repeats after pleasure; the combined anticipation and boredom exercise remains open to the learner.

### Optional deeper consideration: changing the environment

The baseline keeps the environment inside `Existence020`, using the result rule inherited from `Existence010`. A software boundary can also be used to explore different environments while keeping the same interaction cycle: the agent initiates an experiment, and the environment returns its result. Separating the code does not make the result a direct representation of the world's state.

For a comparison, replace the `Existence020` construction in `Program.cs` with:

```csharp
IExistence existence = new Existence020(
    environment: new Cartheur.Ideal.Environment.ReversedEnvironment());
```

Run the program again. This optional environment returns `r2` for `e1` and `r1` for `e2`. With the same valences as the baseline, its first cycles are:

```text
0: e1r2 PLEASED
1: e1r2 PLEASED
2: e1r2 PLEASED
```

The agent continues with `e1` because the enacted interaction `e1r2` has positive valence. Compare this with the baseline, where `e1r1` is painful and the agent switches to `e2`. What would happen if the valence of `e1r2` were negative? Try `new Existence020(e1r2Valence: -1, environment: new Cartheur.Ideal.Environment.ReversedEnvironment())` and explain the resulting trace.

In that modified example, `e1r2` and `e2r1` both have negative valence, so the agent alternates between the two experiments and remains `PAINED`. The detailed test output prints and explains both reversed-environment cases.

`IEnvironment` returns a result label for the chosen experiment. The existence looks up its existing result and predefined valenced interaction; it reports an error for an unknown result or interaction instead of inventing a valence. The default construction, `new Existence020()`, retains the original lesson and does not require the optional environment.

## 2.5: Selected readings about the sensorimotor paradigm

For more information about the sensorimotor paradigm, here is a short list of selected readings:

* The wikipedia article on Piaget's theory of cognitive development. Jean Piaget coined the term sensorimotor scheme to refer to an atomic pattern of interaction between a developing infant and the world. His work on developmental psychology and constructivist epistemology is often considered foundational to the sensorimotor approach to artificial intelligence.
* A short paper in which we present interactional motivation: Olivier L. Georgeon, James B. Marshall, and Simon L. Gay (2012). Interactional Motivation in Artificial Systems: Between Extrinsic and Intrinsic Motivation. The 2nd Joint IEEE International Conference on Development and Learning and on Epigenetic Robotics (EPIROB 2012), San Diego, pp. 1-2.
* A famous paper that argues that perceiving the world is to "master the laws of sensorimotor contigencies": O'Regan, K. & Noe, A. (2001). A sensorimotor account of vision and visual consciousness. Behavioral and Brain Sciences, 24(5), 939-1031.

This ends Section 2.
