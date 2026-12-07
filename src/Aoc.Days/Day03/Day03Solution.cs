using Aoc.Core;

using Corner = (int Row, int Col);
using Square = ((int Row, int Col), (int Row, int Col), (int Row, int Col), (int Row, int Col));

namespace Aoc.Days.Day03;

public class Day03Solution : ISolution
{
	private const char Tree = '#';

	public int Day => 3;

	public long SolvePart1(string puzzleText) => CountSquares(puzzleText);

	public long SolvePart2(string puzzleText) => CountSquares(puzzleText, allowRotated: true);

	public static int CountSquares(string puzzleText, bool allowRotated = false)
	{
		bool[,] grid = ParseGrid(puzzleText);
		int count = 0;
		var rotatedSquares = new HashSet<Square>();

		for (int row = 0; row < grid.GetLength(0); row++)
		{
			for (int col = 0; col < grid.GetLength(1); col++)
			{
				if (!grid[row, col])
				{
					continue;
				}

				count += CountSquaresFrom(grid, row, col);

				if (!allowRotated)
				{
					continue;
				}

				AddRotatedSquaresFrom(grid, row, col, rotatedSquares);
			}
		}

		return count + rotatedSquares.Count;
	}

	/// <summary>
	/// Finds the tilted squares that have the tree at (row, col) as a corner and another
	/// tree in a lower row as an adjacent corner. Each square is added to <paramref name="found"/>;
	/// the set throws away squares that were already found from another corner.
	/// </summary>
	private static void AddRotatedSquaresFrom(bool[,] grid, int row, int col, HashSet<Square> found)
	{
		for (int otherRow = row + 1; otherRow < grid.GetLength(0); otherRow++)
		{
			for (int otherCol = 0; otherCol < grid.GetLength(1); otherCol++)
			{
				// Same column means a vertical edge, which only axis-aligned squares have.
				if (otherCol == col || !grid[otherRow, otherCol])
				{
					continue;
				}

				int dr = otherRow - row;
				int dc = otherCol - col;

				// The square can lie on either side of the edge, so try both 90° turns of (dr, dc).
				TryAddSquare(grid, found, (row, col), (otherRow, otherCol), (dc, -dr));
				TryAddSquare(grid, found, (row, col), (otherRow, otherCol), (-dc, dr));
			}
		}
	}

	/// <summary>
	/// Given adjacent corners a and b, moves both by <paramref name="step"/> to get the
	/// other two corners. If those are trees, the square is added to <paramref name="found"/>.
	/// </summary>
	private static void TryAddSquare(
		bool[,] grid,
		HashSet<Square> found,
		Corner a,
		Corner b,
		Corner step)
	{
		Corner c = (a.Row + step.Row, a.Col + step.Col);
		Corner d = (b.Row + step.Row, b.Col + step.Col);

		if (!IsTree(grid, c) || !IsTree(grid, d))
		{
			return;
		}

		found.Add(ToSquare(a, b, c, d));
	}

	/// <summary>
	/// Sorts the corners so the same square always gets the same key,
	/// whichever corner it was found from.
	/// </summary>
	private static Square ToSquare(Corner a, Corner b, Corner c, Corner d)
	{
		Corner[] corners = [a, b, c, d];
		Array.Sort(corners);
		return (corners[0], corners[1], corners[2], corners[3]);
	}

	private static bool IsTree(bool[,] grid, Corner corner) =>
		corner.Row >= 0 && corner.Row < grid.GetLength(0)
		&& corner.Col >= 0 && corner.Col < grid.GetLength(1)
		&& grid[corner.Row, corner.Col];

	/// <summary>
	/// Counts the squares whose top-left corner is the tree at (row, col).
	/// Only looks right along the row, so each square is found exactly once.
	/// </summary>
	private static int CountSquaresFrom(bool[,] grid, int row, int col)
	{
		int count = 0;

		for (int rightCol = col + 1; rightCol < grid.GetLength(1); rightCol++)
		{
			if (!grid[row, rightCol] || !IsSquare(grid, row, col, rightCol - col))
			{
				continue;
			}

			count++;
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
