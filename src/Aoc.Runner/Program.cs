using Aoc.Core;
using Aoc.Days.Day03;

// Add each new day's solution here.
ISolution[] solutions =
[
	new Day03Solution(),
];

if (args.Length != 1 || !int.TryParse(args[0], out int day))
{
	Console.Error.WriteLine("Usage: dotnet run --project src/Aoc.Runner -- <day>");
	return 1;
}

ISolution? solution = solutions.FirstOrDefault(s => s.Day == day);
if (solution is null)
{
	Console.Error.WriteLine($"No solution registered for day {day}.");
	return 1;
}

// Relative to the current directory, so run this from the repo root.
string inputPath = Path.Combine("inputs", $"day{day:D2}", "input.txt");
if (!File.Exists(inputPath))
{
	Console.Error.WriteLine($"Puzzle input not found: {Path.GetFullPath(inputPath)}");
	return 1;
}

string puzzleText = File.ReadAllText(inputPath);

Console.WriteLine($"Day {day}");
Console.WriteLine($"Part 1: {Solve(solution.SolvePart1, puzzleText)}");
Console.WriteLine($"Part 2: {Solve(solution.SolvePart2, puzzleText)}");
return 0;

static string Solve(Func<string, long> part, string puzzleText)
{
	try
	{
		return part(puzzleText).ToString();
	}
	catch (NotImplementedException)
	{
		return "not implemented yet";
	}
}
