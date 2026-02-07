using System.Collections.Immutable;
using YahtzeeGame.Models;

// VG tillägg
namespace YahtzeeGame.GameLogic;

public static class TurnEngine
{
    // G Nivå
    // public static DiceRoll PlayTurn()
    // {
    //     var first = DiceRoller.Roll(5);
    //
    //     var second = Reroll(first);
    //
    //     var third = Reroll(second);
    //
    //     return third;
    // }
    
    // VG nivå
    public static DiceRoll PlayTurn()
    {
        var first = DiceRoller.Roll(5);
        Console.WriteLine($"Roll 1: {string.Join(", ", first.Dice)}");

        var second = Reroll(first);
        Console.WriteLine($"Roll 2: {string.Join(", ", second.Dice)}");

        var third = Reroll(second);
        Console.WriteLine($"Roll 3: {string.Join(", ", third.Dice)}");

        return third;
    }
    
    private static DiceRoll Reroll(DiceRoll roll)
    {
        var keep = DecideKeep(roll);
    
        var rerollCount = 5 - keep.Count;
    
        if (rerollCount <= 0)
            return roll;
    
        var newDice = DiceRoller.Roll(rerollCount);
    
        return new DiceRoll(
            keep.AddRange(newDice.Dice)
        );
    }

    private static ImmutableList<Die> DecideKeep(DiceRoll roll)
    {
        // Enkel strategi:
        // Behåll tärningar >= 4

        return roll.Dice
            .Where(d => (int)d.Pip >= 4)
            .ToImmutableList();
    }
}