namespace Samples.Builder;

public static class Demo
{
    public static void Main()
    {
        var request = new ExportBuilder("acme").PageSize(50).Build();
        Console.WriteLine($"{request.Tenant} / {request.Limit}");
    }
}

public sealed record ExportRequest(string Tenant, int Limit);

public sealed class ExportBuilder
{
    private readonly string _tenant;
    private int _limit = 25;

    public ExportBuilder(string tenant)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(tenant);
        _tenant = tenant;
    }

    public ExportBuilder PageSize(int count)
    {
        if (count is < 1 or > 100)
            throw new ArgumentOutOfRangeException(nameof(count));

        _limit = count;
        return this;
    }

    public ExportRequest Build() => new(_tenant, _limit);
}
