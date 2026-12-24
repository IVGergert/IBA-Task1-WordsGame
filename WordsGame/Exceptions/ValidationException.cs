using WordsGame.Models;

namespace WordsGame.Exceptions;

/// <summary>
/// Исключение проверки слова. Хранит код ошибки, который GameService
/// передаёт в ConsoleService для вывода сообщения.
/// </summary>
public class ValidationException : Exception
{
    /// <summary>Код ошибки валидации.</summary>
    public ValidationError Error { get; }

    public ValidationException(ValidationError error) : base(error.ToString())
    {
        Error = error;
    }
}
