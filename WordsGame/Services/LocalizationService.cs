using System.Globalization;
using System.Resources;
using WordsGame.Models;

namespace WordsGame.Services;

public class LocalizationService
{ 
    public static string GetString(Language language, string key, params object[] args)
    {
        var cultureInfo = language switch
        {
            Language.English => CultureInfo.GetCultureInfo("en"),
            Language.Russian => CultureInfo.GetCultureInfo("ru"),
            _ => CultureInfo.GetCultureInfo("en"),
        };
        
        var message = Resources.GetString(key, cultureInfo) ?? $"[{key}]";
        return string.Format(cultureInfo, message, args);
    }
    
    private static readonly ResourceManager Resources = new(
        "WordsGame.Resources.Messages", 
        typeof(LocalizationService).Assembly);
}