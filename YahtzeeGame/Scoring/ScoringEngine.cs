using YahtzeeGame.Models;

namespace YahtzeeGame.Scoring;

public static class ScoringEngine
{
    public static IEnumerable<ScoreResult> GetAllScores(DiceRoll roll)
    {
        var dice = roll.Dice
            .Select(d => (int)d.Pip)
            .ToList();

        var groups = dice
            .GroupBy(x => x)
            .ToDictionary(g => g.Key, g => g.Count());

        return new[]
        {
            Upper(dice, 1, YahtzeeCategory.Ones),
            Upper(dice, 2, YahtzeeCategory.Twos),
            Upper(dice, 3, YahtzeeCategory.Threes),
            Upper(dice, 4, YahtzeeCategory.Fours),
            Upper(dice, 5, YahtzeeCategory.Fives),
            Upper(dice, 6, YahtzeeCategory.Sixes),

            ThreeOfKind(dice, groups),
            FourOfKind(dice, groups),
            FullHouse(groups),
            SmallStraight(dice),
            LargeStraight(dice),
            Yahtzee(groups),
            Chance(dice)
        }
        .Where(x => x.Score > 0);
    }

    private static ScoreResult Upper(
        IEnumerable<int> dice,
        int value,
        YahtzeeCategory cat)
        => new(
            cat,
            dice.Where(x => x == value).Sum()
        );

    private static ScoreResult ThreeOfKind(
        IEnumerable<int> dice,
        Dictionary<int, int> g)
        => new(
            YahtzeeCategory.ThreeOfAKind,
            g.Any(x => x.Value >= 3) ? dice.Sum() : 0
        );

    private static ScoreResult FourOfKind(
        IEnumerable<int> dice,
        Dictionary<int, int> g)
        => new(
            YahtzeeCategory.FourOfAKind,
            g.Any(x => x.Value >= 4) ? dice.Sum() : 0
        );

    private static ScoreResult FullHouse(
        Dictionary<int, int> g)
        => new(
            YahtzeeCategory.FullHouse,
            g.Count == 2 && g.Any(x => x.Value == 3)
                ? 25
                : 0
        );

    private static ScoreResult SmallStraight(IEnumerable<int> dice)
    {
        var set = dice
            .Distinct()
            .Order()
            .ToList();

        var straights = new[]
        {
            new[]{1,2,3,4},
            new[]{2,3,4,5},
            new[]{3,4,5,6}
        };

        return new(
            YahtzeeCategory.SmallStraight,
            straights.Any(s => s.All(set.Contains))
                ? 30
                : 0
        );
    }

    private static ScoreResult LargeStraight(IEnumerable<int> dice)
    {
        var set = dice
            .Distinct()
            .Order()
            .ToList();

        return new(
            YahtzeeCategory.LargeStraight,
            set.SequenceEqual(new[] {1,2,3,4,5}) ||
            set.SequenceEqual(new[] {2,3,4,5,6})
                ? 40
                : 0
        );
    }

    private static ScoreResult Yahtzee(
        Dictionary<int, int> g)
        => new(
            YahtzeeCategory.Yahtzee,
            g.Any(x => x.Value == 5)
                ? 50
                : 0
        );

    private static ScoreResult Chance(IEnumerable<int> dice)
        => new(
            YahtzeeCategory.Chance,
            dice.Sum()
        );
}