namespace Aoc.Core;

/// <summary>
/// Contract every day's solution implements.
/// Solutions receive the raw puzzle text and never touch the file system,
/// so tests can feed them the example from the puzzle description directly.
/// This is a starting point — reshape it as the design evolves.
/// </summary>
public interface ISolution
{
    int Day { get; }

    string SolvePart1(string puzzleText);

    string SolvePart2(string puzzleText);
}
