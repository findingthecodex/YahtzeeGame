namespace YahtzeeGame.Models;

public enum DiePip
{
    One = 1, Two, Three, Four, Five, Six
}

public record Die(DiePip Pip);