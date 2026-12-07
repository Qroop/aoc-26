using Aoc.Days.Day03;

namespace Aoc.Days.Tests;

public class Day03Tests
{
    public static TheoryData<string, int> Grids => new()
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
            #..#
            .##.
            .##.
            #..#
            """,
            2
        },
    };

    [Theory]
    [MemberData(nameof(Grids))]
    public void CountSquares_ReturnsExpectedCount(string grid, int expected)
    {
        Assert.Equal(expected, Day03Solution.CountSquares(grid));
    }
}
