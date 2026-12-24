namespace WordsGame.Models;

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
