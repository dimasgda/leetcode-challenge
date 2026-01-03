using System;

namespace leetcode_challenge.classes;

public class RomanToInt
{
    public static int Convert(string input)
    {

        Dictionary<char, int> pairs = new()
        {
            {'I', 1},
            {'V', 5},
            {'X', 10},
            {'L', 50},
            {'C', 100},
            {'D', 500},
            {'M', 1000},
        };

        int total = 0;
        for (int i = 0; i < (input.Length - 1); i++)
        {
            if (pairs[input[i]] < pairs[input[i + 1]])
            {
                total -= pairs[input[i]];
            }
            else
            {
                total += pairs[input[i]];
            }
        }
        return total += pairs[input[^1]];
    }
}
