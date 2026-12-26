namespace Cartheur.Ideal.Coupling.Interaction
{
    /// <summary>
    /// An interaction010 is the association of an experience with its result.
    /// </summary>
    /// <seealso cref="Cartheur.Ideal.Coupling.Interaction.Interaction" />
    public class Interaction010 : Interaction
    {
        private readonly string _label;
        protected Experiment? experience;
        protected Result? result;

        public Interaction010(string label)
        {
            _label = label;
        }

        public string GetLabel()
        {
            return _label;
        }

        public Experiment GetExperience()
        {
            return experience ?? throw new InvalidOperationException("The interaction's experience has not been initialized.");
        }

        public void SetExperience(Experiment experience)
        {
            this.experience = experience;
        }

        public Result GetResult()
        {
            return result ?? throw new InvalidOperationException("The interaction's result has not been initialized.");
        }

        public void SetResult(Result result)
        {
            this.result = result;
        }

        public override string ToString()
        {
            return GetExperience().GetLabel() + GetResult().GetLabel();
        }
    }
}
