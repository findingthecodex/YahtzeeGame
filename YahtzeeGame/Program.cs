using System.Collections.Immutable;
using YahtzeeGame.GameLogic;
using YahtzeeGame.Models;
using YahtzeeGame.State;

namespace YahtzeeGame;

class Program
{
    static void Main(string[] args)
    {
        var players = ImmutableList.Create(
            new Player("Alice", ScoreCard.Empty),
            new Player("Bob", ScoreCard.Empty),
            new Player("Charlie", ScoreCard.Empty)
        );

        var initial = new GameState(players, 1);

        var result = GameEngine.Run(initial);

        Console.WriteLine("\n=== FINAL SCORES ===");

        foreach (var p in result.Players)
        {
            Console.WriteLine(
                $"{p.Name}: {p.ScoreCard.TotalScore}");
        }
    }
}