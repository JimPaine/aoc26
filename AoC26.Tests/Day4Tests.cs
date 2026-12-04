namespace AoC26.Tests;

public class Day4Tests
{
    [Theory]
    [InlineData("rgbrgbrgbr", false, 3)]
    [InlineData("?rv", false, 2)]
    [InlineData("o??v???y", false, 5)]
    [InlineData("??bg?v??", false, 4)]
    [InlineData("??b?????", false, 1)]
    [InlineData("???", false, 1)]
    [InlineData("???????r", false, 1)]
    [InlineData("?", false, 1)]
    [InlineData("rrog????", false, 4)]
    [InlineData("rrrrra?",false, 6)]
    [InlineData("rro???g?g?????r???????g???yy?v?o???vb?g???y??v?or????r?o????????r??v?r",false, 16)]
    public void Day4Samples(string input, bool part2, int expected)
    {
        var day = new Day4();
        int n = day.Solve([input], part2);
        Assert.Equal(expected, n);
    }

    [Theory]
    [InlineData("Inputs/day4sample.txt", false, 16)]
    [InlineData("Inputs/day4part2sample.txt", true, 16)]
    [InlineData("Inputs/day4.txt", false, 7835)]
    [InlineData("Inputs/day4.txt", true, 1832)]
    public void Day4(string path, bool part2, int expected)
    {
       string[] inputs = File.ReadAllLines(path);
       var day = new Day4();
       int n = day.Solve(inputs, part2);
       Assert.Equal(expected, n);
    }
}