using Arc.Api.Transfer;
using ArcCreate.Fluids.Liquids;
using ConsolesForever.Blocks;
using ConsolesForever.Items.Brewing;

namespace ArcCreate.Fluids.Potions;

public sealed class PotionFluidBlock : StoredFluidBlock
{
    public PotionFluidBlock() : base(MaterialColor.ColorPink)
    {
    }

    internal override int GetTint(FluidVariant fluid) => PotionUtils.GetColor(PotionFluid.Bottle(fluid));
}
