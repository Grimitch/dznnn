using System;
using System.Linq;

namespace StudentStringTools
{
    public class TextHelper : ITextService
    {
        public string ReverseText(string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;

            char[] chars = input.ToCharArray();
            Array.Reverse(chars);
            return new string(chars);
        }

        public int GetWordCount(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return 0;

            return input.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
        }

        public bool CheckPalindrome(string input)
        {
            if (string.IsNullOrEmpty(input))
                return false;

            var cleaned = input.ToLower().Replace(" ", "");
            var reversed = new string(cleaned.Reverse().ToArray());

            return cleaned == reversed;
        }
    }
}
