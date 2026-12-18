namespace Samples.Visitor;

public static class Demo
{
    public static void Main()
    {
        IEntry[] entries = [new Charge(100), new Refund(25)];
        var report = new NetRevenue();
        Console.WriteLine($"Net: {entries.Sum(entry => entry.Accept(report))}");
    }
}

public interface IReport
{
    int Visit(Charge charge);
    int Visit(Refund refund);
}

public interface IEntry { int Accept(IReport report); }

public sealed record Charge(int Amount) : IEntry
{
    public int Accept(IReport report) => report.Visit(this);
}

public sealed record Refund(int Amount) : IEntry
{
    public int Accept(IReport report) => report.Visit(this);
}

public sealed class NetRevenue : IReport
{
    public int Visit(Charge charge) => charge.Amount;
    public int Visit(Refund refund) => -refund.Amount;
}
