using System.Collections.Immutable;
using YahtzeeGame.Models;
using YahtzeeGame.Scoring;
using YahtzeeGame.State;

namespace YahtzeeGame.GameLogic;

public static class GameEngine
{
    public static GameState Run(GameState state)
    {
        if (state.CurrentRound > 13)
            return state;

        var updatedPlayers =
            state.Players
                .Select(PlayTurn)
                .ToImmutableList();

        var next = state with
        {
            Players = updatedPlayers,
            CurrentRound = state.CurrentRound + 1
        };

        return Run(next);
    }

    private static Player PlayTurn(Player player)
    {
        // var roll = DiceRoller.Roll(5); (G nivå)
        var roll = TurnEngine.PlayTurn(); // VG nivå

        var scores = ScoringEngine
            .GetAllScores(roll)
            .OrderByDescending(s => s.Score);

        var best =
            ScoreSelector.SelectBest(
                scores,
                player.ScoreCard);

        var newCard =
            player.ScoreCard.Fill(best);

        Console.WriteLine(
            $"{player.Name} rolled: " +
            $"{string.Join(", ", roll.Dice)}");

        Console.WriteLine(
            $"→ {best.Category} = {best.Score}\n");

        return player with
        {
            ScoreCard = newCard
        };
    }
}