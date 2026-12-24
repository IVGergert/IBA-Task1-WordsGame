using WordsGame.Constants;
using WordsGame.Exceptions;
using WordsGame.Models;

namespace WordsGame.Services;

/// <summary>Управляет партией: ввод, таймер хода, проверка слов и смена игроков.</summary>
public static class GameService
{
    /// <summary>Язык текущей партии; нужен Program.cs для сообщений об ошибках верхнего уровня.</summary>
    public static Language CurrentLanguage { get; private set; } = Language.English;

    /// <summary>Запускает партию: выбор языка, создание игроков, исходное слово и игровой цикл.</summary>
    public static void StartGame()
    {
        var language = ConsoleService.InputLanguage();
        CurrentLanguage = language;

        var player1 = CreatePlayer(language, 1);
        var player2 = CreatePlayer(language, 2);
        Console.WriteLine();

        // Автор исходного слова выбирается случайно; по правилам он ходит вторым.
        var sourceWordAuthor = Random.Shared.Next(2) == 0
            ? player1
            : player2;

        var sourceWord = ReadSourceWord(language, sourceWordAuthor);

        var gameState = GameRules.CreateInitialState(
            player1,
            player2,
            sourceWordAuthor,
            sourceWord,
            language);

        Console.WriteLine();
        RunGameLoop(gameState);
    }

    private static Player CreatePlayer(Language language, int id)
    {
        var name = ConsoleService.InputName(language, id);
        return new Player(id, name);
    }

    /// <summary>Запрашивает исходное слово, пока игрок не введёт корректное.</summary>
    private static string ReadSourceWord(Language language, Player author)
    {
        while (true)
        {
            var sourceWord = ConsoleService.InputSourceWord(author, language);

            try
            {
                ValidationService.ValidateSourceWord(sourceWord);
                return sourceWord;
            }
            catch (ValidationException e)
            {
                // Ошибка не завершает игру: показываем сообщение и запрашиваем слово снова.
                ConsoleService.ShowError(language, e.Error);
            }
        }
    }

    /// <summary>Принимает слова, пока время хода не закончится.</summary>
    private static void RunGameLoop(GameState state)
    {
        while (true)
        {
            var word = ReadWord(state);
            if (word is null)
            {
                ConsoleService.ShowGameOver(state);
                return;
            }

            ConsoleService.ShowAcceptedWord(state.Language, state.CurrentPlayer, word);
            state = GameRules.MoveToNextTurn(state, word);
        }
    }

    /// <summary>
    /// Проводит один ход: запускает таймер и читает слово до истечения времени.
    /// Возвращает null, если время вышло.
    /// </summary>
    private static string? ReadWord(GameState state)
    {
        // Дедлайн фиксируется на весь ход: неверные слова не сбрасывают и не продлевают время.
        var deadline = DateTime.UtcNow.AddSeconds(GameConstants.TurnSeconds);

        using var cancellationToken = new CancellationTokenSource();
        using var timer = new System.Timers.Timer(GameConstants.TurnSeconds * 1000.0)
        {
            AutoReset = false
        };

        // По истечении времени отменяем токен, чтобы InputWord перестал ждать ввод.
        timer.Elapsed += (_, _) => cancellationToken.Cancel();
        timer.Start();

        while (!cancellationToken.IsCancellationRequested)
        {
            var secondsLeft = (int)Math.Ceiling((deadline - DateTime.UtcNow).TotalSeconds);
            ConsoleService.ShowTurn(state, secondsLeft);

            var word = ConsoleService.InputWord(state.Language, cancellationToken.Token);
            if (word is null) return null;

            try
            {
                ValidationService.ValidateWord(word, state);
                return word;
            }
            catch (ValidationException e)
            {
                // Неверное слово не завершает ход: показываем ошибку и продолжаем с тем же дедлайном.
                ConsoleService.ShowError(state.Language, e.Error);
            }
        }

        return null;
    }
}
