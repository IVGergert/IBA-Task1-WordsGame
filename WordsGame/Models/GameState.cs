namespace WordsGame.Models;

/// <summary>
/// Неизменяемое состояние партии: исходное слово, количество его букв,
/// слова игроков и текущий игрок.
/// </summary>
public record GameState(
    string SourceWord,
    IReadOnlyDictionary<char, int> SourceCountLetters,
    IReadOnlyDictionary<int, IReadOnlyList<string>> UsedWordsByPlayer,
    Player Player1,
    Player Player2,
    int CurrentPlayerId,
    Language Language)
{
    /// <summary>Игрок, который ходит сейчас.</summary>
    public Player CurrentPlayer => CurrentPlayerId == Player1.Id ? Player1 : Player2;

    /// <summary>Соперник текущего игрока.</summary>
    public Player OtherPlayer => CurrentPlayerId == Player1.Id ? Player2 : Player1;
}