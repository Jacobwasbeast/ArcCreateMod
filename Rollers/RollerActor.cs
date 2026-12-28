using System;
using System.Collections.Generic;
using ArcCreate.Breaking;
using ArcCreate.Contraptions.Actors;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Contraptions.Pulleys;
using ArcCreate.Kinetics;
using ArcCreate.Trains.Tracks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Items.Tools;
using ConsolesForever.Levels;

namespace ArcCreate.Rollers;

internal sealed class RollerActor : BreakingActor
{
    private const string OriginTag = "ReferencePos";
    private const double Reach = 0.45;
    private const double Drop = 2.0;
    private const double WheelRadius = 16.5 / 16.0;
    private const float SpeedBoost = 1.5f;
    private const float Slowest = 100.0f / 128.0f;
    private const float Fastest = 1600.0f;
    private const int PaveTicks = 2;

    protected override MachineDamage Damage => MachineDamage.Roller;

    public override bool IsActive(ActorContext context)
    {
        return base.IsActive(context) && context.Contraption is not PulleyContraption &&
               context.IsHeadedTowards(AttachedActorBlock.FacingOf(context.State));
    }

    public override Vector3d GetReach(ActorContext context)
    {
        return Vector3d.StepOf(AttachedActorBlock.FacingOf(context.State)) * Reach - new Vector3d(0.0, Drop, 0.0);
    }

    protected override float GetBreakSpeed(ActorContext context)
    {
        return Math.Clamp(base.GetBreakSpeed(context) * SpeedBoost, Slowest, Fastest);
    }

    protected override bool CanBreak(Level level, BlockPos pos, BlockState state)
    {
        foreach (Direction side in Direction.Values)
            if (RoadFiller.IsPortal(level.GetBlockState(pos.Relative(side))))
                return false;
        return base.CanBreak(level, pos, state) && state.GetBlock() is not TrackBlock && Collision.Exists(level, pos);
    }

    protected override void Clear(ActorContext context, BlockPos pos, BlockState state)
    {
        var filler = new RoadFiller(context);
        List<RoadCell> road = TrackBed.Find(context, pos);
        if (FindHardest(context, FindObstacles(context, filler, road)) is not BlockPos target)
        {
            Pave(context, filler, road, pos);
            return;
        }

        context.Data.PutLong(OriginTag, pos.CompressBlockPos());
        Begin(context, target);
    }

    protected override void OnBroken(ActorContext context, BlockPos pos, BlockState state)
    {
        base.OnBroken(context, pos, state);
        if (!context.Data.Contains(OriginTag))
            return;
        BlockPos origin = BlockPos.DecompressBlockPos(context.Data.GetLong(OriginTag));
        context.Data.Remove(OriginTag);
        var filler = new RoadFiller(context);
        List<RoadCell> road = TrackBed.Find(context, origin);
        foreach (BlockPos other in FindObstacles(context, filler, road))
            if (other != pos)
                Break(context, other, context.Level.GetBlockState(other));
        Pave(context, filler, road, origin);
    }

    protected override void Break(ActorContext context, BlockPos pos, BlockState state)
    {
        bool isLost = NeedsBetterPickaxe(state);
        foreach (ItemInstance drop in BlockDrops.Destroy(context.Level, pos, state))
            if (!isLost && !context.Level.Random.NextBoolean())
                ActorItems.Collect(context, drop);
    }

    protected override void TickClient(ActorContext context) => ActorSpin.Of(context).Roll(context, WheelRadius);

    private List<BlockPos> FindObstacles(ActorContext context, RoadFiller filler, List<RoadCell> road)
    {
        var obstacles = new List<BlockPos>();
        if (!filler.IsTunnelling)
            return obstacles;
        Level level = context.Level;
        foreach (RoadCell cell in road)
            for (int height = filler.GetLowestCleared(cell); height <= cell.HighestObstacle; height++)
            {
                BlockPos above = cell.Pos.Above(height);
                BlockState state = level.GetBlockState(above);
                if (!filler.IsPart(state, height) && CanBreak(level, above, state))
                    obstacles.Add(above);
            }

        return obstacles;
    }

    private static BlockPos? FindHardest(ActorContext context, List<BlockPos> obstacles)
    {
        BlockPos? hardest = null;
        float most = -1.0f;
        foreach (BlockPos pos in obstacles)
        {
            float hardness = context.Level.GetBlockState(pos).GetDestroySpeed(context.Level, pos);
            if (hardness < most)
                continue;
            most = hardness;
            hardest = pos;
        }

        return hardest;
    }

    private static void Pave(ActorContext context, RoadFiller filler, List<RoadCell> road, BlockPos pos)
    {
        if (filler.Fill(road))
            Revisit(context, pos, PaveTicks);
    }

    private static bool NeedsBetterPickaxe(BlockState state)
    {
        return ((PickaxeItem)Items.NetheritePickaxe).CanDestroySpecial(state) &&
               !((PickaxeItem)Items.WoodenPickaxe).CanDestroySpecial(state);
    }
}
