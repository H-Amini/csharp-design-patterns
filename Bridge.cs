namespace Samples.Bridge;

public static class Demo
{
    public static void Main()
    {
        Console.WriteLine(new Urgent(new Sms()).Send("overdue"));
    }
}

public interface IChannel { string Deliver(string text); }
public sealed class Sms : IChannel
{
    public string Deliver(string text) => $"SMS / {text}";
}

public sealed class Email : IChannel
{
    public string Deliver(string text) => $"Email / {text}";
}

public class Notice(IChannel channel)
{
    public virtual string Send(string text) => channel.Deliver(text);
}

public sealed class Urgent(IChannel channel) : Notice(channel)
{
    public override string Send(string text) => base.Send($"Urgent: {text}");
}
