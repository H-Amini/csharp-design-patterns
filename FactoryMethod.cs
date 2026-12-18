namespace Samples.FactoryMethod;

public static class Demo
{
    public static void Main()
    {
        Console.WriteLine(new TextExport().Render([42]));
    }
}

public interface IFormatter { string Format(int id); }
public sealed class TextRow : IFormatter
{
    public string Format(int id) => $"id={id}";
}

public sealed class JsonRow : IFormatter
{
    public string Format(int id) => $"{{\"id\":{id}}}";
}

public abstract class Export
{
    protected abstract IFormatter CreateFormatter();

    public string Render(IEnumerable<int> ids)
    {
        var formatter = CreateFormatter();
        return string.Join("\n", ids.Select(formatter.Format));
    }
}

public sealed class TextExport : Export
{
    protected override IFormatter CreateFormatter() => new TextRow();
}

public sealed class JsonExport : Export
{
    protected override IFormatter CreateFormatter() => new JsonRow();
}
