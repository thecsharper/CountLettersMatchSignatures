Console.WriteLine(Solution.OriginalDigits("niesevehrtfeev"));     // "357"
Console.WriteLine(Solution.OriginalDigits("owoztneoer"));         // "012"
Console.WriteLine(Solution.OriginalDigits("fviefuro"));           // "45"
Console.WriteLine(Solution.OriginalDigits("esnix"));              // "6"
Console.WriteLine(Solution.OriginalDigits("zerozero"));           // "00"
Console.WriteLine(Solution.OriginalDigits("enneevight"));         // "98"

public class Solution
{
    private static readonly string[] Numbers = {
        "zero", "one", "two", "three", "four",
        "five", "six", "seven", "eight", "nine"
    };

    private static readonly int[] UniqueOrder = {
        0, 8, 2, 6, 4, 5, 7, 3, 1, 9   // order that uses unique letters first
    };

    public static string OriginalDigits(string s)
    {
        var count = new int[26];
        foreach (char c in s)
            count[c - 'a']++;

        var result = new int[10];

        // Process in order that eliminates unique letters
        foreach (var num in UniqueOrder)
        {
            var times = int.MaxValue;

            foreach (var c in Numbers[num])
            {
                times = Math.Min(times, count[c - 'a']);
            }

            if (times == int.MaxValue) times = 0; // no occurrences

            result[num] = times;

            // Subtract the letters used
            foreach (var c in Numbers[num])
            {
                count[c - 'a'] -= times;
            }
        }

        // Build sorted result string
        var builder = new List<char>();
        for (var i = 0; i <= 9; i++)
        {
            for (var j = 0; j < result[i]; j++)
            {
                builder.Add((char)('0' + i));
            }
        }

        return new string(builder.ToArray());
    }
}