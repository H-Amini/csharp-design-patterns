namespace Samples.Flyweight;

public static class Demo
{
    public static void Main()
    {
        var catalog = new Templates();
        Console.WriteLine(catalog.Get("Hello").Render("Mina"));
    }
}

public sealed record Template(string Greeting)
{
    public string Render(string name) => $"{Greeting}, {name}";
}

public sealed class Templates
{
    private readonly Dictionary<string, Template> _cache = [];

    public Template Get(string greeting)
    {
        if (!_cache.TryGetValue(greeting, out var template))
            _cache[greeting] = template = new Template(greeting);

        return template;
    }
}
