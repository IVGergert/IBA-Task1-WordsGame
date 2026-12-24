using System.Text;
using WordsGame.Constants;
using WordsGame.Models;

namespace WordsGame.Services;

/// <summary>Весь ввод и вывод в консоль: меню, слова, ошибки и итоги игры.</summary>
public static class ConsoleService
{
    /// <summary>Запрашивает язык игры: 1 (русский) или 2 (английский).</summary>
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

    /// <summary>Читает имя игрока, пока строка не станет непустой.</summary>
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

    /// <summary>Читает исходное слово и приводит его к нижнему регистру.</summary>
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

    /// <summary>
    /// Читает слово посимвольно, чтобы ожидание можно было прервать через CancellationToken.
    /// Возвращает null, если время хода истекло.
    /// </summary>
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
            // Console.KeyAvailable не блокирует поток, поэтому ждём нажатия с небольшой паузой.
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

    /// <summary>Показывает текущий ход, оставшееся время и исходное слово.</summary>
    public static void ShowTurn(GameState state, int secondsLeft)
    {
        Console.WriteLine(LocalizationService.GetString(state.Language, "TurnStatus", state.CurrentPlayer.Name,
            secondsLeft, state.SourceWord));
    }

    /// <summary>Сообщает, что слово принято.</summary>
    public static void ShowAcceptedWord(Language language, Player player, string word)
    {
        Console.WriteLine(LocalizationService.GetString(
            language,
            "AcceptedWord",
            player.Name,
            word));

        Console.WriteLine();
    }

    /// <summary>Выводит локализованное сообщение для кода ошибки валидации.</summary>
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

    /// <summary>Выводит итоги: проигравшего, победителя и слова обоих игроков.</summary>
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

    /// <summary>Выводит слова одного игрока или "-", если слов ещё нет.</summary>
    private static void ShowPlayerWords(GameState state, Player player)
    {
        var words = state.UsedWordsByPlayer[player.Id];
        var text = words.Count == 0 ? "-" : string.Join(", ", words);
        Console.WriteLine($"{player.Name}: {text}");
    }

    /// <summary>Читает строку; при завершении ввода бросает EndOfStreamException (IOException).</summary>
    private static string ReadLineOrThrow(Language language) =>
        Console.ReadLine() ?? throw new EndOfStreamException(
            LocalizationService.GetString(language, "InputEnded"));
}
