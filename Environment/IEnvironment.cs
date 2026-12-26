using Cartheur.Ideal.Coupling;

namespace Cartheur.Ideal.Environment;

/// <summary>Returns the result of an experiment initiated by an existence.</summary>
public interface IEnvironment
{
    string GetResultLabel(Experiment experiment);
}
