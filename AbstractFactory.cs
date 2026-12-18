namespace Samples.AbstractFactory;

public static class Demo
{
    public static void Main()
    {
        Console.WriteLine(Notice.Create(new English(), 12));
    }
}

public interface ISubject { string Title { get; } }
public interface IBody { string Receipt(int id); }
public sealed record Subject(string Title) : ISubject;
public sealed class Body(string label) : IBody
{
    public string Receipt(int id) => $"{label} {id}";
}

public interface INoticeFactory
{
    ISubject Subject();
    IBody Body();
}

public sealed class English : INoticeFactory
{
    public ISubject Subject() => new Subject("Paid");
    public IBody Body() => new Body("Receipt");
}

public sealed class Persian : INoticeFactory
{
    public ISubject Subject() => new Subject("پرداخت شد");
    public IBody Body() => new Body("رسید");
}

public static class Notice
{
    public static string Create(INoticeFactory factory, int id) =>
        $"{factory.Subject().Title} | {factory.Body().Receipt(id)}";
}
