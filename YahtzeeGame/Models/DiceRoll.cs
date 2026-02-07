using System.Collections.Immutable;

namespace YahtzeeGame.Models;

public record DiceRoll(ImmutableList<Die> Dice);