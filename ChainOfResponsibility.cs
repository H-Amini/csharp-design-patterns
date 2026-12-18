namespace Samples.ChainOfResponsibility;

public static class Demo
{
    public static void Main()
    {
        var support = new Handler("Billing", t => t == "refund", new Handler("General", _ => true));
        Console.WriteLine(support.Route("refund"));
    }
}

public sealed class Handler(string team, Predicate<string> accepts, Handler? next = null)
{
    public string Route(string topic) =>
        accepts(topic) ? team : next?.Route(topic) ?? "Unassigned";
}
