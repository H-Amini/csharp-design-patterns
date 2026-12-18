namespace Samples.Strategy;

public static class Demo
{
    public static void Main()
    {
        var sender = new Reminder(new PreferSms());
        Console.WriteLine(sender.Route(new Contact(HasPhone: true)));
    }
}

public sealed record Contact(bool HasPhone);
public interface IRouting { string Choose(Contact contact); }

public sealed class PreferSms : IRouting
{
    public string Choose(Contact contact) => contact.HasPhone ? "SMS" : "Email";
}

public sealed class EmailOnly : IRouting
{
    public string Choose(Contact contact) => "Email";
}

public sealed class Reminder(IRouting routing)
{
    public string Route(Contact contact) => routing.Choose(contact);
}
