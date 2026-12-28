namespace ArcCreate.Ponder;

internal sealed class PonderChapter
{
    private readonly string[] _items;

    internal PonderChapter(string[] items)
    {
        _items = items;
    }

    internal PonderChapter Add(string structure, PonderStoryboard storyboard)
    {
        var entry = new PonderEntry(structure, storyboard);
        foreach (string item in _items)
            PonderBook.Add(CreateMod.Id + ":" + item, entry);
        return this;
    }
}
