namespace AoC26;

public class Day2 : IDay
{
    public int Solve(string[] lines, bool part2 = false)
    {
        var map = new Dictionary<char, int>() 
        {
            { 'r', 6 },
            { 'o', 1 },
            { 'y', 2 },
            { 'g', 3 },
            { 'b', 4 },
            { 'v', 5 },
        };

        char[] instructions = lines[0].ToCharArray();
        int current = 0;
        int totalMoves = 0;

        if (part2)
        { 
            instructions = instructions.OrderByDescending(x => map[x]).ToArray();
        }
            
        foreach (char instruction in instructions)
        {
            int newPosition = map[instruction];
            int moves = (newPosition - current + 6) % 6;
            moves = moves == 0 ? 6 : moves;
            totalMoves += moves; 
            current = newPosition;
            
        }
        return totalMoves;
    }
}