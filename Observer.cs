namespace Samples.Observer;

public static class Demo
{
    public static void Main()
    {
        var payment = new Payment();
        var count = 0;
        payment.Settled += () => count++;
        payment.Settle();
        payment.Settle();
        Console.WriteLine($"Notifications: {count}");
    }
}

public sealed class Payment
{
    private bool _settled;
    public event Action? Settled;

    public void Settle()
    {
        if (_settled)
            return;

        _settled = true;
        Settled?.Invoke();
    }
}
