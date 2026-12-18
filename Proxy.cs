namespace Samples.Proxy;

public static class Demo
{
    public static void Main()
    {
        var reports = new Reports();
        var proxy = new GuardedReports(reports, canRead: false);
        Console.WriteLine($"{proxy.Read()} / reads: {reports.Reads}");
    }
}

public interface IReports { string Read(); }

public sealed class Reports : IReports
{
    public int Reads { get; private set; }

    public string Read()
    {
        Reads++;
        return "Sales";
    }
}

public sealed class GuardedReports(IReports inner, bool canRead) : IReports
{
    public string Read() => canRead ? inner.Read() : "Denied";
}
