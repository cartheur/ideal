using Cartheur.Ideal.Coupling;

namespace Cartheur.Ideal.Environment;

/// <summary>An optional environment that reverses the results of e1 and e2.</summary>
public sealed class ReversedEnvironment : IEnvironment
{
    public string GetResultLabel(Experiment experiment) => experiment.GetLabel() switch
    {
        "e1" => "r2",
        "e2" => "r1",
        _ => throw new ArgumentException("The environment only supports experiments e1 and e2.", nameof(experiment))
    };
}
