using Ideal.Existence;

namespace Ideal
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Change this line to instantiate another existence:
            //Existence existence = new Existence010();
            //Existence existence = new Existence020();
            //Existence existence = new Existence030();
            //Existence existence = new Existence031();
            //Existence existence = new Existence032();
            //Existence existence = new Existence040();
            IExistence existence = args.Contains("--maze") ? new ExistenceMaze() : new Existence050();
            //Existence existence = new Existence051();

            // Change this line to adjust the number of cycles of the loop:
            for (int i = 0; i < 20; i++)
            {
                string stepTrace = existence.Step();
                Console.WriteLine(i + ": " + stepTrace);
            }
        }
    }
}
