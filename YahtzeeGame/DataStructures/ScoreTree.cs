namespace YahtzeeGame.DataStructures;

// Mål 4 + 5: Algebraisk datatyp som ett rekursivt träd med record
// Representerar ett beslutsträd för Yahtzee-strategi
// Varje nod innehåller ett poängvärde och grenar ut till barn

public abstract record ScoreNode;

// Löv – inga barn, representerar ett slutgiltigt poängval
public record Leaf(string Category, int Score) : ScoreNode;

// Förgreningsnod – innehåller ett beskrivande namn och en lista av barn
public record Branch(string Label, IReadOnlyList<ScoreNode> Children) : ScoreNode;

public static class ScoreTree
{
    // Mål 10 + 2: Rekursiv traversering av trädet
    public static int SumScores(ScoreNode node) =>
        node switch
        {
            Leaf leaf         => leaf.Score,
            Branch branch     => branch.Children.Sum(SumScores), // rekursion
            _                 => 0
        };

    // Mål 12: Högre ordningens funktion – applicera en funktion på varje löv
    public static IEnumerable<T> MapLeaves<T>(ScoreNode node, Func<Leaf, T> selector) =>
        node switch
        {
            Leaf leaf     => new[] { selector(leaf) },
            Branch branch => branch.Children.SelectMany(c => MapLeaves(c, selector)), // rekursiv
            _             => Enumerable.Empty<T>()
        };

    // Mål 9: Deklarativ traversering med LINQ jämfört med imperativ while-loop
    public static IEnumerable<string> GetAllCategories(ScoreNode root) =>
        MapLeaves(root, leaf => leaf.Category); // deklarativt

    // Exempel: Bygg ett litet beslutsträd från slutliga poäng
    public static ScoreNode BuildExampleTree(
        IEnumerable<(string category, int score)> scores)
    {
        // Mål 9: Deklarativ LINQ – gruppera poäng i övre/nedre sektion
        var upper = scores
            .Where(s => IsUpperSection(s.category))
            .Select(s => (ScoreNode)new Leaf(s.category, s.score))
            .ToList();

        var lower = scores
            .Where(s => !IsUpperSection(s.category))
            .Select(s => (ScoreNode)new Leaf(s.category, s.score))
            .ToList();

        return new Branch("Total", new[]
        {
            (ScoreNode)new Branch("Upper Section", upper),
            (ScoreNode)new Branch("Lower Section", lower)
        });
    }

    private static bool IsUpperSection(string category) =>
        category is "Ones" or "Twos" or "Threes"
                 or "Fours" or "Fives" or "Sixes";
}

