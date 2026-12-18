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
        return InputLanguage();
    }

    public static string InputName(Language language, int number)
    {
        Console.Write(LocalizationService.GetString(language, "EnterName", number));
        var name = (Console.ReadLine() ?? string.Empty).Trim();

        if (name.Length > 0) return name;
        
        ShowError(language, "ErrorEmpty");
        return InputName(language, number);
    }

    public static string InputSourceWord(User author, Language language)
    {
        Console.Write(LocalizationService.GetString(
            language,
            "EnterSourceWord",
            author.Name,
            GameConstants.MinSourceWordLength,
            GameConstants.MaxSourceWordLength)
        );
        
        return CleanWord(Console.ReadLine());
    }

    public static string InputWord(Language language)
    {
        Console.Write(LocalizationService.GetString(
            language,
            "EnterWord",
            GameConstants.MinWordLength)
        );

        return CleanWord(Console.ReadLine());
    }
    
    public static void ShowError(Language language, string errorKey)
    {
        Console.WriteLine(LocalizationService.GetString(
            language,
            errorKey,
            GameConstants.MinSourceWordLength,
            GameConstants.MaxSourceWordLength,
            GameConstants.MinWordLength));
    }
    
    public static void ShowSourceWord(GameState state)
    {
        Console.WriteLine(LocalizationService.GetString(state.Language, "SourceWordInfo", state.SourceWord));
    }

    public static void ShowTurn(GameState state)
    {
        Console.WriteLine();
        Console.WriteLine(LocalizationService.GetString(state.Language, "TurnInfo", state.CurrentPlayer.Name));
    }

    public static void ShowAcceptedWord(User player, string word)
    {
        Console.WriteLine($"{player.Name}: {word}");
    }
    
    public static void ShowTimeLeft(Language language, int seconds)
    {
        Console.WriteLine(LocalizationService.GetString(language, "TimeLeft", seconds));
    }

    public static void ShowTimeUp(GameState state)
    {
        Console.WriteLine();
        Console.WriteLine(LocalizationService.GetString(state.Language, "TimeUp", state.CurrentPlayer.Name));
    }

    public static void ShowResults(GameState state)
    {
        Console.WriteLine();
        Console.WriteLine(LocalizationService.GetString(state.Language, "Winner", state.OtherPlayer.Name));

        var words = state.UsedWords.Count == 0 ? "-" : string.Join(", ", state.UsedWords);
        Console.WriteLine(LocalizationService.GetString(state.Language, "WordsList", words));
    }
    
    private static string CleanWord(string? input) => (input ?? string.Empty).Trim().ToLowerInvariant();
    
}