namespace Samples.TemplateMethod;

public static class Demo
{
    public static void Main()
    {
        var tags = new Tags().Import([" crm ", " ", "vip"]);
        Console.WriteLine(string.Join(",", tags));
    }
}

public abstract class Importer
{
    public string[] Import(IEnumerable<string> rows) =>
        rows.Select(row => row.Trim())
            .Where(row => row.Length > 0)
            .Select(Normalize)
            .ToArray();

    protected abstract string Normalize(string value);
}

public sealed class Tags : Importer
{
    protected override string Normalize(string value) => value.ToUpperInvariant();
}

public sealed class Hosts : Importer
{
    protected override string Normalize(string value) => value.ToLowerInvariant();
}
