using System.Collections.Immutable;
using YahtzeeGame.Models;
using YahtzeeGame.Scoring;
using YahtzeeGame.State;

namespace YahtzeeGame.GameLogic;

public static class GameEngine
{
    // Mål 3: Action<> delegat – I/O-beteende injiceras som parameter (dependency injection via HOF)
    // Standardvärde: Console.WriteLine (ivrig evaluering)
    // Kan ersättas med t.ex. en logger eller testdummy
    public static Action<string> Logger { get; set; } = Console.WriteLine;

    // Mål 7: Lazy<T> – spelresultatet beräknas inte förrän det faktiskt behövs
    private static readonly Lazy<string> _header =
        new(() => "=== Yahtzee Game Started ===");

    public static GameState Run(GameState state)
    {
        if (state.CurrentRound == 1)
            Logger(_header.Value); // Lazy<T> evalueras här, första gången

        if (state.CurrentRound > 13)
            return state;

        Logger($"\n=== Round {state.CurrentRound} ===");

        var updatedPlayers =
            state.Players
                .Select(p => PlayTurn(p))
                .ToImmutableList();

        var next = state with
        {
            Players = updatedPlayers,
            CurrentRound = state.CurrentRound + 1
        };

        return Run(next);
    }

    // Ren logikfunktion – returnerar (Player, DiceRoll, ScoreResult) utan sidoeffekter
    private static (Player player, DiceRoll roll, ScoreResult best) ResolveTurn(Player player)
    {
        var roll = TurnEngine.PlayTurn();

        var scores = ScoringEngine
            .GetAllScores(roll)
            .OrderByDescending(s => s.Score);

        var best =
            ScoreSelector.SelectBest(
                scores,
                player.ScoreCard);

        var newCard = player.ScoreCard.Fill(best);

        return (player with { ScoreCard = newCard }, roll, best);
    }

    // I/O-lager – hanterar utskrift separat från logiken
    private static Player PlayTurn(Player player)
    {
        var (updated, roll, best) = ResolveTurn(player);

        Logger(
            $"{player.Name} rolled: " +
            $"{string.Join(", ", roll.Dice.Select(d => (int)d.Pip))}");

        Logger(
            $"→ {best.Category} = {best.Score}\n");

        return updated;
    }
}