namespace AoC26;

public class Day4
{
    public int Solve(string[] inputs, bool part2)
    {
        string[] barcodes = part2 ? [string.Join("", inputs)] : inputs; 
        
        int total = 0;
        foreach (string barcode in barcodes)
        {
            var known = new List<(int i, char c)>();

            for (int i = 0; i < barcode.Length; i++)
            {
                if (barcode[i] == '?') continue;
                known.Add((i, barcode[i]));
            }

            for (int n = 1; n <= barcode.Length; n++)
            {
                var matches = new Dictionary<int, char>();
                bool valid = true;
                foreach ((int i, char c) kv in known)
                {
                    int remainder = kv.i % n;
                    
                    if (!matches.TryAdd(remainder, kv.c))
                    {
                        if (matches[remainder] != kv.c)
                        {
                            valid = false;
                            break;
                        }
                    }
                    
                }

                if (valid)
                {
                    total += n;
                    break;
                }
            }
        }
        
        return total;
    }
}