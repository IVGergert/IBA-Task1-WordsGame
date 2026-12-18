using WordsGame.Constants;
using WordsGame.Models;

namespace WordsGame.Services;

public static class GameService
{
    public static void Game()
    {
        var language = ConsoleService.InputLanguage();
        var player1 = CreateUser(language, 1);
        var player2 = CreateUser(language, 2);
        var state = CreateInitialState(player1, player2, language);
        
        PlayGame(state);
    }
    
    private static User CreateUser(Language language, int number)
    {
        var name = ConsoleService.InputName(language, number);
        return new User(number, name);
    }
    
    private static GameState CreateInitialState(User player1, User player2, Language language)
    {
        var author = Random.Shared.Next(2) == 0 ? player1 : player2; 
        var firstPlayer = author == player1 ? player2 : player1;
        
        var sourceWord = AskSourceWord(language, author); 
        var sourceCountLatters = ValidationService.GetLetterCounts(sourceWord);
        
        return new GameState(sourceWord, sourceCountLatters,new List<string>(), player1, player2, firstPlayer.Id,language);
    }
    
    private static string AskSourceWord(Language language, User author)
    {
        var inputSourceWord = ConsoleService.InputSourceWord(author, language);
        var error = ValidationService.ValidateSourceWord(inputSourceWord);

        if (error is null) return inputSourceWord;
        
        ConsoleService.ShowError(language, error);
        return AskSourceWord(language, author);
    }
    
    private static string AskWord(GameState state, DateTime deadline)
    {
        
        var secondLeft = (int)Math.Ceiling((deadline - DateTime.Now).TotalSeconds);
        ConsoleService.ShowTimeLeft(state.Language, secondLeft);
        
        var inputWord = ConsoleService.InputWord(state.Language);
        var error = ValidationService.ValidateWord(inputWord, state);
        
        if (error is null) return inputWord;
        
        ConsoleService.ShowError(state.Language, error);
        return AskWord(state, deadline);
    }
    
    private static void PlayGame(GameState state)
    {
        ConsoleService.ShowTurn(state);
        ConsoleService.ShowSourceWord(state);
        
        var deadline = DateTime.Now.AddSeconds(GameConstants.TurnSeconds);

        var timer = new System.Timers.Timer(GameConstants.TurnSeconds * 1000)
        {
            AutoReset = false
        };

        timer.Elapsed += (_, _) =>
        {
            ConsoleService.ShowTimeUp(state);
            ConsoleService.ShowResults(state);
            Environment.Exit(0);
        };
        timer.Start();
        
        var word = AskWord(state, deadline);     
        
        timer.Dispose();
        
        ConsoleService.ShowAcceptedWord(state.CurrentPlayer, word);  
        
        var newState = state with                               
        {
            UsedWords = [.. state.UsedWords, word],
            CurrentPlayerId = state.OtherPlayer.Id
        };

        PlayGame(newState);                                     
    }
    
    
}