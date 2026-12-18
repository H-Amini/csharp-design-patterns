namespace Samples.Composite;

public static class Demo
{
    public static void Main()
    {
        var invoice = new Bundle(new Fee(10), new Bundle(new Fee(5), new Fee(2)));
        Console.WriteLine($"Total: {invoice.Total}");
    }
}

public interface ILine { int Total { get; } }
public sealed record Fee(int Total) : ILine;

public sealed class Bundle(params ILine[] lines) : ILine
{
    public int Total => lines.Sum(line => line.Total);
}
