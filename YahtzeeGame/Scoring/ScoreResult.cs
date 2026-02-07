namespace YahtzeeGame.Scoring;
using YahtzeeGame.Models;

public record ScoreResult(
    YahtzeeCategory Category,
    int Score
);