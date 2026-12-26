using Xunit;

// The Section 3 trace test captures Console.Out, which is process-wide.
[assembly: CollectionBehavior(DisableTestParallelization = true)]
