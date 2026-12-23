using WordsGame.Constants;
using WordsGame.Models;

namespace WordsGame.Services;

public static class GameService
{
    public static void StartGame()
    {
        var language = ConsoleService.InputLanguage();
        
        var player1 = CreatePlayer(language, 1);
        var player2 = CreatePlayer(language, 2);
        
        var gameState = CreateInitialGameState(
            player1, 
            player2,
            language);

        if (gameState is null) return;
        
        Console.WriteLine();
        RunGameLoop(gameState);
    }
    
    
    private static Player CreatePlayer(Language language, int id)
    {
        var name = ConsoleService.InputName(language, id);
        return new Player(id, name);
    }
    
    private static GameState? CreateInitialGameState(Player player1, Player player2, Language language)
    {
        var sourceWordAuthor = Random.Shared.Next(2) == 0 
            ? player1 
            : player2; 
        
        var startingPlayer = sourceWordAuthor.Id == player1.Id 
            ? player2 
            : player1;
        
        var sourceWord = ReadSourceWord(language, sourceWordAuthor);
        
        if (sourceWord is null) return null;

        var sourceLetterCounts = ValidationService.CountLetters(sourceWord);

        var usedWordsByPlayer = new Dictionary<int, IReadOnlyList<string>>
        {
            [player1.Id] = [],
            [player2.Id] = []
        };
        
        return new GameState(
            sourceWord, 
            sourceLetterCounts, 
            usedWordsByPlayer, 
            player1, 
            player2, 
            startingPlayer.Id,
            language);
    }
    
    private static string? ReadSourceWord(Language language, Player author)
    {
        while (true)
        {
            var sourceWord = ConsoleService.InputSourceWord(author, language);
            if (sourceWord is null) return null;

            var validationError = ValidationService.ValidateSourceWord(sourceWord);
            if (validationError is null) return sourceWord;
            
            ConsoleService.ShowError(language, validationError);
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

            ConsoleService.ShowAcceptedWord(state.CurrentPlayer, word);
            state = MoveToNextTurn(state, word);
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
            ConsoleService.ShowTurn(state,  secondsLeft);
            
            var word = ConsoleService.InputWord(state.Language, cancellationToken.Token);
            if (word is null) return null;
            
            var validationError = ValidationService.ValidateWord(word, state);
            if (validationError is null) return word;
            
            ConsoleService.ShowError(state.Language, validationError);
        }

        return null;
    }
    
    private static GameState MoveToNextTurn(GameState state, string word)
    {
        var updatedHistory = state.UsedWordsByPlayer.ToDictionary(e => e.Key, e => e.Value);
        updatedHistory[state.CurrentPlayerId] = [.. updatedHistory[state.CurrentPlayerId], word];
        
        return state with
        {
            UsedWordsByPlayer = updatedHistory,
            CurrentPlayerId = state.OtherPlayer.Id
        };
    }


}