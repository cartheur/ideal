using Ideal.Agent;
using Ideal.Coupling.Interaction;
using Ideal.Coupling;

namespace Ideal.Existence
{
    /// <summary>
    /// Combines the valence of an enacted interaction with satisfaction or
    /// frustration about whether the intended interaction occurred. Boredom
    /// changes selection after the satisfaction threshold has been reached.
    /// </summary>
    /// <seealso cref="Ideal.Existence.Existence032" />
    public class Existence033 : Existence032
    {
        /// <summary>The valence response from the most recent step, if one has occurred.</summary>
        public Mood? InteractionMood { get; private set; }

        /// <summary>The prediction response from the most recent step, if one has occurred.</summary>
        public Mood? PredictionMood { get; private set; }

        /// <summary>Whether the latest selection used the boredom rule.</summary>
        public bool WasBored { get; private set; }

        public override string Step()
        {

            List<IAnticipation> anticipations = Anticipate();
            Interaction032 intendedInteraction = (Interaction032)SelectInteraction(anticipations);
            Experiment experience = intendedInteraction.GetExperience();

            Result result = GetEnvironmentResult(experience);

            Interaction030 enactedInteraction = GetInteraction(experience.GetLabel() + result.GetLabel());
            Console.WriteLine("Enacted " + enactedInteraction.ToString());

            if (enactedInteraction != intendedInteraction)
            {
                intendedInteraction.AddAlternateInteraction(enactedInteraction);
                Console.WriteLine("Alternate " + enactedInteraction.GetLabel());
            }

            InteractionMood = enactedInteraction.GetValence() >= 0 ? Mood.Pleased : Mood.Pained;

            if (enactedInteraction == intendedInteraction)
            {
                PredictionMood = Mood.SelfSatisfied;
                IncrementSelfSatisfactionCounter();
            }
            else
            {
                PredictionMood = Mood.Frustrated;
                this.SetSelfSatisfactionCounter(0);
            }

            // Preserve the inherited single-mood API as the prediction response.
            SetMood(PredictionMood.Value);
            this.LearnCompositeInteraction(enactedInteraction);
            this.SetEnactedInteraction(enactedInteraction);

            return $"{InteractionMood} | {PredictionMood}" + (WasBored ? " | Bored" : "");
        }

        /// <summary>By default this variant uses the changing Environment031.</summary>
        protected override Result GetEnvironmentResult(Experiment experience) => ReturnResult031(experience);

        /// <summary>
        /// Compute the system's mood and choose the next experience based on the previous interaction.
        /// </summary>
        /// <param name="anticipations">The anticipations.</param>
        /// <returns>The next experience.</returns>
        public override Interaction032 SelectInteraction(List<IAnticipation> anticipations)
        {

            anticipations.Sort();
            Interaction032 intendedInteraction = (Interaction032)this.GetOtherInteraction(null);
            WasBored = GetSelfSatisfactionCounter() >= BoredomLevel;

            if (!WasBored)
            {
                if (anticipations.Count > 0)
                {
                    Interaction032 proposedInteraction = (Interaction032)((Anticipation032)anticipations[0]).GetInteraction();
                    if (proposedInteraction.GetValence() >= 0)
                        intendedInteraction = proposedInteraction;
                    else
                        intendedInteraction = (Interaction032)this.GetOtherInteraction(proposedInteraction);
                }
            }
            else
            {
                this.SetSelfSatisfactionCounter(0);
                if (anticipations.Count == 1)
                    intendedInteraction = (Interaction032)this.GetOtherInteraction(((Anticipation032)anticipations[0]).GetInteraction());
                else if (anticipations.Count > 1)
                    intendedInteraction = (Interaction032)((Anticipation032)anticipations[1]).GetInteraction();
            }
            return intendedInteraction;
        }
    }
}
