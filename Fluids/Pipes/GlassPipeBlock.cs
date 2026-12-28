using ArcCreate.Brackets;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcCreate.Fluids.Pipes;

public sealed class GlassPipeBlock : BasePipeBlock, IBracketable
{
    private const double Near = 4.0 / 16.0;
    private const double Far = 12.0 / 16.0;

    private static readonly AABB[] s_shapes =
    {
        AABB.NewPermanent(0.0, Near, Near, 1.0, Far, Far),
        AABB.NewPermanent(Near, 0.0, Near, Far, 1.0, Far),
        AABB.NewPermanent(Near, Near, 0.0, Far, Far, 1.0)
    };

    private readonly PipeBlock _pipe;

    public GlassPipeBlock(PipeBlock pipe)
    {
        _pipe = pipe;
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(Axis, DirectionAxis.Y));
    }

    BracketType IBracketable.BracketType => BracketType.Pipe;
    private static EnumProperty<DirectionAxis> Axis => RotatedPillarBlock.RotatedPillarBlockAxisProperty;

    DirectionAxis IBracketable.FindBracketAxis(BlockState state) => state.GetValue(Axis);

    public override bool IsOpenAt(BlockState state, Direction side) => side.Axis == state.GetValue(Axis);

    internal BlockState GetState(DirectionAxis along) => DefaultBlockState.SetValue(Axis, along);

    public override BlockEntity NewBlockEntity(Level level, int data) => CreatePipes.GlassType.Instantiate();

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        return s_shapes[(int)state.GetValue(Axis).Id];
    }

    public override bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player)
    {
        if (BracketSlot.Detach(level, pos, player))
            return false;
        Direction along = AxisMath.Positive(state.GetValue(Axis));
        (level.GetBlockEntity(pos) as IReorientable)?.Reorient(_pipe.Connect(level, pos, _pipe.CopyOpen(state), along,
            null));
        return false;
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        BracketSlot.Drop(level, pos);
        base.OnRemove(level, pos, state);
    }

    public override Item GetResource(BlockState state, Random random, int lootBonus) => Item.ByBlock(_pipe);

    public override ItemInstance GetCloneItemInstance(Level level, BlockPos pos, BlockState state) => new(_pipe);

    public override BlockState Rotate(BlockState state, Rotation rotation)
    {
        return GetState(rotation.Rotate(AxisMath.Positive(state.GetValue(Axis))).Axis);
    }

    public override void GetIdentity(BlockState state, BlockIdentity identity)
    {
        base.GetIdentity(state, identity);
        identity.Set("alt", "false");
    }

    public override BlockState GetBlockState(int data)
    {
        return GetState(DirectionAxis.Values[data % DirectionAxis.Values.Length]);
    }

    public override int ConvertBlockStateToLegacyData(BlockState state) => (int)state.GetValue(Axis).Id;

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { Axis }, 1);
    }
}
