using Xunit.Sdk;
using Xunit.v3;

[assembly: Trait("Type", "Unit")]

// run all tests in parallel, including tests within the same class and individual theory rows (xunit v4+ full parallelization mode)
[assembly: Parallelization(Mode = ParallelMode.All)]