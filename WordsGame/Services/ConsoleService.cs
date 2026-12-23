using WordsGame.Constants;
using WordsGame.Models;


namespace WordsGame.Services;

public static class ConsoleService
{
    public static Language InputLanguage()
    {
        Console.Write(LocalizationService.GetString(Language.English, "ChooseLanguage"));
        var language = (Console.ReadLine() ?? string.Empty).Trim();

        switch (language)
        {
            case "1": return Language.Russian;
            case "2": return Language.English;
        }

        Console.WriteLine(LocalizationService.GetString(Language.English, "InvalidChoice"));
        Console.WriteLine();
        return InputLanguage();
    }

    public static string InputName(Language language, int id)
    {
        Console.Write(LocalizationService.GetString(language, "EnterName", id));
        var name = (Console.ReadLine() ?? string.Empty).Trim();

        if (name.Length > 0) return name;
        
        ShowError(language, "ErrorEmpty");
        return InputName(language, id); 
    }

    public static string? InputSourceWord(Player author, Language language)
    {
        Console.WriteLine();
        Console.Write(LocalizationService.GetString(
            language,
            "EnterSourceWord",
            author.Name,
            GameConstants.MinSourceWordLength,
            GameConstants.MaxSourceWordLength)
        );
        
        return Console.ReadLine()?.Trim().ToLowerInvariant();
    }

    public static string? InputWord(Language language, CancellationToken token)
    {
        Console.Write(LocalizationService.GetString(
            language,
            "EnterWord",
            GameConstants.MinWordLength)
        );
        
        var readTask = Task.Run(Console.ReadLine);

        try
        {
            readTask.Wait(token);
        }
        catch (OperationCanceledException)
        {
            return null;
        }

        return readTask.Result?.Trim().ToLowerInvariant();
    }
    
    public static void ShowTurn(GameState state, int secondsLeft)
    {
        Console.WriteLine(LocalizationService.GetString(state.Language, "TurnStatus", state.CurrentPlayer.Name, secondsLeft, state.SourceWord));
    }

    public static void ShowAcceptedWord(Player player, string word)
    {
        Console.WriteLine($"{player.Name}: {word}");
        Console.WriteLine();
    }

    public static void ShowError(Language language, string errorKey)
    {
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
        
        Console.WriteLine(LocalizationService.GetString(state.Language, "GameOver"));
        Console.WriteLine(LocalizationService.GetString(state.Language, "TimeUp", state.CurrentPlayer.Name));
        Console.WriteLine(LocalizationService.GetString(state.Language, "Winner", state.OtherPlayer.Name));
        Console.WriteLine();

        ShowPlayerWords(state, state.Player1);
        ShowPlayerWords(state, state.Player2);
    }
    
    private static void ShowPlayerWords(GameState state, Player player)
    {
        var words = state.UsedWordsByPlayer[player.Id];
        var text = words.Count == 0 ? "-" : string.Join(", ", words);
        Console.WriteLine($"{player.Name}: {text}");
    }
}