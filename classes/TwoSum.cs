using System;
using System.Collections;

namespace leetcode_challenge.classes
{
    public class TwoSum
    {
        // Brute force / O(N^2)
        // public int[] find(int[] nums, int target)
        // {
        //     for (int i = 0; i < nums.Length; i++)
        //     {
        //         for (int j = 0; j < (i + 1); j++)
        //         {
        //             if (nums[i] + nums[j] == target)
        //             {
        //                 return [i, j];
        //             }
        //         }
        //     }

        //     return [0,0];
        // }

        // more optimal solution / O(N)
        public int[] find(int[] nums, int target)
        {
            Dictionary<int, int> seen = new Dictionary<int, int>();
            for (int i = 0; i < nums.Length; i++)
            {
                int diff = target - nums[i];
                if (seen.ContainsKey(diff))
                {
                    return [seen[diff], i];
                }
                else
                {
                    seen[nums[i]] = i;
                }
            }
            return [0, 0];
        }
    }
}