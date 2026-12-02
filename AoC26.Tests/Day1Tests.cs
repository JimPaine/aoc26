namespace AoC26.Tests;

public class Day1Tests
{
    
    [Theory] 
    [InlineData("Inputs/day1sample.txt", false, 186276)]
    [InlineData("Inputs/day1input.txt", false, 41573070)]
    [InlineData("Inputs/day1sample.txt", true, 193050)]
    [InlineData("Inputs/day1input.txt", true, 171338496)]
    public void Day1(string inputPath, bool part2, int expected)
    {
        var day = new Day1();
        int n = day.Solve(File.ReadAllLines(inputPath), part2);
        Assert.Equal(expected, day.Solve(File.ReadAllLines(inputPath), part2));
    }
}