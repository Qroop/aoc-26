using Aoc.Days.Day03;

namespace Aoc.Days.Tests;

public class Day03Tests
{
    [Fact]
    public void CountSquares_FourCornersOfFiveByFiveGrid_IsOneSquare()
    {
        const string grid = """
            #...#
            .....
            .....
            .....
            #...#
            """;

        Assert.Equal(1, Day03Solution.CountSquares(grid));
    }

    [Fact]
    public void CountSquares_OuterAndInnerSquare_IsTwoSquares()
    {
        const string grid = """
            #..#
            .##.
            .##.
            #..#
            """;

        Assert.Equal(2, Day03Solution.CountSquares(grid));
    }
}
