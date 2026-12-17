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
        
        Console.Write(LocalizationService.GetString(Language.English, "InvalidChoice"));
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
        Console.WriteLine(LocalizationService.GetString(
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
    
    public static void ShowGameStart(GameState state)
    {
        Console.WriteLine(LocalizationService.GetString(state.Language, "SourceWordInfo", state.SourceWord));
        Console.WriteLine(LocalizationService.GetString(state.Language, "FirstTurnInfo", state.CurrentPlayer.Name));
    }
    
    private static string CleanWord(string? input) => (input ?? string.Empty).Trim().ToLowerInvariant();
    
}