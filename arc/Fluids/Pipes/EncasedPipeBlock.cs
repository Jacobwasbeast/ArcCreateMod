using ArcCreate.Relays.Encased;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcCreate.Fluids.Pipes;

public sealed class EncasedPipeBlock : SixWayPipeBlock, IEncased
{
    private readonly PipeBlock _pipe;

    public EncasedPipeBlock(PipeBlock pipe)
    {
        _pipe = pipe;
    }

    public override bool IsCubeShaped(BlockState state) => true;

    public override BlockFaceShape GetBlockFaceShape(LevelSource levelSource, BlockState state, BlockPos pos,
        Direction direction) => BlockFaceShape.Solid;

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateMod.PipeType.Instantiate();

    public BlockState GetEncased(Level level, BlockPos pos, BlockState bare) => CopyOpen(bare);

    public override bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player)
    {
        Direction along = Direction.UP;
        foreach (Direction side in Direction.Values)
        {
            if (!IsOpenAt(state, side))
                continue;
            along = side;
            break;
        }

        Encasings.Strip(level, pos, state, _pipe.Connect(level, pos, _pipe.CopyOpen(state), along, null));
        return false;
    }

    public override Item GetResource(BlockState state, Random random, int lootBonus) => Item.ByBlock(_pipe);

    public override ItemInstance GetCloneItemInstance(Level level, BlockPos pos, BlockState state) => new(_pipe);
}
