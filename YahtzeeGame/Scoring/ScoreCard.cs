using System.Collections.Immutable;
using YahtzeeGame.Scoring;

namespace YahtzeeGame.Models;

public record ScoreCard(
    ImmutableDictionary<YahtzeeCategory, int?> Boxes
)
{
    public static ScoreCard Empty =>
        new ScoreCard(
            Enum.GetValues<YahtzeeCategory>()
                .ToImmutableDictionary(
                    c => c,
                    _ => (int?)null
                )
        );

    public bool IsFree(YahtzeeCategory cat)
        => Boxes[cat] is null;

    public ScoreCard Fill(ScoreResult result)
        => this with
        {
            Boxes = Boxes.SetItem(
                result.Category,
                result.Score
            )
        };

    public int TotalScore =>
        Boxes.Values
            .Where(v => v.HasValue)
            .Sum(v => v!.Value);
}