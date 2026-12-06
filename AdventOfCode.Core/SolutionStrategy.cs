using AdventOfCode.Core.Interfaces;

namespace AdventOfCode.Core;

public class SolutionStrategy
{
    private IDaySolution? _daySolution;

    public void SetSolution(IDaySolution daySolution)
    {
        _daySolution = daySolution;
    }

    public void SolvePartOne()
    {
        EnsureSolution().SolvePartOne();
    }

    public void SolvePartTwo()
    {
        EnsureSolution().SolvePartTwo();
    }

    private IDaySolution EnsureSolution() =>
        _daySolution ?? throw new InvalidOperationException("Call SetSolution before solving.");
}
