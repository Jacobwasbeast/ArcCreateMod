using Arc.Api.Tags;
using Arc.Api.Util;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Decoration;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Fans.Treatments;

internal sealed class CatalystTag
{
    private readonly Tag<Block> _tag;

    internal CatalystTag(string name)
    {
        _tag = TagRegistry.Block(new Identifier(CreateMod.Id, "fan_processing_catalysts/" + name));
    }

    internal bool IsAt(Level level, BlockPos pos)
    {
        BlockState state = level.GetBlockState(pos);
        return _tag.Contains(state.GetBlock()) &&
               (!CampfireBlock.IsCampfire(state) || CampfireBlock.IsLitCampfire(state));
    }
}
