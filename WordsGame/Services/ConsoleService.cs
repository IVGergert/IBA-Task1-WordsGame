using System.Text;
using WordsGame.Constants;
using WordsGame.Models;

namespace WordsGame.Services;

public static class ConsoleService
{
    public static Language InputLanguage()
    {

        while (true)
        {
            Console.Write(LocalizationService.GetString(Language.English, "ChooseLanguage"));
            var language = ReadLineOrThrow(Language.English).Trim();

            switch (language)
            {
                case "1": return Language.Russian;
                case "2": return Language.English;
            }

            Console.WriteLine(LocalizationService.GetString(Language.English, "InvalidChoice"));
            Console.WriteLine();
        }
    }

    public static string InputName(Language language, int id)
    {
        while (true)
        {
            Console.Write(LocalizationService.GetString(language, "EnterName", id));
            var name = ReadLineOrThrow(language).Trim();

            if (name.Length > 0) return name;

            ShowError(language, ValidationError.Empty);
        }
    }

    public static string InputSourceWord(Player author, Language language)
    {
        Console.Write(LocalizationService.GetString(
            language,
            "EnterSourceWord",
            author.Name,
            GameConstants.MinSourceWordLength,
            GameConstants.MaxSourceWordLength)
        );

        return ReadLineOrThrow(language).Trim().ToLowerInvariant();
    }

    public static string? InputWord(Language language, CancellationToken token)
    {
        Console.Write(LocalizationService.GetString(
            language,
            "EnterWord",
            GameConstants.MinWordLength)
        );

        var buffer = new StringBuilder();

        while (!token.IsCancellationRequested)
        {
            if (!Console.KeyAvailable)
            {
                Thread.Sleep(15);
                continue;
            }

            var key = Console.ReadKey(true);

            if (key.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                return buffer.ToString().Trim().ToLowerInvariant();
            }

            if (key.Key == ConsoleKey.Backspace)
            {
                if (buffer.Length > 0)
                {
                    buffer.Length--;
                    Console.Write("\b \b");
                }

                continue;
            }

            if (!char.IsControl(key.KeyChar))
            {
                buffer.Append(key.KeyChar);
                Console.Write(key.KeyChar);
            }
        }

        return null;
    }

    public static void ShowTurn(GameState state, int secondsLeft)
    {
        Console.WriteLine(LocalizationService.GetString(state.Language, "TurnStatus", state.CurrentPlayer.Name,
            secondsLeft, state.SourceWord));
    }

    public static void ShowAcceptedWord(Language language, Player player, string word)
    {
        Console.WriteLine(LocalizationService.GetString(
            language,
            "AcceptedWord",
            player.Name,
            word));

        Console.WriteLine();
    }

    public static void ShowError(Language language, ValidationError error)
    {
        var errorKey = error switch
        {
            ValidationError.Empty => "ErrorEmpty",
            ValidationError.NotLetters => "ErrorNotLetters",
            ValidationError.LengthSourceWord => "ErrorLengthSourceWord",
            ValidationError.LengthWord => "ErrorLengthWord",
            ValidationError.SameAsSource => "ErrorSameAsSource",
            ValidationError.AlreadyUsedWord => "ErrorAlreadyUsedWord",
            ValidationError.InvalidLetters => "ErrorInvalidLetters",
            ValidationError.TooMany => "ErrorTooMany",
            _ => throw new ArgumentOutOfRangeException(nameof(error), error, null)
        };

        Console.WriteLine(LocalizationService.GetString(
            language,
            errorKey,
            GameConstants.MinSourceWordLength,
            GameConstants.MaxSourceWordLength,
            GameConstants.MinWordLength));

        Console.WriteLine();
    }

    public static void ShowGameOver(GameState state)
    {
        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine(LocalizationService.GetString(state.Language, "GameOverTitle"));
        Console.WriteLine(LocalizationService.GetString(state.Language, "TimeUp", state.CurrentPlayer.Name));
        Console.WriteLine(LocalizationService.GetString(state.Language, "Winner", state.OtherPlayer.Name));
        Console.WriteLine();
        Console.WriteLine(LocalizationService.GetString(state.Language, "PlayersWords"));

        ShowPlayerWords(state, state.Player1);
        ShowPlayerWords(state, state.Player2);
    }

    private static void ShowPlayerWords(GameState state, Player player)
    {
        var words = state.UsedWordsByPlayer[player.Id];
        var text = words.Count == 0 ? "-" : string.Join(", ", words);
        Console.WriteLine($"{player.Name}: {text}");
    }

    private static string ReadLineOrThrow(Language language) =>
        Console.ReadLine() ?? throw new EndOfStreamException(
            LocalizationService.GetString(language, "InputEnded"));
}
