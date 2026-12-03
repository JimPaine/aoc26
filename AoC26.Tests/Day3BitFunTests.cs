namespace AoC26.Tests;

public class Day3BitFunTests
{
   [Theory]
   [InlineData("Inputs/day3sample1.txt", false, 1)]
   [InlineData("Inputs/day3sample2.txt", false, 2)]
   [InlineData("Inputs/day3sample5.txt", false, 5)]
   [InlineData("Inputs/day3sample30.txt", false, 30)]
   [InlineData("Inputs/day3input.txt", false, 30)]
   public void Day3BitFun(string input, bool day2, int expected)
   {
      var day = new Day3BitFun();
      int n = day.Solve(File.ReadAllLines(input), day2);
      Assert.Equal(expected, n);
   }
}