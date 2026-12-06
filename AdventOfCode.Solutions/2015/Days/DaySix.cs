using AdventOfCode.Core.Interfaces;

namespace AdventOfCode.Solutions._2015.Days;

public class DaySix : Day
{
    public override int DayInteger => 6;

    private string ReadFile(string path)
    {
        return File.ReadAllText(path);
    }
    
    public override void SolvePartOne()
    {
        string contents = ReadFile("../AdventOfCode.Solutions/2015/Inputs/inputDaySixPartOne.txt");
        
        Console.WriteLine(contents);
    }
    
    public override void SolvePartTwo()
    {
        
    }
}