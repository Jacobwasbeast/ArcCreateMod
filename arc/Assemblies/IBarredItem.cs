using ConsolesForever.Items;

namespace ArcCreate.Assemblies;

internal interface IBarredItem
{
    float GetBarFill(ItemInstance stack);

    int GetBarColour(ItemInstance stack);
}
