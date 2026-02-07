namespace YahtzeeGame.Extensions;

public static class PipeExtension
{
    public static TResult Pipe<T, TResult>(
        this T input,
        Func<T, TResult> func)
        => func(input);
}