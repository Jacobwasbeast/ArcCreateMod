namespace ArcCreate.Redstone.DisplayLinks.Sources;

internal interface IItemCounter
{
    void OnItemsPassed(DisplayContext context, int count);
}
