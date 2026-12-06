using System.Reflection;
using AdventOfCode.Core.Interfaces;

namespace AdventOfCode.Core;

public class SolutionFactory
{
    private static readonly Assembly SolutionAssembly = Assembly.Load("AdventOfCode.Solutions");

    public static readonly Dictionary<(int Year, int DayInteger), IDaySolution> Solutions = SolutionAssembly
        .GetTypes()
        .Where(t => t.IsClass && !t.IsAbstract && t.IsAssignableTo(typeof(IDaySolution)))
        .Select(t => (IDaySolution) Activator.CreateInstance(t)!)
        .ToDictionary(s => (s.Year, s.DayInteger));
    
    public static IDaySolution GetDaySolution(int year, int day)
    {
        return Solutions[(year, day)];
    }
}