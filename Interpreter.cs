namespace Samples.Interpreter;

public static class Demo
{
    public static void Main()
    {
        var rule = new And(new Region("East"), new OrdersAtLeast(3));
        Console.WriteLine($"Matches: {rule.Match(new Customer("East", 4))}");
    }
}

public sealed record Customer(string Region, int Orders);
public interface IExpression { bool Match(Customer customer); }

public sealed record Region(string Name) : IExpression
{
    public bool Match(Customer customer) => customer.Region == Name;
}

public sealed record OrdersAtLeast(int Minimum) : IExpression
{
    public bool Match(Customer customer) => customer.Orders >= Minimum;
}

public sealed record And(IExpression Left, IExpression Right) : IExpression
{
    public bool Match(Customer customer) => Left.Match(customer) && Right.Match(customer);
}
