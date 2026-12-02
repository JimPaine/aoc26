namespace AoC26;

public class Day2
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

        var instructions = lines[0].ToCharArray().Select(x => map[x]);
        int current = 0;
        int totalMoves = 0;

        if (part2) instructions = instructions.OrderDescending();
            
        foreach (char instruction in instructions)
        {
            int moves = (instruction - current + 6) % 6;
            moves = moves == 0 ? 6 : moves;
            totalMoves += moves; 
            current = instruction;
            
        }
        return totalMoves;
    }
}