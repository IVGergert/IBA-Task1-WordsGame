using System.Text;
using WordsGame.Services;

// Точка входа: запускаем игру, а необработанные ошибки выводим в stderr на языке игры.
try
{
    Console.OutputEncoding = Encoding.UTF8;
    Console.InputEncoding = Encoding.UTF8;

    GameService.StartGame();
    return 0;
}
catch (IOException e)
{
    // Например, обрыв ввода: сообщение уже локализовано в ConsoleService.ReadLineOrThrow.
    Console.Error.WriteLine(LocalizationService.GetString(GameService.CurrentLanguage, "IoError", e.Message));
    return 1;
}
catch (Exception e)
{
    // Любая другая непредвиденная ошибка.
    Console.Error.WriteLine(LocalizationService.GetString(GameService.CurrentLanguage, "UnexpectedError", e.Message));
    return 1;
}
