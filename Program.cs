using leetcode_challenge.classes;

internal class Program
{
    private static void Main(string[] args)
    {
        TwoSum twoSum = new TwoSum();
        var result = twoSum.find([2, 7, 11, 15], 9);
        Console.WriteLine("[{0}]", string.Join(", ", result));
    }
}