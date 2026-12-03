namespace AoC26;

public class Day3
{
    public int Solve(string[] input, bool part2)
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
}