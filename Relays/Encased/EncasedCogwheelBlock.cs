using ArcCreate.Kinetics;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcCreate.Relays.Encased;

public sealed class EncasedCogwheelBlock : AxisKineticBlock, IEncased, IStrippable
{
    private readonly CogwheelBlock _cogwheel;

    public EncasedCogwheelBlock(CogwheelBlock cogwheel) : base(Material.Stone)
    {
        _cogwheel = cogwheel;
        StoresAllStates = true;
        RegisterDefaultState(DefaultBlockState.SetValue(TopShaft, false).SetValue(BottomShaft, false));
    }

    public override CogSize Cog => _cogwheel.Cog;

    protected override bool IsNoisy => false;

    private static BooleanProperty TopShaft { get; } = new("top_shaft");
    private static BooleanProperty BottomShaft { get; } = new("bottom_shaft");

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override bool HasShaftTowards(BlockState state, Direction face)
    {
        return face.Axis == state.GetValue(Axis) && state.GetValue(ShaftAt(face));
    }

    public override bool CanStand(Level level, BlockPos pos, BlockState state)
    {
        return CogwheelBlock.Fits(level, pos, state.GetValue(Axis), Cog);
    }

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateMod.RelayType.Instantiate();

    public override bool ShouldRenderFace(BlockState state, LevelSource level, BlockPos pos, Direction face)
    {
        BlockState beside = level.GetBlockState(pos.Relative(face));
        return (beside.GetBlock() != this || beside.GetValue(Axis) != state.GetValue(Axis)) &&
               base.ShouldRenderFace(state, level, pos, face);
    }

    public override bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player)
    {
        if (face.Axis != state.GetValue(Axis))
            return base.Turn(level, pos, state, face, player);
        BooleanProperty shaft = ShaftAt(face);
        (level.GetBlockEntity(pos) as KineticBlockEntity)?.Reorient(state.SetValue(shaft, !state.GetValue(shaft)));
        return true;
    }

    public override BlockState GetTurned(BlockState state, DirectionAxis around)
    {
        return Face(state, AxisMath.Turn(AxisMath.Positive(state.GetValue(Axis)), around));
    }

    public override BlockState Rotate(BlockState state, Rotation rotation)
    {
        return Face(state, rotation.Rotate(AxisMath.Positive(state.GetValue(Axis))));
    }

    public override BlockState Mirror(BlockState state, Mirror mirror)
    {
        return Face(state, mirror.Apply(AxisMath.Positive(state.GetValue(Axis))));
    }

    public BlockState GetEncased(Level level, BlockPos pos, BlockState bare)
    {
        DirectionAxis axis = bare.GetValue(Axis);
        Direction top = AxisMath.Positive(axis);
        return DefaultBlockState.SetValue(Axis, axis).SetValue(TopShaft, MeetsShaft(level, pos, top))
            .SetValue(BottomShaft, MeetsShaft(level, pos, top.GetOpposite()));
    }

    public bool Strip(Level level, BlockPos pos, BlockState state, Player player, float hitX, float hitY,
        float hitZ)
    {
        Encasings.Strip(level, pos, state, _cogwheel.GetState(state.GetValue(Axis)));
        return true;
    }

    public override Item GetResource(BlockState state, Random random, int lootBonus) => Item.ByBlock(_cogwheel);

    public override ItemInstance GetCloneItemInstance(Level level, BlockPos pos, BlockState state) => new(_cogwheel);

    public override int ConvertBlockStateToLegacyData(BlockState state) => 0;

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { Axis, TopShaft, BottomShaft }, 3);
    }

    private static BooleanProperty ShaftAt(Direction face) => AxisMath.IsPositive(face) ? TopShaft : BottomShaft;

    private static bool MeetsShaft(Level level, BlockPos pos, Direction face)
    {
        BlockState beside = level.GetBlockState(pos.Relative(face));
        return beside.GetBlock() is KineticBlock block && block.HasShaftTowards(beside, face.GetOpposite());
    }

    private static BlockState Face(BlockState state, Direction top)
    {
        BlockState faced = state.SetValue(Axis, top.Axis);
        return AxisMath.IsPositive(top)
            ? faced
            : faced.SetValue(TopShaft, state.GetValue(BottomShaft)).SetValue(BottomShaft, state.GetValue(TopShaft));
    }
}
