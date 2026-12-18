namespace Samples.Prototype;

public static class Demo
{
    public static void Main()
    {
        var template = new Campaign(["crm"]);
        var copy = template.Copy();
        copy.Tags.Add("winter");
        Console.WriteLine($"Template: {template.Tags.Count}, copy: {copy.Tags.Count}");
    }
}

public sealed class Campaign(IEnumerable<string> tags)
{
    public List<string> Tags { get; } = [.. tags];
    public Campaign Copy() => new(Tags);
}
