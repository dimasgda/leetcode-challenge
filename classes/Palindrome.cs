using System;

namespace leetcode_challenge.classes
{
    public class Palindrome
    {
        // convert to string
        // public static bool isPalindrome(int x)
        // {
        //     string reversed = string.Join("", x.ToString().Reverse());
        //     return int.Parse(reversed) == x;
        // }

        // without convert to string
        public static bool IsPalindrome(int x)
        {
            if (x == 0) return true;
            if (x % 10 == 0) return false;
            if (x <= 0) return false;

            int reversed = 0;
            int og = x;
            while (og > 0)
            {
                int lastDigit = og % 10;
                reversed = reversed * 10 + lastDigit;
                og /= 10;
            }
            if (reversed == x) return true;
            return false;
        }
    }
}