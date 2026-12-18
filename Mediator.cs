namespace Samples.Mediator;

public static class Demo
{
    public static void Main()
    {
        var receipts = new Receipts();
        var checkout = new Checkout(new Stock(1), receipts);
        checkout.Place();
        checkout.Place();
        Console.WriteLine($"Receipts: {receipts.Count}");
    }
}

public sealed class Stock(int units)
{
    public bool Reserve()
    {
        if (units <= 0)
            return false;

        units--;
        return true;
    }
}

public sealed class Receipts
{
    public int Count { get; private set; }
    public void Issue() => Count++;
}

public sealed class Checkout(Stock stock, Receipts receipts)
{
    public bool Place()
    {
        if (!stock.Reserve())
            return false;

        receipts.Issue();
        return true;
    }
}
