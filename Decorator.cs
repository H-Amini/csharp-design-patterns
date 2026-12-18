namespace Samples.Decorator;

public static class Demo
{
    public static void Main()
    {
        IQuote quote = new HalfPrice(new WithFee(new Quote(180), 10));
        Console.WriteLine($"Price: {quote.Price}");
    }
}

public interface IQuote { decimal Price { get; } }
public sealed record Quote(decimal Price) : IQuote;

public sealed class WithFee(IQuote inner, decimal fee) : IQuote
{
    public decimal Price => inner.Price + fee;
}

public sealed class HalfPrice(IQuote inner) : IQuote
{
    public decimal Price => inner.Price / 2m;
}
