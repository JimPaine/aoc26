using System.Numerics;

namespace AoC26;

public class Day3BitFun
{
    public int Solve(string[] inputs, bool day2)
    {
        var rows = this.Unpack(inputs);
        int squares = 0;
        
        for (int y1 = 0; y1 < inputs.Length -1; y1++)
        {
            for (int y2 = 1; y2 < inputs.Length; y2++)
            {
                if (y1 == y2) continue;
                int distance = y2 - y1;
                int n = rows[y1] & rows[y2];
                int corners = n & (n >> distance);

                if (corners == 0) continue;
                
                for (int position = 0; position < 32; position++)
                {
                    if ((corners & (1 << position)) != 0)
                    {
                        squares++;
                    }
                }
            }
        }
        
        return squares;
    }
    
    private int[] Unpack(string[] inputs)
    {
        var rows = new List<int>();
        foreach (string input in inputs)
        {
           string bin = input.Replace(".", "0").Replace("#", "1");
           int n = Convert.ToInt32(bin, 2);
           rows.Add(n);
        }

        return rows.ToArray();
    }
}