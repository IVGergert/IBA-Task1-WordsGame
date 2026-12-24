using System.Globalization;
using System.Resources;
using WordsGame.Models;

namespace WordsGame.Services;

/// <summary>
/// Достаёт строки интерфейса из Messages.resx / Messages.ru.resx
/// и подставляет аргументы через string.Format.
/// </summary>
public static class LocalizationService
{
    /// <summary>Возвращает строку по ключу на нужном языке; если ключа нет — "[ключ]".</summary>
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

    // ResourceManager ищет строки во встроенных ресурсах сборки.
    private static readonly ResourceManager Resources = new(
        "WordsGame.Resources.Messages",
        typeof(LocalizationService).Assembly);
}