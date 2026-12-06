namespace AdventOfCode.Core.Interfaces;

public interface IDaySolution
{
    public int Year { get; }
    public int DayInteger { get; }
    public void SolvePartOne();
    public void SolvePartTwo();
}