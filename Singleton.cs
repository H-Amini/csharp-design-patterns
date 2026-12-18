namespace Samples.Singleton;

public static class Demo
{
    public static void Main()
    {
        Console.WriteLine(StatusCatalog.Instance.Label(2));
    }
}

public sealed class StatusCatalog
{
    public static StatusCatalog Instance { get; } = new();
    private StatusCatalog() { }

    public string Label(int code) => code switch
    {
        1 => "Pending",
        2 => "Settled",
        _ => "Unknown"
    };
}
