using System.Text;
using WordsGame.Services;

try
{
    Console.OutputEncoding = Encoding.UTF8;
    Console.InputEncoding = Encoding.UTF8;

    GameService.StartGame();
    return 0;
}
catch (IOException e)
{
    Console.Error.WriteLine(LocalizationService.GetString(GameService.CurrentLanguage, "IoError", e.Message));
    return 1;
}
catch (Exception e)
{
    Console.Error.WriteLine(LocalizationService.GetString(GameService.CurrentLanguage, "UnexpectedError", e.Message));
    return 1;
}
