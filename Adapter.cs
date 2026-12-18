namespace Samples.Adapter;

public static class Demo
{
    public static void Main()
    {
        var gateway = new LegacyGateway();
        new PaymentAdapter(gateway).Pay(12.34m);
        Console.WriteLine($"Sent: {gateway.LastAmount} cents");
    }
}

public sealed class LegacyGateway
{
    public int LastAmount { get; private set; }
    public void Charge(int cents) => LastAmount = cents;
}

public interface IPayment { void Pay(decimal dollars); }

public sealed class PaymentAdapter(LegacyGateway gateway) : IPayment
{
    public void Pay(decimal dollars)
    {
        var cents = dollars * 100;
        if (cents <= 0 || cents != decimal.Truncate(cents))
            throw new ArgumentOutOfRangeException(nameof(dollars));

        gateway.Charge(checked((int)cents));
    }
}
