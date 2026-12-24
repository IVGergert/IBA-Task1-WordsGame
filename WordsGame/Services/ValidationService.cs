using WordsGame.Constants;
using WordsGame.Exceptions;
using WordsGame.Models;

namespace WordsGame.Services;

/// <summary>Проверки слов по правилам игры; при нарушении бросает ValidationException.</summary>
public static class ValidationService
{
    /// <summary>Проверяет исходное слово: не пустое, только буквы, длина 8–30.</summary>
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

    /// <summary>
    /// Проверяет слово игрока: только буквы, длина от 2 до длины исходного слова,
    /// не совпадает с исходным, ещё не использовалось и не превышает количество букв в исходном слове.
    /// </summary>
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

    /// <summary>Считает, сколько раз каждая буква встречается в слове.</summary>
    public static Dictionary<char, int> CountLetters(string word) =>
        word.GroupBy(c => c)
            .ToDictionary(group => group.Key, group => group.Count());
}
