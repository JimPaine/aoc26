namespace AoC26.Tests;

public class Day2Tests
{
    [Theory]
    [InlineData("roygbv", false, 11)]
    [InlineData("vbgyor", false, 30)]
    [InlineData("vvvvvv", false, 35)]
    [InlineData("vrvbvg", true, 33)]
    [InlineData("groovyyoyo", true, 55)]
    [InlineData("roygbvroygbvroygbv", true, 103)]
    public void Day2Sample(string instructions, bool part2, int expected)
    {
        var day = new Day2();
        int n = day.Solve([instructions], part2);
        Assert.Equal(expected, n);
    }

    [Theory]
    [InlineData("Inputs/day2input.txt", false, 3690)]
    [InlineData("Inputs/day2input.txt", true, 6115)]
    public void Day2(string inputPath, bool part2, int expected)
    {
        var day = new Day2();
        int n = day.Solve(File.ReadAllLines(inputPath), part2);
        Assert.Equal(expected, n);
    }
}