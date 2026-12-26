using Ideal.Environment;

namespace Ideal.Existence
{
    /// <summary>Runs the radical interactionist agent in the small maze.</summary>
    public class ExistenceMaze : Existence050
    {
        protected override IEnvironment CreateEnvironment() => new EnvironmentMaze(this);
    }
}
