namespace WordsGame.Models;

public record GameState(
    string SourceWord,
    List<string> UsedWords,
    User Player1, 
    User Player2,
    int CurrentPlayerId
    );