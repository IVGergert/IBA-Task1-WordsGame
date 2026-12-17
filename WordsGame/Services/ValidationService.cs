using WordsGame.Constants;

namespace WordsGame.Services;

public static class ValidationService
{ 
    public static string? ValidateSourceWord(string sourceWord)
    {
        if (sourceWord.Length == 0) return "ErrorEmpty";
        
        if (!sourceWord.All(char.IsLetter)) return "ErrorNotLetters";
        
        if (sourceWord.Length < GameConstants.MinSourceWordLength || sourceWord.Length > GameConstants.MaxSourceWordLength) return "ErrorLengthSourceWord";
        
        return null;
    }
    public static string? ValidateWord(string word)
    {
        if (word.Length == 0) return "ErrorEmpty";
        
        if (!word.All(char.IsLetter)) return "ErrorNotLetters";
        
        if (word.Length < GameConstants.MinWordLength) return "ErrorLengthWord";
    
        // TODO: равно исходному слову
        // TODO: уже было в state.UsedWords
        // TODO: буквы и их количество из state.SourceWord
        
        return null;
    }
}