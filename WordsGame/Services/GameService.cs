using WordsGame.Constants;
using WordsGame.Exceptions;
using WordsGame.Models;

namespace WordsGame.Services;

public static class GameService
{
    public static Language CurrentLanguage { get; private set; } = Language.English;

    public static void StartGame()
    {
        var language = ConsoleService.InputLanguage();
        CurrentLanguage = language;

        var player1 = CreatePlayer(language, 1);
        var player2 = CreatePlayer(language, 2);
        Console.WriteLine();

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
                ConsoleService.ShowError(language, e.Error);
            }
        }
    }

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

    private static string? ReadWord(GameState state)
    {
        var deadline = DateTime.UtcNow.AddSeconds(GameConstants.TurnSeconds);

        using var cancellationToken = new CancellationTokenSource();
        using var timer = new System.Timers.Timer(GameConstants.TurnSeconds * 1000.0)
        {
            AutoReset = false
        };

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
                ConsoleService.ShowError(state.Language, e.Error);
            }
        }

        return null;
    }
}
