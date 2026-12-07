namespace Aoc.Days.Day03;

public static class Day03Solution
{
	private const char Tree = '#';

	public static int CountSquares(string grid) => throw new NotImplementedException();

	/// <summary>
	/// Turns the puzzle text into a rectangular grid where <c>true</c> marks a tree.
	/// Only this method knows which character represents a tree.
	/// </summary>
	public static bool[,] ParseGrid(string puzzleText)
	{
		string[] lines = puzzleText
			.ReplaceLineEndings("\n")
			.Split('\n', StringSplitOptions.RemoveEmptyEntries);

		if (lines.Length == 0)
		{

			return new bool[0, 0];
		}

		var grid = new bool[lines.Length, lines[0].Length];
		for (int row = 0; row < lines.Length; row++)
		{
			for (int col = 0; col < lines[row].Length; col++)
			{
				grid[row, col] = lines[row][col] == Tree;
			}
		}
		return grid;
	}
}
