# Section 5: test output and analysis

Run the complete suite with:

```sh
dotnet test Ideal.sln --configuration Release --logger "console;verbosity=detailed"
```

Each test prints an analysis alongside its observations. The suite includes
regressions for Sections 1–4 as well as Section 5 tests. The following excerpts
are from the deterministic Section 5 tests; they are not complete traces.

## Selection in two sensory contexts

In `ContrastingSensedContextsCanChangeTheSelectedInteraction`, the test supplies
two memories: sensing clear space followed by successful movement, and sensing a
wall followed by a bump. It associates the bump with the movement experiment.
Only the current context is changed between the two decisions:

```text
propose |t proclivity 5
Clear context: move proclivity 5, selected |t
propose |t proclivity -10
Wall context: move proclivity -10, selected ^t
```

The abstract experiment label `|t` refers to intended movement `>t`. The
successful outcome contributes weight 1 × valence 5 in the clear context;
the alternative bump contributes weight 1 × valence −10 in the wall context.
The selected alternative is a turn under the current tie-breaking order. These
memories are deliberately supplied, so this is a controlled demonstration of
context-sensitive selection, not evidence that the agent learned the sensing
relationship by itself or improved its navigation.

## A maze decision sequence

`MazeAgentLearnsAndAttemptsAnObservedComposite` prints all 20 decision cycles,
including the intended and enacted primitive interactions inside composites.
The run learns a move–turn composite and later contains:

```text
Intended <>t^t> valence 2 weight 1
Maze intended >t; enacted >t
Maze intended ^t; enacted ^t
Enacted <>t^t> valence 2 weight 1
```

The same run later encounters a wall while attempting that composite. The
trace provides evidence of experience-derived sequence construction,
selection and interruption in this particular environment. It does not
establish that the agent learned to sense before moving, that it improves over
time, or that its behavior is emergent in a general sense.

## Connection to the Section 4 research question

Section 4 proposed that an abstract experiment might be an agent's own candidate
interaction for addressing a gap in its representation. Section 5 makes it
possible to describe that candidate and its outcome using the same interaction
vocabulary, and to record alternative outcomes for later anticipation. The
observations above establish neither that a gap was detected nor that a new
candidate was generated because of it. In particular, the contextual memories
in the first test were supplied by the test, and the composite in the second
was constructed from interactions that had already been enacted. The distinction
between these observations and the proposed gap-driven mechanism is essential
to interpreting both outputs.

## Remaining investigations

- Compare independent runs and initial positions with a control that disables
  or changes the informational contribution of sensing while keeping action
  costs and other conditions comparable. Specify performance measures and
  disconfirming outcomes before interpreting a difference.
- Examine maze geometry and boundary behavior beyond the tested initial cell
  and corridor, and investigate longer runs without assuming that a finite
  trace establishes sustained adaptation.
- Define what constitutes a representational gap and how it generates a new
  candidate action. The existing sequence-construction and alternative-outcome
  mechanisms do not themselves implement or prove gap-directed proposal.
