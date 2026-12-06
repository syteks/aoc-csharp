using AdventOfCode.Core;
using Spectre.Console;

const string Exit = "Exit";
const string Back = "Back";

// Year label -> (day label -> day number), each sorted
var byYear = SolutionFactory.Solutions.Keys
    .GroupBy(k => k.Year)
    .OrderBy(g => g.Key)
    .ToDictionary(
        g => g.Key.ToString(),
        g => g.Select(k => k.DayInteger)
              .Order()
              .ToDictionary(d => $"Day {d:00}")
    );

var strategy = new SolutionStrategy();

while (true)
{
    AnsiConsole.Clear();

    var year = AnsiConsole.Prompt(
        new SelectionPrompt<string>()
            .Title("Pick a [green]year[/]")
            .PageSize(10)
            .AddChoices(byYear.Keys)
            .AddChoices(Exit)
        );

    if (year == Exit) break;

    var days = byYear[year];

    while (true)
    {
        AnsiConsole.Clear();

        var day = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title($"[green]{year}[/] - pick a [green]day[/]")
                .PageSize(10)
                .EnableSearch()
                .AddChoices(days.Keys)
                .AddChoices(Back));

        if (day == Back) break; // back to year selection

        strategy.SetSolution(SolutionFactory.GetDaySolution(int.Parse(year), days[day]));

        strategy.SolvePartOne();
        strategy.SolvePartTwo();

        AnsiConsole.MarkupLine("\n[grey]Press any key to go back...[/]");
        Console.ReadKey(intercept: true);
    }
}
