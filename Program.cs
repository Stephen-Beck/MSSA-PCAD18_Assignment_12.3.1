/*
LeetCode 1047. Remove All Adjacent Duplicates In String

public class Solution {
    public string RemoveDuplicates(string s) {
        
    }
}
*/

/*
You are given a string s consisting of lowercase English letters. 
A duplicate removal consists of choosing two adjacent and equal letters and removing them.

We repeatedly make duplicate removals on s until we no longer can.

Return the final string after all such duplicate removals have been made. It can be proven that the answer is unique.

    Example 1:
        Input: s = "abbaca"
        Output: "ca"
        Explanation:
            For example, in "abbaca" we could remove "bb" since the letters are adjacent and equal, 
            and this is the only possible move. The result of this move is that the string is "aaca", 
            of which only "aa" is possible, so the final string is "ca".

    Example 2:
        Input: s = "azxxzy"
        Output: "ay" 
*/
using System.Text;

namespace Assignment_12._3._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string s;

            s = "abbaca";
            Console.WriteLine($"Input: s = \"{s}\"");
            Console.WriteLine($"Output: \"{RemoveDuplicates(s)}\"\n"); // Expected: "ca"

            s = "azxxzy";
            Console.WriteLine($"Input: s = \"{s}\"");
            Console.WriteLine($"Output: \"{RemoveDuplicates(s)}\"\n"); // Expected: "ay"

            // Custom test cases
            s = "abbacdde";
            Console.WriteLine($"Input: s = \"{s}\"");
            Console.WriteLine($"Output: \"{RemoveDuplicates(s)}\"\n"); // Expected: "ce"

            s = "abcd";
            Console.WriteLine($"Input: s = \"{s}\"");
            Console.WriteLine($"Output: \"{RemoveDuplicates(s)}\"\n"); // Expected: "abcd"

            s = "aabbaa";
            Console.WriteLine($"Input: s = \"{s}\"");
            Console.WriteLine($"Output: \"{RemoveDuplicates(s)}\"\n"); // Expected: ""

            s = "aabcca";
            Console.WriteLine($"Input: s = \"{s}\"");
            Console.WriteLine($"Output: \"{RemoveDuplicates(s)}\"\n"); // Expected: "ba"

            s = "abcddcba";
            Console.WriteLine($"Input: s = \"{s}\"");
            Console.WriteLine($"Output: \"{RemoveDuplicates(s)}\"\n"); // Expected: ""

            s = "a";
            Console.WriteLine($"Input: s = \"{s}\"");
            Console.WriteLine($"Output: \"{RemoveDuplicates(s)}\"\n"); // Expected: "a"

            s = "aaaaaaaaa";
            Console.WriteLine($"Input: s = \"{s}\"");
            Console.WriteLine($"Output: \"{RemoveDuplicates(s)}\"\n"); // Expected "a"
        }

        static string RemoveDuplicates(string s)
        {
            // Return edge case where string length is <2
            if (s.Length < 2) return s;

            #region Second Attempt; I figured I could use a stack since I'm just walking through a string
            Stack<char> cStack = new();

            int c = 0;
            while (c < s.Length)
            {
                if (cStack.Count ==0 || s[c] != cStack.Peek())
                {
                    cStack.Push(s[c]);
                }
                else
                {
                    cStack.Pop();
                }

                c++;
            }

            //return String.Join("", cStack.Reverse()); // I believe this is what is slowing things down, so I refactored it below

            // Avoids .Reverse(), so it should be faster? (it was)
            char[] result = new char[cStack.Count];
            for (int j = result.Length-1; j >= 0; j--)
            {
                result[j] = cStack.Pop();
            }
            //return String.Join("", result);
            return new string(result);
            // I learned that new string() directly copies the contents of the char[] into a string in a single operation whereas
            // String.Join enumerates through char[] and builds temporary strings for each element as it goes, concatenating them together into one string at the end
            #endregion



            #region First Attempt; Worked, but timed out on LeetCode
            StringBuilder sb = new(s);
            int i = 0; // Start at first letter
            int changes = 0;

            while (i < sb.Length - 1)
            {
                // If current character matches the next character
                if (sb[i] == sb[i + 1])
                {
                    // Remove current and next character from string
                    sb.Remove(i, 2);
                    changes++;
                }
                else i++;
            }

            if (changes == 0) return sb.ToString();
            else return RemoveDuplicates(sb.ToString());
            #endregion
        }
    }
}
