using System.Collections.Generic;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Decoration;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcCreate.Decoration.Bells;

public abstract class TollingBellBlock : BellBlock
{
    private const double HighestHit = 0.8124;
    private const float SoundRange = 16.0f;

    private static readonly DirectionalBoxes s_floor = new((0.0, 5.0, 5.0, 16.0, 11.0, 16.0),
        (3.0, 3.0, 3.0, 13.0, 13.0, 15.0));

    private static readonly DirectionalBoxes s_ceiling = new((0.0, 5.0, 0.0, 16.0, 11.0, 11.0),
        (3.0, 3.0, 3.0, 13.0, 13.0, 15.0));

    private static readonly DirectionalBoxes s_singleWall = new((5.0, 8.0, 5.0, 11.0, 16.0, 11.0),
        (3.0, 3.0, 3.0, 13.0, 13.0, 15.0));

    private static readonly DirectionalBoxes s_doubleWall = new((5.0, 0.0, 5.0, 11.0, 16.0, 11.0),
        (3.0, 3.0, 3.0, 13.0, 13.0, 15.0));

    private readonly float _volume;
    private readonly float _pitch;

    protected TollingBellBlock(float volume, float pitch)
    {
        _volume = volume;
        _pitch = pitch;
    }

    protected abstract SoundEvent TollSound { get; }

    internal static Direction FacingOf(BlockState state) => state.GetValue(Facing());

    internal static bool IsOnWall(BlockState state)
    {
        BellBlockAttachment attachment = state.GetValue(Attachment);
        return attachment == SingleWall || attachment == DoubleWall;
    }

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos) => GetBoxes(state).Outline;

    public override void AddCollisionAABBs(BlockState state, Level level, BlockPos pos, AABB box, List<AABB> boxes,
        Entity entity, bool isActualState)
    {
        GetBoxes(state).AddCollisions(this, pos, box, boxes);
    }

    public override void GetOutlineAABBs(BlockState state, Level level, BlockPos pos, List<AABB> boxes)
    {
        GetBoxes(state).AddOutlines(pos, boxes);
    }

    public override HitResult Clip(BlockState state, Level level, BlockPos pos, Vec3 from, Vec3 to)
    {
        return GetBoxes(state).Clip(this, pos, from, to);
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (!CanRingFrom(state, direction, hitY))
            return false;
        if (Ring(level, pos, direction))
            OnRungBy(player);
        return true;
    }

    public override void OnProjectileHit(Level level, BlockState state, HitResult hit, Entity projectile)
    {
        if (CanRingFrom(state, hit.Direction, hit.Location.Y - hit.AsBlockPos.Y))
            Ring(level, hit.AsBlockPos, hit.Direction);
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        base.NeighborChanged(state, level, pos, block, fromPos);
        BlockState updated = level.GetBlockState(pos);
        if (updated.GetBlock() != this || state.GetValue(Powered) || !updated.GetValue(Powered))
            return;
        Direction facing = FacingOf(updated);
        Ring(level, pos, IsOnWall(updated) ? facing.GetClockWise() : facing);
    }

    private static bool CanRingFrom(BlockState state, Direction side, double height)
    {
        return side.Axis != DirectionAxis.Y && height <= HighestHit &&
               side.Axis == FacingOf(state).Axis != IsOnWall(state);
    }

    private static BoxSet GetBoxes(BlockState state)
    {
        BellBlockAttachment attachment = state.GetValue(Attachment);
        DirectionalBoxes boxes = attachment == Floor ? s_floor :
            attachment == Ceiling ? s_ceiling :
            attachment == SingleWall ? s_singleWall : s_doubleWall;
        return boxes.Get(FacingOf(state));
    }

    protected virtual void OnRungBy(Player player)
    {
    }

    private bool Ring(Level level, BlockPos pos, Direction direction)
    {
        if (level.IsClientSide || level.GetBlockEntity(pos) is not TollingBellBlockEntity bell || !bell.CanRing)
            return false;
        level.BlockEvent(pos, this, TollingBellBlockEntity.RingEvent, direction.Data3D);
        level.PlaySound(null, pos, TollSound, SoundSource.Blocks, _volume, _pitch, SoundRange);
        return true;
    }
}
