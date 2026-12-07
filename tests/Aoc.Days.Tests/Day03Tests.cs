using Aoc.Days.Day03;

namespace Aoc.Days.Tests;

public class Day03Tests
{
	public static TheoryData<string, int> Grids =>
		new()
		{
			{
				"""
					#...#
					.....
					.....
					.....
					#...#
					""",
				1
			},
			{
				"""
					.#..#
					.....
					.....
					.#..#
					.....
					""",
				1
			},
			{
				"""
					.....
					.....
					.##..
					.##..
					.....
					""",
				1
			},
			{
				"""
					#.###
					.##.#
					##.##
					.#.#.
					.##.#
					""",
				1
			},
			{
				"""
					#..#
					.##.
					.##.
					#..#
					""",
				2
			},
			{
				"""
					#...#
					.....
					..#.#
					.....
					#.#.#
					""",
				2
			},
			{
				"""
					#...#..
					.......
					..#...#
					.......
					#...#..
					.......
					..#...#
					""",
				2
			},
			{
				"""
					.##..
					.##.#
					.....
					#.##.
					..##.
					""",
				2
			},
			{
				"""
					#.#.#
					.....
					#.#.#
					.....
					#.#.#
					""",
				5
			},
			{
				"""
					#####
					#####
					#####
					#####
					#####
					""",
				30
			},
		};

	[Theory]
	[MemberData(nameof(Grids))]
	public void CountSquares_ReturnsExpectedCount(string grid, int expected)
	{
		Assert.Equal(expected, Day03Solution.CountSquares(grid));
	}

	public static TheoryData<string, int> Grids2 =>
		new()
		{
			{
				"""
					#...#
					.....
					.....
					.....
					#...#
					""",
				1
			},
			{
				"""
					.#...
					....#
					.....
					#....
					...#.
					""",
				1
			},
			{
				"""
					..#..
					.....
					#...#
					.....
					..#..
					""",
				1
			},
			{
				"""
					....#..
					.......
					#......
					.......
					......#
					.......
					..#....
					""",
				1
			},
			{
				"""
					#..#..#
					.......
					.......
					#..#..#
					.......
					.......
					#..#..#
					""",
				6
			},
			{
				"""
					..#....
					....#..
					.#....#
					...#...
					#....#.
					..#....
					....#..
					""",
				6
			},
			{
				"""
					.......
					.......
					.......
					.......
					.....#.
					....#.#
					.....#.
					""",
				1
			},
			{
				"""
					#.###
					.##.#
					##.##
					.#.#.
					.##.#
					""",
				5
			},
			{
				"""
					#######
					#######
					#######
					#######
					#######
					#######
					#######
					""",
				196
			},
		};

	[Theory]
	[MemberData(nameof(Grids2))]
	public void CountSquares_AllowRotated_ReturnsExpectedCount(string grid, int expected)
	{
		Assert.Equal(expected, Day03Solution.CountSquares(grid, allowRotated: true));
	}

	[Fact]
	public void CountSquares_RectangleIsNotASquare()
	{
		const string grid = """
			#...#
			.....
			#...#
			""";

		Assert.Equal(0, Day03Solution.CountSquares(grid));
	}

	[Fact]
	public void CountSquares_DiamondIsNotASquare()
	{
		const string grid = """
			..#..
			.....
			#...#
			.....
			..#..
			""";

		Assert.Equal(0, Day03Solution.CountSquares(grid));
	}

	[Fact]
	public void CountSquares_SquareSharingCornersWithRectangle_CountsOnlyTheSquare()
	{
		// Rows 0 and 4 form a 4x4 square; rows 4 and 6 (and 0 and 6) only form rectangles.
		const string grid = """
			#...#
			.....
			.....
			.....
			#...#
			.....
			#...#
			""";

		Assert.Equal(1, Day03Solution.CountSquares(grid));
	}

	[Fact]
	public void SolvePart1_ReturnsSquareCount()
	{
		const string grid = """
			#..#
			.##.
			.##.
			#..#
			""";

		Assert.Equal(2, new Day03Solution().SolvePart1(grid));
	}

	[Fact]
	public void ParseGrid_MapsTreesToTrue()
	{
		bool[,] expected =
		{
			{ true, false },
			{ false, true },
		};

		Assert.Equal(expected, Day03Solution.ParseGrid("#.\n.#"));
	}

	[Fact]
	public void ParseGrid_HandlesWindowsLineEndings()
	{
		Assert.Equal(
			Day03Solution.ParseGrid("#.\n.#"),
			Day03Solution.ParseGrid("#.\r\n.#\r\n"));
	}
}
