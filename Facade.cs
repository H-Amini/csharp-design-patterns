namespace Samples.Facade;

public static class Demo
{
    public static void Main()
    {
        var crm = new CustomerSummary(new Customers(), new Orders());
        Console.WriteLine(crm.Describe(7));
    }
}

public sealed class Customers
{
    public string? Find(int id) => id == 7 ? "Mina" : null;
}

public sealed class Orders
{
    private readonly int[] _owners = [7, 8, 7];
    public int CountFor(int id) => _owners.Count(owner => owner == id);
}

public sealed class CustomerSummary(Customers customers, Orders orders)
{
    public string Describe(int id) => customers.Find(id) is string name
        ? $"{name} / {orders.CountFor(id)} orders"
        : "Unknown customer";
}
