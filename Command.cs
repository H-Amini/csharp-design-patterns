namespace Samples.Command;

public static class Demo
{
    public static void Main()
    {
        var ticket = new Ticket();
        var queue = new Queue<ICommand>();
        queue.Enqueue(new Assign(ticket, "Sara"));
        queue.Dequeue().Execute();
        Console.WriteLine($"Owner: {ticket.Owner}");
    }
}

public sealed class Ticket
{
    public string? Owner { get; private set; }
    public void AssignTo(string name) => Owner = name;
}

public interface ICommand { void Execute(); }

public sealed record Assign(Ticket Ticket, string Owner) : ICommand
{
    public void Execute() => Ticket.AssignTo(Owner);
}
