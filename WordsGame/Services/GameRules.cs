using WordsGame.Models;

namespace WordsGame.Services;

/// <summary>Чистые функции правил: создание начального состояния и переход к следующему ходу.</summary>
public static class GameRules
{
    /// <summary>
    /// Создаёт начальное состояние партии.
    /// Первым ходит игрок, который не вводил исходное слово.
    /// </summary>
    public static GameState CreateInitialState(
        Player player1,
        Player player2, 
        Player sourceWordAuthor,
        string sourceWord, 
        Language language)
    {
        var startingPlayer = sourceWordAuthor.Id == player1.Id
            ? player2
            : player1;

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

    /// <summary>
    /// Возвращает новое состояние после принятого слова: добавляет слово текущему игроку
    /// и передаёт ход сопернику. Исходный state не изменяется.
    /// </summary>
    public static GameState MoveToNextTurn(GameState state, string word) =>
        state with
        {
            UsedWordsByPlayer = state.UsedWordsByPlayer.ToDictionary(
                e => e.Key,
                e => e.Key == state.CurrentPlayerId
                    ? (IReadOnlyList<string>)[.. e.Value, word]
                    : e.Value),

            CurrentPlayerId = state.OtherPlayer.Id
        };
}
