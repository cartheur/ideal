using Ideal.Agent;
using Ideal.Coupling;
using Ideal.Coupling.Interaction;
using Ideal.Environment;

namespace Ideal.Existence
{
    public class Existence050 : Existence040
    {
        private IEnvironment _environment;
        protected IEnvironment GetEnvironment()
        {
            return _environment;
        }

        protected override void InitExistence()
        {
            _environment = CreateEnvironment();
        }

        // Called during base construction; overrides must not depend on derived fields.
        protected virtual IEnvironment CreateEnvironment() => new Environment050(this);

        public override string Step()
        {
            List<IAnticipation> anticipations = Anticipate();
            Experiment050 experience = (Experiment050)SelectExperience(anticipations);

            Interaction040 intendedInteraction = experience.GetIntendedInteraction();
            Console.WriteLine("Intended " + intendedInteraction.ToString());

            Interaction040 enactedInteraction = Enact(intendedInteraction);

            if (enactedInteraction != intendedInteraction)
                experience.AddEnactedInteraction(enactedInteraction);

            Console.WriteLine("Enacted " + enactedInteraction.ToString());

            if (enactedInteraction.GetValence() >= 0)
                SetMood(Mood.Pleased);
            else
                SetMood(Mood.Pained);

            LearnCompositeInteraction(enactedInteraction);

            SetPreviousSuperInteraction(GetLastSuperInteraction());
            SetEnactedInteraction(enactedInteraction);

            return "" + GetMood();
        }
        /// <summary>
        /// Computes the list of anticipations.
        /// </summary>
        /// <returns>The list of aniticipations.</returns>
        public override List<IAnticipation> Anticipate()
        {
            List<IAnticipation> anticipations = GetDefaultAnticipations();
            List<Interaction> activatedInteractions = GetActivatedInteractions();

            if (GetEnactedInteraction() != null)
            {
                foreach (Interaction activatedInteraction in activatedInteractions)
                {
                    if (((Interaction031)activatedInteraction).GetPostInteraction().GetExperience() != null)
                    {
                        Anticipation031 anticipation = new Anticipation031(
                            ((Interaction031)activatedInteraction).GetPostInteraction().GetExperience(),
                            ((Interaction031)activatedInteraction).GetWeight() * ((Interaction031)activatedInteraction).GetPostInteraction().GetValence()
                        );
                        int index = anticipations.IndexOf(anticipation);
                        if (index < 0)
                            anticipations.Add(anticipation);
                        else
                            ((Anticipation031)anticipations[index]).AddProclivity(((Interaction031)activatedInteraction).GetWeight() * ((Interaction031)activatedInteraction).GetPostInteraction().GetValence());
                    }
                }
            }

            foreach (IAnticipation anticipation in anticipations)
            {
                foreach (Interaction interaction in ((Experiment050)((Anticipation031)anticipation).GetExperience()).GetEnactedInteractions())
                {
                    foreach (Interaction activatedInteraction in activatedInteractions)
                    {
                        if (interaction == ((Interaction032)activatedInteraction).GetPostInteraction())
                        {
                            int proclivity = ((Interaction032)activatedInteraction).GetWeight() * ((Interaction032)interaction).GetValence();
                            ((Anticipation031)anticipation).AddProclivity(proclivity);
                        }
                    }
                }
            }

            return anticipations;
        }

        public override Experiment050 AddOrGetAbstractExperience(Interaction040 interaction)
        {
            string label = interaction.GetLabel().Replace('e', 'E').Replace('r', 'R').Replace('>', '|');
            if (!Experiences.ContainsKey(label))
            {
                Experiment050 abstractExperience = new Experiment050(label);
                abstractExperience.SetIntendedInteraction(interaction);
                interaction.SetExperience(abstractExperience);
                Experiences[label] = abstractExperience;
            }
            return (Experiment050)Experiences[label];
        }

        public virtual Interaction040 AddOrGetPrimitiveInteraction(string label, int valence)
        {
            if (!Interactions.ContainsKey(label))
            {
                Interaction040 _interaction = CreateInteraction(label);
                _interaction.SetValence(valence);
                Interactions.Add(label, _interaction);
            }
            Interaction040 interaction = (Interaction040)Interactions[label];
            return interaction;
        }

        protected override List<IAnticipation> GetDefaultAnticipations()
        {
            List<IAnticipation> anticipations = new List<IAnticipation>();
            foreach (Experiment experience in Experiences.Values)
            {
                Experiment040 defaultExperience = (Experiment040)experience;
                if (defaultExperience.GetIntendedInteraction().IsPrimitive())
                {
                    Anticipation031 anticipation = new Anticipation031(experience, 0);
                    anticipations.Add(anticipation);
                }
            }
            return anticipations;
        }

        public override Interaction040 Enact(Interaction030 intendedInteraction)
        {
            if (intendedInteraction.IsPrimitive())
                return (Interaction040)GetEnvironment().Enact(intendedInteraction);
            else
            {
                // Enact the pre-interaction
                Interaction040 enactedPreInteraction = Enact(intendedInteraction.GetPreInteraction());
                if (!enactedPreInteraction.Equals(intendedInteraction.GetPreInteraction()))
                    // if the preInteraction failed then the enaction of the intendedInteraction is interrupted here.
                    return enactedPreInteraction;
                else
                {
                    // Enact the post-interaction
                    Interaction040 enactedPostInteraction = Enact(intendedInteraction.GetPostInteraction());
                    return (Interaction040)AddOrGetCompositeInteraction(enactedPreInteraction, enactedPostInteraction);
                }
            }
        }

    }
}
