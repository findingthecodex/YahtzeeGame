using YahtzeeGame.Models;
using YahtzeeGame.Scoring;

namespace YahtzeeGame.GameLogic;

public static class ScoreSelector
{
    public static ScoreResult SelectBest(
        IEnumerable<ScoreResult> scores,
        ScoreCard card)
    {
        // Försök välja bästa lediga score
        var best = scores
            .Where(s => card.IsFree(s.Category))
            .OrderByDescending(s => s.Score)
            .FirstOrDefault();

        // Om ingen finns -> stryk sämsta lediga ruta
        if (best is not null)
            return best;

        var fallback = card.Boxes
            .Where(b => b.Value is null)
            .Select(b => new ScoreResult(b.Key, 0))
            .First();

        return fallback;
    }
}