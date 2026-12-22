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

        if (state.UsedWordsByPlayer.Values
            .Any(words => words.Contains(word)))
        {
            return "ErrorAlreadyUsedWord";
        }
        
        var wordLetterCounts = CountLetters(word);

        foreach (var letter in wordLetterCounts)
        {
            if (!state.SourceCountLetters.TryGetValue(letter.Key, out var availableCount)) return "ErrorInvalidLetters";

            if (letter.Value > availableCount) return "ErrorTooMany";
        }
        
        return null;
    }

    public static Dictionary<char, int> CountLetters(string word) => 
        word
            .GroupBy(c => c)
            .ToDictionary(group => group.Key, group => group.Count());
}