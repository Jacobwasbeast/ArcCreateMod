using ArcCreate.Fluids.Pipes;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcCreate.Fluids.Hoses;

public sealed class HosePulleyBlock : HorizontalKineticBlock
{
    public HosePulleyBlock() : base(Material.Metal)
    {
    }

    internal static Direction ShaftSideOf(BlockState state) => FacingOf(state).GetClockWise();

    internal static Direction PipeSideOf(BlockState state) => FacingOf(state).GetCounterClockWise();

    public override DirectionAxis GetRotationAxis(BlockState state) => ShaftSideOf(state).Axis;

    public override bool HasShaftTowards(BlockState state, Direction face) => face == ShaftSideOf(state);

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateHoses.PulleyType.Instantiate();

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        Direction shaft = FindShaft(level, pos, false) ?? FindPipe(level, pos)?.GetOpposite();
        return DefaultBlockState.SetValue(FacingProperty,
            shaft?.GetCounterClockWise() ?? placer.GetDirection().GetOpposite());
    }

    private static Direction FindPipe(Level level, BlockPos pos)
    {
        Direction found = null;
        foreach (Direction side in DirectionPlane.Horizontal.Iterator())
        {
            if (!PipeSearch.CanConnect(level, pos.Relative(side), side))
                continue;
            if (found != null && found.Axis != side.Axis)
                return null;
            found = side;
        }

        return found;
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        if (!level.IsClientSide && level.GetBlockEntity(pos) is HosePulleyBlockEntity pulley)
            pulley.Stop();
        base.OnRemove(level, pos, state);
    }
}
