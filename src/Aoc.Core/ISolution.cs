namespace Aoc.Core;

/// <summary>
/// Contract every day's solution implements.
/// Solutions receive the raw puzzle text and never touch the file system,
/// so tests can feed them the example from the puzzle description directly.
/// Answers are <c>long</c> because AoC answers regularly overflow a 32-bit <c>int</c>.
/// </summary>
public interface ISolution
{
	int Day { get; }

	long SolvePart1(string puzzleText);

	long SolvePart2(string puzzleText);
}
