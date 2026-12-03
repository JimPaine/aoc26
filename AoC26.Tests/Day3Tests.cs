namespace AoC26.Tests;

public class Day3Tests
{
   [Theory]
   [InlineData("Inputs/day3sample1.txt", false, 1)]
   [InlineData("Inputs/day3sample1.txt", true, 5)]
   [InlineData("Inputs/day3sample2.txt", false, 2)]
   [InlineData("Inputs/day3sample5.txt", false, 5)]
   [InlineData("Inputs/day3sample30.txt", false, 30)]
   [InlineData("Inputs/day3part2sample196.txt", true, 196)]
   [InlineData("Inputs/day3input.txt", false, 277)]
   [InlineData("Inputs/day3input.txt", true, 1103)]
   public void Day3(string input, bool day2, int expected)
   {
      var day = new Day3();
      int n = day.Solve(File.ReadAllLines(input), day2);
      Assert.Equal(expected, n);
   }
}