namespace WordsGame.Models;

public record GameState(
    string SourceWord,
    IReadOnlyDictionary<char, int> SourceCountLetters,
    IReadOnlyDictionary<int, IReadOnlyList<string>> UsedWordsByPlayer,
    Player Player1,
    Player Player2,
    int CurrentPlayerId,
    Language Language)
{
    public Player CurrentPlayer => CurrentPlayerId == Player1.Id ? Player1 : Player2;
    public Player OtherPlayer => CurrentPlayerId == Player1.Id ? Player2 : Player1;
} 