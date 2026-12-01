namespace AoC26.Tests;

public class DayTests
{
    public static TheoryData<IDay, string, bool, int> Days = new()
    {
        { new Day1(), "Inputs/day1sample.txt", false, 186276 },
        { new Day1(), "Inputs/day1input.txt", false, 41573070 },
        { new Day1(), "Inputs/day1sample.txt", true, 193050 },
        { new Day1(), "Inputs/day1input.txt", true, 171338496 },

    };
    
    [Theory] 
    [MemberData(nameof(Days))]
    public void SolveTest(IDay day, string inputPath, bool part2, int expected)
    {
        Assert.Equal(expected, day.Solve(File.ReadAllLines(inputPath), part2));
    }

}