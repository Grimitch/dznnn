namespace StudentStringTools
{
    public interface ITextService
    {
        string ReverseText(string input);
        int GetWordCount(string input);
        bool CheckPalindrome(string input);
    }
}
