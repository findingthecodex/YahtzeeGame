using System.Collections.Immutable;
using YahtzeeGame.DataStructures;
using YahtzeeGame.GameLogic;
using YahtzeeGame.Models;
using YahtzeeGame.State;

namespace YahtzeeGame;

class Program
{
    static void Main(string[] args)
    {
        // Mål 3: Action<> – injicera I/O-beteende utifrån (Dependency Injection via delegat)
        // Byt ut mot t.ex. (msg => File.AppendAllText("log.txt", msg)) för filloggning
        GameEngine.Logger = Console.WriteLine;

        var players = ImmutableList.Create(
            new Player("Alice", ScoreCard.Empty),
            new Player("Bob", ScoreCard.Empty),
            new Player("Charlie", ScoreCard.Empty)
        );

        var initial = new GameState(players, 1);

        // Mål 2 + 10: Rekursiv spelloop i GameEngine.Run()
        var result = GameEngine.Run(initial);

        Console.WriteLine("\n=== FINAL SCORES ===");

        foreach (var p in result.Players)
        {
            Console.WriteLine($"{p.Name}: {p.ScoreCard.TotalScore}");
        }

        // Mål 5: Träd-datastruktur – bygg ett beslutsträd från slutpoängen
        Console.WriteLine("\n=== SCORE TREE (Alice) ===");
        var alice = result.Players[0];
        var scoreData = alice.ScoreCard.Boxes
            .Where(b => b.Value.HasValue)
            .Select(b => (b.Key.ToString(), b.Value!.Value));

        var tree = ScoreTree.BuildExampleTree(scoreData);

        // Mål 10 + 2: Rekursiv summering via trädet
        var treeTotal = ScoreTree.SumScores(tree);
        Console.WriteLine($"Tree total (recursive): {treeTotal}");

        // Mål 12: Högre ordningens funktion MapLeaves
        var categories = ScoreTree.GetAllCategories(tree);
        Console.WriteLine($"Categories: {string.Join(", ", categories)}");

        // Mål 9: Imperativ vs Deklarativ – samma resultat, olika stil
        // Imperativt (explicit loop):
        var imperativeTotal = 0;
        foreach (var b in alice.ScoreCard.Boxes.Values)
            if (b.HasValue) imperativeTotal += b.Value;

        // Deklarativt (LINQ):
        var declarativeTotal = alice.ScoreCard.Boxes.Values
            .Where(v => v.HasValue)
            .Sum(v => v!.Value);

        Console.WriteLine($"\nImperativ total:   {imperativeTotal}");
        Console.WriteLine($"Deklarativ total:  {declarativeTotal}");
    }
}

