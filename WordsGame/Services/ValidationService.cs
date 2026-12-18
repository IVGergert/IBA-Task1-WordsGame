using WordsGame.Constants;
using WordsGame.Models;

namespace WordsGame.Services;

public static class ValidationService
{ 
    public static string? ValidateSourceWord(string sourceWord)
    {
        if (sourceWord.Length == 0) return "ErrorEmpty";
        
        if (!sourceWord.All(char.IsLetter)) return "ErrorNotLetters";
        
        if (sourceWord.Length < GameConstants.MinSourceWordLength || 
            sourceWord.Length > GameConstants.MaxSourceWordLength) return "ErrorLengthSourceWord";
        
        return null;
    }
    public static string? ValidateWord(string word, GameState state)
    {
        if (word.Length == 0) return "ErrorEmpty";
        
        if (!word.All(char.IsLetter)) return "ErrorNotLetters";
        
        if (word.Length < GameConstants.MinWordLength || 
            word.Length > state.SourceWord.Length) return "ErrorLengthWord";

        if (word == state.SourceWord) return "ErrorSameAsSource";

        if (state.UsedWords.Contains(word)) return "ErrorAlreadyUsed";
        
        var wordLetters = GetLetterCounts(word);

        foreach (var letter in wordLetters)
        {
            if (!state.sourceCountLetters.ContainsKey(letter.Key)) return "ErrorInvalidLetters";

            if (letter.Value > state.sourceCountLetters[letter.Key]) return "ErrorTooMany";
        }
        
        return null;
    }

    public static Dictionary<char, int> GetLetterCounts(string word) => 
        word.GroupBy(c => c).ToDictionary(g => g.Key, g => g.Count());
}