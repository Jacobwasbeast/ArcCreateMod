using ArcCreate.Shapes;
using ArcCreate.Soundscapes;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Ai.Pathfinding;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcCreate.Kinetics;

public abstract class KineticBlock : BaseEntityBlock, IWrenchable
{
    protected KineticBlock(Material material) : base(material)
    {
    }

    public float StressImpact { get; internal set; }
    public float StressCapacity { get; internal set; }
    public virtual CogSize Cog => CogSize.None;
    internal virtual (float From, float To) SpinRing => (0.75f, 0.65f);
    protected virtual bool IsNoisy => true;
    protected virtual bool HasCogs => Cog != CogSize.None;

    internal static DirectionAxis AxisOf(BlockState state) => ((KineticBlock)state.GetBlock()).GetRotationAxis(state);

    public abstract DirectionAxis GetRotationAxis(BlockState state);

    public abstract bool HasShaftTowards(BlockState state, Direction face);

    public virtual bool CanStand(Level level, BlockPos pos, BlockState state) => true;

    public virtual BlockState GetTurned(BlockState state, DirectionAxis around) => state;

    protected virtual BlockState FindTurned(Level level, BlockPos pos, BlockState state, Direction face)
    {
        return GetTurned(state, face.Axis);
    }

    public virtual bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player)
    {
        BlockState turned = FindTurned(level, pos, state, face);
        if (turned == state || !CanStand(level, pos, turned) ||
            level.GetBlockEntity(pos) is not KineticBlockEntity entity)
            return false;
        entity.Reorient(turned);
        OnTurned(level, pos, turned);
        return true;
    }

    protected virtual void OnTurned(Level level, BlockPos pos, BlockState state)
    {
    }

    public override bool IsCubeShaped(BlockState state) => false;

    public override bool IsSolidRender(BlockState state) => false;

    public override bool IsPathfindable(BlockState state, LevelSource levelSource, BlockPos pos,
        PathComputationType type) => false;

    public override BlockFaceShape GetBlockFaceShape(LevelSource levelSource, BlockState state, BlockPos pos,
        Direction direction) => FaceSupport.Find(state, direction);

    public override bool IsTopSolidBlocking(BlockState state) => FaceSupport.IsTopFull(state);

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        if (!level.IsClientSide && level.GetBlockEntity(pos) is KineticBlockEntity entity)
            entity.Disconnect(state);
        base.OnRemove(level, pos, state);
    }

    internal void MakeNoise(KineticBlockEntity entity)
    {
        if (IsNoisy)
            MachineNoise.Turning.Make(entity, entity.Speed);
        if (HasCogs)
            MachineNoise.Cogs.Make(entity, entity.Speed);
    }

    internal static CogSize CogOf(BlockState state)
    {
        return state.GetBlock() is KineticBlock block ? block.Cog : CogSize.None;
    }

    internal static Direction FindShaft(LevelSource level, BlockPos pos, bool vertical = true)
    {
        Direction found = null;
        foreach (Direction side in Direction.Values)
        {
            if (!vertical && side.Axis == DirectionAxis.Y)
                continue;
            BlockState state = level.GetBlockState(pos.Relative(side));
            if (state.GetBlock() is not KineticBlock block || !block.HasShaftTowards(state, side.GetOpposite()))
                continue;
            if (found != null && found.Axis != side.Axis)
                return null;
            found = side;
        }

        return found;
    }
}
