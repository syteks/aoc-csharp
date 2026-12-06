using AdventOfCode.Core.Interfaces;

namespace AdventOfCode.Solutions._2015;

public abstract class Day : IDaySolution
{
    public int Year => 2015;

    public abstract int DayInteger { get; }
    
    public abstract void SolvePartOne();

    public abstract void SolvePartTwo();
}