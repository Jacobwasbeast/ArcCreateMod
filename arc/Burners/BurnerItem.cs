using ConsolesForever.Items;

namespace ArcCreate.Burners;

public sealed class BurnerItem : BlockItem
{
    public BurnerItem(BurnerBlock block) : base(block)
    {
    }

    public override int GetLevelDataForAuxValue(int auxValue) => HeatLevel.Smouldering.Index;
}
