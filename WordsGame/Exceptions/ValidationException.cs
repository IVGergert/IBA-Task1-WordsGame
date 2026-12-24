using WordsGame.Models;

namespace WordsGame.Exceptions;

public class ValidationException : Exception
{
    public ValidationError Error { get; }

    public ValidationException(ValidationError error) : base(error.ToString())
    {
        Error = error;
    }
}
