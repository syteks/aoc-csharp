using System.Reflection;
using AdventOfCode.Core.Interfaces;

namespace AdventOfCode.Core;

public static class SolutionFactory
{
    private static readonly Assembly SolutionAssembly = Assembly.Load("AdventOfCode.Solutions");

    private static readonly Dictionary<(int Year, int Day), Type> SolutionTypes = DiscoverSolutionTypes();

    public static IReadOnlyList<int> GetYears() =>
        SolutionTypes.Keys
            .Select(k => k.Year)
            .Distinct()
            .Order()
            .ToList();

    public static IReadOnlyList<int> GetDays(int year) =>
        SolutionTypes.Keys
            .Where(k => k.Year == year)
            .Select(k => k.Day)
            .Order()
            .ToList();

    public static IDaySolution Create(int year, int day)
    {
        if (!SolutionTypes.TryGetValue((year, day), out var type))
        {
            throw new ArgumentException($"No solution found for {year} day {day}.");
        }

        return Instantiate(type);
    }

    private static Dictionary<(int Year, int Day), Type> DiscoverSolutionTypes()
    {
        var discovered = SolutionAssembly
            .GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract && t.IsAssignableTo(typeof(IDaySolution)))
            .Select(t =>
            {
                var probe = Instantiate(t);
                return (Key: (probe.Year, probe.DayInteger), Type: t);
            })
            .ToList();

        var duplicates = discovered
            .GroupBy(d => d.Key)
            .Where(g => g.Count() > 1)
            .Select(g => $"{g.Key.Item1} day {g.Key.Item2}: {string.Join(", ", g.Select(d => d.Type.Name))}")
            .ToList();

        if (duplicates.Count > 0)
        {
            throw new InvalidOperationException(
                "Multiple solutions registered for the same day:" + Environment.NewLine +
                string.Join(Environment.NewLine, duplicates)
            );
        }

        return discovered.ToDictionary(d => d.Key, d => d.Type);
    }

    private static IDaySolution Instantiate(Type type) => (IDaySolution)Activator.CreateInstance(type)!;
}
