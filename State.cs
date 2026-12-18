namespace Samples.State;

public static class Demo
{
    public static void Main()
    {
        var payment = new Payment();
        payment.Capture();
        payment.Refund();
        Console.WriteLine(payment.Status);
    }
}

public abstract class Phase
{
    public virtual Phase Capture() => throw new InvalidOperationException("Cannot capture.");
    public virtual Phase Refund() => throw new InvalidOperationException("Cannot refund.");
}

public sealed class Pending : Phase
{
    public override Phase Capture() => new Captured();
}

public sealed class Captured : Phase
{
    public override Phase Refund() => new Refunded();
}

public sealed class Refunded : Phase { }

public sealed class Payment
{
    private Phase _phase = new Pending();
    public string Status => _phase.GetType().Name;
    public void Capture() => _phase = _phase.Capture();
    public void Refund() => _phase = _phase.Refund();
}
