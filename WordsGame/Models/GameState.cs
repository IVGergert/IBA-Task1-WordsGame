namespace WordsGame.Models;

public record GameState(
    string SourceWord,
    List<string> UsedWords,
    User Player1,
    User Player2,
    int CurrentPlayerId,
    Language Language)
{
    public User CurrentPlayer => CurrentPlayerId == Player1.Id ? Player1 : Player2;
    public User OtherPlayer => CurrentPlayerId == Player1.Id ? Player2 : Player1;
} 