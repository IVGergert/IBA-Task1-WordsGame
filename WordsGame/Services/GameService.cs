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
        
        RunGameLoop(gameState);
    }
    
    private static Player CreatePlayer(Language language, int id)
    {
        var name = ConsoleService.InputName(language, id);
        return new Player(id, name);
    }
    
    private static GameState CreateInitialGameState(Player player1, Player player2, Language language)
    {
        var sourceWordAuthor = Random.Shared.Next(2) == 0 
            ? player1 
            : player2; 
        
        var startingPlayer = sourceWordAuthor.Id == player1.Id 
            ? player2 
            : player1;
        
        var sourceWord = ReadSourceWord(language, sourceWordAuthor); 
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
    
    private static string ReadSourceWord(Language language, Player author)
    {
        while (true)
        {
            var sourceWord = ConsoleService.InputSourceWord(author, language);
            var validationError  = ValidationService.ValidateSourceWord(sourceWord);

            if (validationError is null) return sourceWord;
            ConsoleService.ShowError(language, validationError);
        }
    }
    
    private static string ReadWord(GameState state)
    {
        while (true)
        {
            var word = ConsoleService.InputWord(state.Language);
            var errorValidateWord = ValidationService.ValidateWord(word, state);
        
            if (errorValidateWord is null) return word;
        
            ConsoleService.ShowError(state.Language, errorValidateWord);
        }
    }

    private static void RunGameLoop(GameState state)
    {
        while (true)
        {
            ConsoleService.ShowTurn(state);
            ConsoleService.ShowSourceWord(state);
            
            var word = ReadWord(state);     
        
            ConsoleService.ShowAcceptedWord(state.CurrentPlayer, word);  
        
            state = state with                               
            {
                UsedWordsByPlayer = AddWordToPlayerHistory(
                    state.UsedWordsByPlayer,
                    state.CurrentPlayer.Id, 
                    word), 
                
                CurrentPlayerId = state.OtherPlayer.Id
            };
        }
    }
    
    private static IReadOnlyDictionary<int, IReadOnlyList<string>> AddWordToPlayerHistory( 
        IReadOnlyDictionary<int, IReadOnlyList<string>> usedWordsByPlayer, 
        int playerId, 
        string word)
    {
   
        var updatedHistory = usedWordsByPlayer.ToDictionary(
            entry => entry.Key,
            entry => entry.Value);

        updatedHistory[playerId] = [.. updatedHistory[playerId], word];

        return updatedHistory;
    }
    
    
}