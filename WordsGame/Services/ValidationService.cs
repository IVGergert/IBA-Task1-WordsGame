using WordsGame.Constants;
using WordsGame.Exceptions;
using WordsGame.Models;

namespace WordsGame.Services;

public static class ValidationService
{
    public static void ValidateSourceWord(string sourceWord)
    {
        if (sourceWord.Length == 0) throw new ValidationException(ValidationError.Empty);

        if (!sourceWord.All(char.IsLetter)) throw new ValidationException(ValidationError.NotLetters);

        if (sourceWord.Length < GameConstants.MinSourceWordLength ||
            sourceWord.Length > GameConstants.MaxSourceWordLength)
        {
            throw new ValidationException(ValidationError.LengthSourceWord);
        }
    }

    public static void ValidateWord(string word, GameState state)
    {
        if (word.Length == 0) throw new ValidationException(ValidationError.Empty);

        if (!word.All(char.IsLetter)) throw new ValidationException(ValidationError.NotLetters);

        if (word.Length < GameConstants.MinWordLength || word.Length > state.SourceWord.Length)
        {
            throw new ValidationException(ValidationError.LengthWord);
        }

        if (word == state.SourceWord) throw new ValidationException(ValidationError.SameAsSource);

        if (state.UsedWordsByPlayer
            .Values
            .Any(words => words.Contains(word)))
        {
            throw new ValidationException(ValidationError.AlreadyUsedWord);
        }

        var wordLetterCounts = CountLetters(word);

        foreach (var letter in wordLetterCounts)
        {
            if (!state.SourceCountLetters.TryGetValue(letter.Key, out var availableCount))
            {
                throw new ValidationException(ValidationError.InvalidLetters);
            }

            if (letter.Value > availableCount)
            {
                throw new ValidationException(ValidationError.TooMany);
            }
        }
    }

    public static Dictionary<char, int> CountLetters(string word) =>
        word.GroupBy(c => c)
            .ToDictionary(group => group.Key, group => group.Count());
}
