namespace Samples.Memento;

public static class Demo
{
    public static void Main()
    {
        var draft = new Draft("Hello");
        var history = new Stack<Draft.ISnapshot>();
        history.Push(draft.Save());
        draft.Edit("Goodbye");
        draft.Restore(history.Pop());
        Console.WriteLine($"Draft: {draft.Text}");
    }
}

public sealed class Draft(string text)
{
    public interface ISnapshot { }
    private sealed record Snapshot(string Text) : ISnapshot;

    public string Text { get; private set; } = text;
    public void Edit(string value) => Text = value;
    public ISnapshot Save() => new Snapshot(Text);

    public void Restore(ISnapshot snapshot) =>
        Text = snapshot is Snapshot saved ? saved.Text : throw new ArgumentException("Invalid snapshot.");
}
