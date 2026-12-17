using WordsGame.Models;

namespace WordsGame.Services;

public static class GameService
{
    public static void StartGame()
    {
        var language = ConsoleService.InputLanguage();
        var player1 = CreateUser(language, 1);
        var player2 = CreateUser(language, 2);
        var state = CreateInitialState(player1, player2, language);
        
        ConsoleService.ShowGameStart(state);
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
        
        //TODO: реализовать добавление слов в List
        
        return new GameState(sourceWord, new List<string>(), player1, player2, firstPlayer.Id, language);
    }
    
    private static string AskSourceWord(Language language, User author)
    {
        var inputSourceWord = ConsoleService.InputSourceWord(author, language);
        var error = ValidationService.ValidateSourceWord(inputSourceWord);

        if (error is null) return inputSourceWord;
        
        ConsoleService.ShowError(language, error);
        return AskSourceWord(language, author);
    }
    
    private static string AskWord(Language language)
    {
        var inputWord = ConsoleService.InputWord(language);
        var error = ValidationService.ValidateWord(inputWord);

        if (error is null) return inputWord;
        
        ConsoleService.ShowError(language, error);
        return AskWord(language);
    }
}