using Aoc.Core;

namespace Aoc.Days.Day03;

public class Day03Solution : ISolution
{
	private const char Tree = '#';

	public int Day => 3;

	public long SolvePart1(string puzzleText) => CountSquares(puzzleText);

	public long SolvePart2(string puzzleText) => throw new NotImplementedException();

	public static int CountSquares(string puzzleText)
	{
		bool[,] grid = ParseGrid(puzzleText);
		int count = 0;

		for (int row = 0; row < grid.GetLength(0); row++)
		{
			for (int col = 0; col < grid.GetLength(1); col++)
			{
				if (grid[row, col])
				{
					count += CountSquaresFrom(grid, row, col);
				}
			}
		}

		return count;
	}

	/// <summary>
	/// Counts the squares whose top-left corner is the tree at (row, col).
	/// Only looks right along the row, so each square is found exactly once.
	/// </summary>
	private static int CountSquaresFrom(bool[,] grid, int row, int col)
	{
		int count = 0;

		for (int rightCol = col + 1; rightCol < grid.GetLength(1); rightCol++)
		{
			if (grid[row, rightCol] && IsSquare(grid, row, col, rightCol - col))
			{
				count++;
			}
		}

		return count;
	}

	/// <summary>
	/// Given trees at the top corners (row, col) and (row, col + side),
	/// checks whether the matching bottom corners exist and are trees.
	/// </summary>
	private static bool IsSquare(bool[,] grid, int row, int col, int side)
	{
		int bottomRow = row + side;

		if (bottomRow >= grid.GetLength(0))
		{
			return false;
		}

		return grid[bottomRow, col] && grid[bottomRow, col + side];
	}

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
