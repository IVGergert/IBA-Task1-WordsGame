namespace WordsGame.Models;

/// <summary>Код ошибки проверки слова; по нему выбирается текст сообщения.</summary>
public enum ValidationError
{
    Empty,
    NotLetters,
    LengthSourceWord,
    LengthWord,
    SameAsSource,
    AlreadyUsedWord,
    InvalidLetters,
    TooMany
}
