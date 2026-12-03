namespace AoC26;

public class Day3
{
    public int Solve(string[] input, bool part2)
    {
        return part2 ? Solve2(input) : Solve1(input);
    }

    private int Solve1(string[] input)
    {
        int squares = 0;
        for (int r1 = 0; r1 < input.Length; r1++)
        {
            for (int r2 = r1 + 1; r2 < input.Length; r2++)
            {
                int distance = r2 - r1;
                string rowA = input[r1];
                string rowB = input[r2];

                for (int position = 0; position + distance < rowA.Length; position++)
                {
                    if ((rowA[position] == '#' && rowB[position] == '#') &&
                        (rowA[position + distance] == '#' && rowB[position + distance] == '#'))
                    {
                        squares++;
                    }
                }
            }
        }

        return squares;
    }
    
    private int Solve2(string[] input)
    {
        TimeSpan start = DateTime.UtcNow.TimeOfDay;
        int rows = input.Length;
        int cols = input[0].Length;
        
        var points = new List<(int r, int c)>();
        for (int r = 0; r < input.Length; r++)
        {
            for (int c = 0; c < input[r].Length; c++)
            {
                if (input[r][c] == '#') points.Add((r, c));
            }
        }

        var squares = new HashSet<string>();
        
        for (int p1 = 0; p1 < points.Count; p1++)
        {
            (int r1, int c1) = points[p1];
            
            for (int p2 = p1 + 1; p2 < points.Count; p2++)
            {
                (int r2, int c2) = points[p2];
                
                if ((r1 + c1) % 2 != (r2 + c2) % 2) continue;

                int p3r = (r1 + r2 + c2 - c1) / 2;
                int p3c = (c1 + c2 + r1 - r2) / 2;
                int p4r = (r1 + r2 - c2 + c1) / 2;
                int p4c = (c1 + c2 - r1 + r2) / 2;

                if (p3r < 0 || p3r >= rows || p3c < 0 || p3c >= cols) continue;
                if (p4r < 0 || p4r >= rows || p4c < 0 || p4c >= cols) continue;
                if (input[p3r][p3c] != '#' || input[p4r][p4c] != '#') continue;
                
                var square = new (int r, int c)[] { (r1, c1), (r2, c2), (p3r, p3c), (p4r, p4c) };
                Array.Sort(square, (x, y) => x.r != y.r ? x.r - y.r : x.c - y.c);
                string key = string.Join(",", square.Select(x => $"{x.r}-{x.c}"));

                _ = squares.Add(key);
            }
        }
        var time = DateTime.UtcNow.TimeOfDay.Subtract(start).TotalSeconds;
        Console.WriteLine($"Solved time: {time}s");
        return squares.Count;

    }
}