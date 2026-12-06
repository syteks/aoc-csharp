using System.Diagnostics;
using AdventOfCode.Core.Interfaces;

namespace AdventOfCode.Core;

public record PartResult(string Name, TimeSpan Elapsed, Exception? Error)
{
    public bool Succeeded => Error is null;
}

public class SolutionRunner
{
    public IReadOnlyList<PartResult> Run(IDaySolution solution) =>
    [
        RunPart("Part One", solution.SolvePartOne),
        RunPart("Part Two", solution.SolvePartTwo),
    ];

    private static PartResult RunPart(string name, Action part)
    {
        var stopwatch = Stopwatch.StartNew();

        try
        {
            part();
            return new PartResult(name, stopwatch.Elapsed, null);
        }
        catch (Exception ex)
        {
            return new PartResult(name, stopwatch.Elapsed, ex);
        }
    }
}
