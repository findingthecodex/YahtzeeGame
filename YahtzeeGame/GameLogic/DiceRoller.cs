using System.Collections.Immutable;
using YahtzeeGame.Models;
using YahtzeeGame.Extensions;

namespace YahtzeeGame.GameLogic;

public static class DiceRoller
{
    private static readonly Random _random = new();

    public static DiceRoll Roll(int amount) =>
        Enumerable.Range(0, amount)
            .Select(_ => new Die((DiePip)_random.Next(1, 7)))
            .ToImmutableList()
            .Pipe(dice => new DiceRoll(dice));
}