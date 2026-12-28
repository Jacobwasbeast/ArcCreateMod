using Arc.Api.Client.Rendering;
using Arc.Api.Transfer;
using ArcCreate.Fluids.Potions;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Items.Brewing;
using ConsolesForever.Levels;

namespace ArcCreate.Rendering;

internal sealed class PotionFluidRenderHandler : FluidVariantRenderHandler
{
    private const int Remembered = 16;

    private readonly (FluidVariant Fluid, int Color)[] _colors = new (FluidVariant, int)[Remembered];
    private int _next;

    public override string GetName(FluidVariant variant)
    {
        ItemInstance bottle = PotionFluid.Bottle(variant);
        PotionType type = bottle.GetItem() == Items.SplashPotion ? PotionType.Splash :
            bottle.GetItem() == Items.LingeringPotion ? PotionType.Lingering : PotionType.Normal;
        return PotionUtils.GetPotion(bottle).GetName(type);
    }

    public override int GetColor(FluidVariant variant, LevelSource view = null, BlockPos? pos = null)
    {
        foreach ((FluidVariant fluid, int color) in _colors)
            if (ReferenceEquals(fluid, variant))
                return color;
        int found = PotionFluid.Block.GetTint(variant);
        _colors[_next] = (variant, found);
        _next = (_next + 1) % Remembered;
        return found;
    }
}
