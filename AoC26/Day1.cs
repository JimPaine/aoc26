namespace AoC26;

public class Day1 : IDay
{
    public int Solve(string[] lines, bool part2 = false)
    {
        var counts = new Dictionary<int, int>();

        foreach (string line in lines)
        {
            int n = int.Parse(line);
            counts[n] = counts.TryGetValue(n, out int x) ? x + 1 : 1;
        }

        var ordered = !part2 
            ? counts.OrderByDescending(kv => kv.Value).Select(kv => kv.Key).ToList() 
            : counts.OrderBy(kv => kv.Value).Select(kv => kv.Key).ToList();
        
        return ordered[0] * ordered[1] * ordered[2];
    }
}