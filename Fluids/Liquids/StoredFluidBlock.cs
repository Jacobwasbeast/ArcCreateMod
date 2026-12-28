using Arc.Api.Transfer;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Liquids;

namespace ArcCreate.Fluids.Liquids;

public class StoredFluidBlock : LiquidBlock
{
    internal const int Untinted = 0xFFFFFF;

    public StoredFluidBlock(MaterialColor color) : base(new LiquidMaterial(color).DestroyOnPush())
    {
        DerivedInit();
        SetTicking(false);
    }

    internal virtual int GetTint(FluidVariant fluid) => Untinted;
}
