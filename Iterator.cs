namespace Samples.Iterator;

public static class Demo
{
    public static void Main()
    {
        var source = new Pages([1, 2], [3]);
        Console.WriteLine($"First: {source.Items().First()}, pages: {source.Visited}");
    }
}

public sealed class Pages(params int[][] pages)
{
    public int Visited { get; private set; }

    public IEnumerable<int> Items()
    {
        foreach (var page in pages)
        {
            Visited++;
            foreach (var id in page)
                yield return id;
        }
    }
}
