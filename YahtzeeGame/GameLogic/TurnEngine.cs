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
    
    // VG nivå – ren logik utan sidoeffekter
    public static DiceRoll PlayTurn()
    {
        var first  = DiceRoller.Roll(5);
        var second = Reroll(first);
        var third  = Reroll(second);
        return third;
    }

    // Returnerar alla rullar som en lazy sekvens (yield return / lat evaluering)
    public static IEnumerable<DiceRoll> PlayTurnSteps()
    {
        var roll = DiceRoller.Roll(5);
        yield return roll;

        roll = Reroll(roll);
        yield return roll;

        roll = Reroll(roll);
        yield return roll;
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
        // Strategi: prioritera grupper (Yahtzee > 4-lika > fullhus > 3-lika > par > höga)
        var groups = roll.Dice
            .GroupBy(d => d.Pip)
            .OrderByDescending(g => g.Count())
            .ThenByDescending(g => (int)g.Key)
            .ToList();

        var best = groups.First();

        // Om vi har 3-lika eller mer – behåll hela gruppen + eventuellt par (fullhus)
        if (best.Count() >= 3)
        {
            var kept = best.ToImmutableList();
            var second = groups.Skip(1).FirstOrDefault();
            if (second?.Count() >= 2)
                kept = kept.AddRange(second);
            return kept;
        }

        // Par: behåll paret
        if (best.Count() == 2)
            return best.ToImmutableList();

        // Ingen grupp – behåll tärningar >= 4
        return roll.Dice
            .Where(d => (int)d.Pip >= 4)
            .ToImmutableList();
    }
}