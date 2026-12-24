using WordsGame.Models;

namespace WordsGame.Services;

public static class GameRules
{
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
