using ArcCreate.Settings.Server;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Generation.Features;
using ConsolesForever.Util.Math;

namespace ArcCreate.Materials;

public sealed class CentredOreFeature : OreFeature
{
    private const int Offset = 8;

    internal CentredOreFeature(Block ore, int size) : base(ore.DefaultBlockState, size)
    {
    }

    public override bool Place(Level level, Random random, BlockPos origin)
    {
        return !TerrainSettings.IsDisabled.IsOn && base.Place(level, random, origin.Offset(-Offset, 0, -Offset));
    }
}
