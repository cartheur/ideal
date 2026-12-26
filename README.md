# ideal

CI: No code on this branch.

An ideal algorithm for control in the manner of Cybernetics. This last section discussed different kinds of reseach pathways forward.

## Code module

There are no code modules for this branch.

# Section 7: Research pathway to developmental artificial intelligence

The approach presented throughout this wiki suggests considering an intelligent system as a cognitive coupling between proactive and reactive components. We seek to design this cognitive coupling to generate a stream of data that represents increasingly intelligent behavior. We summarize this research approach with the following key concept:

`Design a cognitive coupling capable of generating an increasingly intelligent stream of activity as it develops.`

This research endeavor entails two difficulties:
* designing an increasingly intelligent developmental cognitive coupling, and,
* analyzing the stream of data that it generates to assess its level of intelligence.

## The present foundation and the research objective

The longer-term objective is to develop an agent that constructs and revises
useful understanding from its own motivated interactions, and uses that
understanding to propose and enact increasingly appropriate interactions in
new situations. This is a research objective, not a result established by the
current repository.

The Section 5 implementation provides a tested foundation: it learns and
re-enacts interaction sequences, records alternative outcomes, and uses
remembered interactions in contextual anticipation in the tested cases. The
maze trace and the controlled sensory-context comparison illustrate these
mechanisms, but do not establish autonomous active perception or general
adaptation. Section 6 proposes an architecture with agent-relative spatial
memory and interaction bundles; its architecture is not implemented on that
documentation-only branch. This branch is likewise documentation-only.

One question carried forward from Section 4 is whether an agent can identify a
gap in its representation and propose an interaction to address it. The
existing sequence-learning and outcome-recording mechanisms do not themselves
implement this capability. The distinction between an observed mismatch, an
explicitly defined gap, and a candidate proposed in response to that gap must
be preserved in any evaluation.

## Designing increasingly intelligent developmental cognitive coupling

You may have noticed that we have been designing the proactive and reactive components of the cognitive coupling in parallel. Figure 7.1 recapitulates the progressive improvement of this design over time.

![Figure-71](/images/071-1.png)
Figure 7.1: Pathway to designing increasingly intelligent developmental cognitive couplings.

In Section 1, we began with a very simple coupling (`Existence010` in Figure 7.1). We simply illustrated the fact that the proactive part of this coupling, then called _the agent_, had no direct access to the state of the reactive part, then called the _environment_.

In Section 3, we reached a more complex cognitive coupling `Existence030` in which the reactive part offered simple sequential regularities, and the proactive part discovered, memorized, and exploited these regularities to satisfy inborn preferences. The cognitive coupling and the policy coupling where still superposed: We still considered the proactive component as being the agent and the reactive component as being the environment.

In Section 5, the proactive component was able to construct new kinds of intentions (_composite interactions_) during runtime `Existence050`. The reactive component was able to carry out these new kinds of intentions using a function called the Enacter in Figure 5.3 (renamed as the _Sequential Controller_ in Figure 7.1). At this point, the distinction between the agent and the environment (_policy coupling_) no longer coincided with the distinction between the proactive and the reactive components (_cognitive coupling_). Instead, the agent included both the proactive component and the Sequential Controller element of the reactive component. Also, the environment became only a sub-part of the reactive component (called the _Sequential Environment_ in Figure 7.1). We were able to connect our agent to the real world (Video 5.3). However, the agent|program (a robot or automata) was only able to learn sequential regularities of interaction.

The fact that a single cognitive-coupling cycle spans over several policy-coupling cycles (§5.3) allows the agent to control different time scales of interaction. Researchers in artificial intelligence widely acknowledge that this is a critical capacity that developmental agents should have. For example, Pfeifer & Bongard (2007) in How the body shapes the way we think? call this capacity the Time Scale Integration Principle: "... because sensory-motor processes, which take place in the short term, form the basis of development—which occurs over ontogenetic time—these different time scales must all be integrated in one and the same agent" (p175).

Section 6 describes a proposed spatial policy coupling and an enactive cognitive
architecture (ECA, §6.4). The account proposes that spatially situated
interaction experience could support the construction of rudimentary
ontological knowledge. It is not implemented or validated on the Section 6
branch. A further open question is how higher-level composite interactions
could recursively handle the spatial information σt and τt introduced in §6.4.

The cognitive coupling is presented as the agent's viewpoint. Since the
environment constitutes only part of the reactive component, the architecture
also invites investigation of an internal component that could generate
obtentions without an active interaction with the physical environment. This
is a proposal for studying internal simulation, not a capability established by
the Section 5 tests or implemented in the Section 6 branch. See:
[Hesslow—Conscious thought as simulation](/images/Hesslow--Conscious%20thought%20as%20simulaton.pdf).

