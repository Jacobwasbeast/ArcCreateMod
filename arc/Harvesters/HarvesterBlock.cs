using ArcCreate.Contraptions.Actors;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Harvesters;

public sealed class HarvesterBlock : AttachedActorBlock, IEntityBlock
{
    public HarvesterBlock()
    {
        BlockEntity = true;
    }

    public BlockEntity NewBlockEntity(Level level, int data) => CreateActors.HarvesterType.Instantiate();

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        base.OnRemove(level, pos, state);
        level.RemoveBlockEntity(pos);
    }
}
