using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Liquids;

namespace ArcCreate.Fluids.Liquids;

public sealed class StoredFluidBlock : LiquidBlock
{
    public StoredFluidBlock(MaterialColor color) : base(new LiquidMaterial(color).DestroyOnPush())
    {
        DerivedInit();
        SetTicking(false);
    }
}