After addressing the remaining questions of Section 6 presented above, we envision continuing to explore more sophisticated cognitive couplings ("..." in Figure 7.1). There are multiple possibilities yet to explore, and there is room for multiple research teams to explore different directions in parallel. It will probably require many more developmental-AI enthusiasts like you to make new decisive breakthroughs!

## Assessing the system's intelligence

Activity traces can help assess developmental agents. They may include video
and sequential records of intentions, obtentions, internal state and relevant
environmental conditions. Traces are valuable evidence, but they are not the
only empirical method and do not by themselves establish intelligence or a
causal explanation. Controlled comparisons, quantitative measures,
replication and examination of alternative explanations complement them.

We submit activity traces to peer reviewers so they can judge the level of intelligence of our agents. We call this validation paradigm the ethological paradigm. It is inspired from methods used by ethologists to demonstrate animal intelligence, e.g., Martin & Bateson's (1993) Measuring Behaviour: An Introductory Guide.

The ethological paradigm raises the question of defining consensual criteria to judge the extent to which behaviors can be considered cognitive or intelligent. For example, in Video 5.5, we argue that the emergence of active perception is an indicator of cognitive behaviors. In Video 4.1, we argue that the fact that different instances of agents develop different strategies to catch prey demonstrates the development of cognitive behaviors.

More generally, the scientific community needs to develop a consensus on the behavioral criteria that the community considers the most important. What kind of behaviors should we observe? What kind of progress should an agent make during its development? Should we observe specific developmental phases? etc. In answering these kinds of questions, the community will clarify what it is trying to achieve when designing developmental agents. I consider this effort of clarification, in itself, to be a contribution to developmental machine intelligence.

To contribute to this effort, we have designed a web service tool to analyze and display the activity traces of artificial agents. We used this tool to display the traces in Videos 5.3 and 6.1. We are happy to share it with people interested in analyzing their agent's behaviors. It is freely available online, and has a user guide to help you personalize the visualization of your traces.

## A research and evaluation pathway

The following proposals translate the open questions into distinguishable
experiments. They are specifications for future work, not results from an
implemented Section 6 or Section 7 agent.

1. **Active perception.** Define the sensory interaction, the subsequent
   decision, and a performance measure such as costly bumps per opportunity.
   Compare learning with a control that removes or disrupts the sensory
   information while preserving action costs and other conditions as far as
   possible. Test held-out layouts and initial positions. A difference in
   selection or outcome can support a context-use hypothesis; it does not by
   itself establish general intelligence.
2. **Spatially grounded bundles.** Specify coordinate conventions, overlap
   thresholds, memory duration and a rule for constructing bundles. Compare
   repeated co-located interactions with separated interactions and with
   misleading coincidences, moving entities and noisy positions. Evaluate
   whether constructed bundles improve predictions or decisions on held-out
   cases; overlap alone does not prove common object identity.
3. **Gap-directed proposal.** Define an observable representational gap and
   how a candidate is constructed from the agent's interaction history. Compare
   the full mechanism with a control without gap-directed generation, using
   matched experience and opportunities. Record when the gap is detected,
   which candidate is proposed, its enacted outcome, and whether later
   proposals change. An unexpected outcome, a previously learned composite,
   or a favorable result alone does not establish that a gap caused a proposal.
4. **Internal simulation.** Specify what can be simulated without an external
   enaction, how predicted obtentions are generated, and how simulated events
   remain distinct from actual experience. Compare decisions with a control
   without simulation and test whether predictions match subsequent outcomes.
   A trace containing internal activity is not, on its own, evidence of
   consciousness or of useful simulation.

Before each experiment, record the hypothesis, environment, initial conditions,
agent configuration, controls, measures, analysis plan and disconfirming
outcomes. For stochastic systems, report seeds and independent repetitions;
for deterministic systems, vary relevant initial conditions instead of treating
identical reruns as independent evidence. Separate exploratory findings from
pre-specified comparisons, and report unsuccessful as well as favorable cases.

### Traces with accompanying analysis

As in the earlier executable lessons, each future test should print the
observations needed to interpret it and a written analysis. For a gap-directed
proposal, a trace could include the current interaction context, the defined
gap indicator, the candidate and how it was formed, intended and enacted
interactions, the updated anticipation, and the corresponding control result.
The analysis should explain what changed, identify which conditions were held
fixed, and state what the result does and does not establish. These are desired
trace fields, not output from an implemented gap detector.

This closes the present lessons while leaving the research questions open.
