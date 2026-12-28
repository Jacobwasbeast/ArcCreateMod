using ConsolesForever.Items;

namespace ArcCreate.Assemblies;

internal interface IBarredItem
{
    bool HasBar(ItemInstance stack);

    float GetBarFill(ItemInstance stack);

    int GetBarColour(ItemInstance stack);
}
