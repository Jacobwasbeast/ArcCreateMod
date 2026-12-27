using System;
using System.Collections.Generic;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Decoration;
using ArcCreate.Decoration.Metalwork;
using ArcCreate.Trains.Graph;
using ArcCreate.Trains.Portals;
using ArcCreate.Trains.Stations;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Pathfinding;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcCreate.Trains.Tracks;

public class TrackBlock : BoxedBlock, IWrenchable, IWideBlock
{
    private const string JointProperty = "turn";
    private const string WaterProperty = "waterlogged";

    public TrackBlock() : base(Material.Metal, Shape)
    {
        RegisterDefaultState(StateDefinition.Any().SetValue(Shape, TrackShape.AlongZ));
    }

    internal static EnumProperty<TrackShape> Shape { get; } =
        new("shape", typeof(TrackShape), new HashSet<TrackShape>(TrackShape.All));

    protected virtual bool IsJoint => false;

    internal static bool Is(BlockState state) => state.GetBlock() is TrackBlock;

    internal static TrackShape ShapeOf(BlockState state) => state.GetValue(Shape);

    internal static bool RunsAlong(BlockState state, DirectionAxis axis)
    {
        return Is(state) && ShapeOf(state) == (axis == DirectionAxis.X ? TrackShape.AlongX : TrackShape.AlongZ);
    }

    internal static BlockState FindPlacement(Level level, BlockPos pos, LivingEntity placer)
    {
        TrackShape shape = FindLevelShape(LookOf(placer));
        if (shape.Axes[0].LengthSquared == 1.0)
            shape = FindRise(level, pos, shape);
        return CreateTracks.Track.DefaultBlockState.SetValue(Shape, shape);
    }

    internal static Vector3d LookOf(LivingEntity entity)
    {
        Vec3 look = entity.GetViewVector(1.0f);
        return new Vector3d(look.X, look.Y, look.Z);
    }

    IReadOnlyList<TiltedBox> IWideBlock.GetWideBoxes(BlockState state) => TrackBoxes.GetWide(ShapeOf(state));

    public override void GetIdentity(BlockState state, BlockIdentity identity)
    {
        base.GetIdentity(state, identity);
        identity.SetName(CreateTracks.TrackName);
        identity.Set(JointProperty, IsJoint ? "true" : "false");
        identity.Set(WaterProperty, "false");
    }

    public override bool CanContainLiquid(BlockState state) => true;

    public override PistonPushReaction GetPistonPushReaction(BlockState state) => PistonPushReaction.Block;

    public override bool IsPathfindable(BlockState state, LevelSource levelSource, BlockPos pos,
        PathComputationType type) => false;

    public override bool MayPlace(Level level, BlockPos pos)
    {
        return base.MayPlace(level, pos) && CanSurvive(level, pos, DefaultBlockState);
    }

    public override bool CanSurvive(Level level, BlockPos pos, BlockState state)
    {
        return !Is(level.GetBlockState(pos.Below()));
    }

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        return FindPlacement(level, pos, placer);
    }

    public override void OnPlace(Level level, BlockPos pos, BlockState state)
    {
        if (level.IsClientSide)
            return;
        level.AddToTickNextTick(pos, this, 1);
        UpdateGirders(level, pos, ShapeOf(state));
    }

    public override void Tick(Level level, BlockPos pos, BlockState state, Random random)
    {
        if (level.IsClientSide)
            return;
        TrackPropagator.Add(level, pos);
        PortalTracks.Connect(level, pos, ShapeOf(state));
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        TrackShape shape = ShapeOf(state);
        if (level.IsClientSide || !shape.IsPortal)
            return;
        BlockPos portal = pos.Relative(shape.Facing);
        if (level.HasChunkAt(portal) && !PortalTracks.IsPortal(level.GetBlockState(portal)))
            level.RemoveBlock(pos);
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        base.OnRemove(level, pos, state);
        if (level.IsClientSide)
            return;
        BlockState next = level.GetBlockState(pos);
        List<TrackExit> exits = Is(next) && ShapeOf(next) == ShapeOf(state)
            ? null
            : TrackWalker.FindExits(level, pos, state, false);
        ReleaseCurves(level, pos);
        if (exits != null)
            TrackPropagator.Remove(level, pos, exits);
        UpdateGirders(level, pos, ShapeOf(state));
    }

    public override void AddCollisionAABBs(BlockState state, Level level, BlockPos pos, AABB entityBox,
        List<AABB> collidingBoxes, Entity entity, bool isActualState)
    {
        if (!ShapeOf(state).IsSlope)
            TrackBoxes.Floor.AddCollisions(this, pos, entityBox, collidingBoxes);
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        return AssemblyBogeys.Use(level, pos, player, hand);
    }

    public override Item GetResource(BlockState state, Random random, int lootBonus) => CreateTracks.TrackItem;

    public override ItemInstance GetCloneItemInstance(Level level, BlockPos pos, BlockState state)
    {
        return new ItemInstance(CreateTracks.TrackItem);
    }

    public override BlockState Rotate(BlockState state, Rotation rotation)
    {
        return state.SetValue(Shape, ShapeOf(state).Rotate(rotation));
    }

    public override BlockState Mirror(BlockState state, Mirror mirror)
    {
        return state.SetValue(Shape, ShapeOf(state).Mirror(mirror));
    }

    public bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player) => false;

    protected virtual void ReleaseCurves(Level level, BlockPos pos)
    {
    }

    protected override BoxSet GetBoxes(BlockState state) => TrackBoxes.GetAimed(ShapeOf(state));

    private static TrackShape FindLevelShape(Vector3d look)
    {
        look = new Vector3d(look.X, 0.0, look.Z).Normalize();
        TrackShape best = TrackShape.AlongZ;
        double nearest = double.MinValue;
        foreach (TrackShape shape in TrackShape.Level)
        {
            double match = Math.Abs(shape.Axes[0].Normalize().Dot(look));
            if (match < nearest)
                continue;
            nearest = match;
            best = shape;
        }

        return best;
    }

    private static TrackShape FindRise(Level level, BlockPos pos, TrackShape shape)
    {
        Direction facing = shape.Axes[0].GetNearest();
        foreach (Direction side in new[] { facing.GetOpposite(), facing })
        {
            BlockPos ahead = pos.Relative(side);
            BlockPos above = ahead.Above();
            if (level.GetBlockState(ahead).GetBlockFaceShape(level, ahead, Direction.UP) == BlockFaceShape.Solid &&
                level.GetBlockState(above).GetBlockFaceShape(level, above, Direction.Down) != BlockFaceShape.Solid)
                return TrackShape.Rising(side);
        }

        return shape;
    }

    private static void UpdateGirders(Level level, BlockPos pos, TrackShape shape)
    {
        foreach (Vector3d axis in shape.Axes)
        {
            if (axis.LengthSquared > 1.0)
                continue;
            Direction beside = axis.GetNearest().GetClockWise();
            GirderBlock.FollowTrack(level, pos.Below().Relative(beside));
            GirderBlock.FollowTrack(level, pos.Below().Relative(beside.GetOpposite()));
        }
    }
}
