using System.Collections.Immutable;
using YahtzeeGame.Models;

namespace YahtzeeGame.State;

public record GameState(
    ImmutableList<Player> Players,
    int CurrentRound
);