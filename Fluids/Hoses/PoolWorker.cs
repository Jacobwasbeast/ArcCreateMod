using System;
using System.Collections.Generic;
using Arc.Api.Tags;
using Arc.Api.Util;
using ArcCreate.Settings.Server;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Liquids;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Sounds;

namespace ArcCreate.Fluids.Hoses;

internal abstract class PoolWorker
{
    protected const int LookedPerTick = 1024;
    private const int CheckInterval = 160;
    private const string EndlessTag = "Infinite";
    private const string RootTag = "LastPos";
    private const string LowestTag = "AffectedAreaFrom";
    private const string HighestTag = "AffectedAreaTo";
    private const float Volume = 0.3f;
    private const float SoundRange = 16.0f;
    private const int Drops = 20;
    private const double DropSpread = 0.125;

    private static readonly Tag<Block> s_allowed =
        TagRegistry.Block(new Identifier(CreateMod.Id, "bottomless/allow"));

    private static readonly Tag<Block> s_denied =
        TagRegistry.Block(new Identifier(CreateMod.Id, "bottomless/deny"));

    private bool _otherActed;
    private BlockPos? _lowest;
    private BlockPos _highest;

    protected PoolWorker(HosePulleyBlockEntity pulley, bool isTopFirst)
    {
        Pulley = pulley;
        Order = new PoolOrder(isTopFirst);
        Queue = new PriorityQueue<PoolStep, PoolStep>(Order);
        Wait = CheckInterval;
    }

    protected Level Level => Pulley.Level;
    protected HosePulleyBlockEntity Pulley { get; }
    protected BlockPos? Root { get; private set; }
    internal bool IsEndless { get; private protected set; }
    protected int Wait { get; private set; }
    protected bool HasActed => _lowest != null;
    protected PriorityQueue<PoolStep, PoolStep> Queue { get; }
    protected HashSet<BlockPos> Visited { get; } = new();
    private PoolOrder Order { get; }

    internal void OnOtherActed() => _otherActed = true;

    internal abstract void Tick();

    internal virtual void Reset()
    {
        WakeTouched();
        _lowest = null;
        Root = null;
        RestartWait();
        Visited.Clear();
        Queue.Clear();
        IsEndless = false;
    }

    protected bool TakeOtherActed()
    {
        bool acted = _otherActed;
        _otherActed = false;
        return acted;
    }

    protected void Settle(BlockPos root)
    {
        Root = root;
        Order.Root = root;
        Touch(root);
    }

    protected void Touch(BlockPos pos)
    {
        if (_lowest is not BlockPos lowest)
        {
            _lowest = _highest = pos;
            return;
        }

        _lowest = new BlockPos(Math.Min(lowest.X, pos.X), Math.Min(lowest.Y, pos.Y), Math.Min(lowest.Z, pos.Z));
        _highest = new BlockPos(Math.Max(_highest.X, pos.X), Math.Max(_highest.Y, pos.Y),
            Math.Max(_highest.Z, pos.Z));
    }

    protected void Enqueue(PoolStep step) => Queue.Enqueue(step, step);

    protected void RestartWait() => Wait = CheckInterval;

    protected void RestartLongWait() => Wait = CheckInterval * 2;

    protected void CountDown()
    {
        if (Wait > 0)
            Wait--;
    }

    protected static bool IsVast(HashSet<BlockPos> found, int more = 0)
    {
        int endless = FluidSettings.EndlessBlocks.Value;
        return endless >= 0 && found.Count + more >= endless;
    }

    protected bool IsWithinReach(BlockPos pos)
    {
        double range = FluidSettings.HoseRange.Value;
        return pos.DistSqr(Order.Root) <= range * range;
    }

    protected bool IsBottomless(LiquidBlock fluid)
    {
        return fluid != null && WorldRules.Get(Level, WorldRules.EndlessFluids) switch
        {
            WorldRules.Everything => true,
            WorldRules.AllowTagged => s_allowed.Contains(fluid),
            WorldRules.DenyTagged => !s_denied.Contains(fluid),
            _ => false
        };
    }

    protected bool Search(ref LiquidBlock fluid, Queue<PoolStep> frontier, HashSet<BlockPos> visited,
        List<PoolStep> found, bool searchesDown)
    {
        for (int i = 0; i < LookedPerTick && frontier.Count > 0 &&
                        (!IsVast(visited) || !IsBottomless(fluid)); i++)
        {
            PoolStep step = frontier.Dequeue();
            if (!visited.Add(step.Pos))
                continue;
            if (!Level.HasChunkAt(step.Pos))
                return false;
            LiquidBlock here = PoolCell.At(Level, step.Pos).Fluid;
            if (here == null)
                continue;
            fluid ??= here;
            if (here != fluid)
                continue;
            found.Add(step);
            foreach (Direction side in Direction.Values)
            {
                if (!searchesDown && side == Direction.Down)
                    continue;
                BlockPos next = step.Pos.Relative(side);
                if (!Level.HasChunkAt(next))
                    return false;
                if (visited.Contains(next) || !IsWithinReach(next))
                    continue;
                PoolCell cell = PoolCell.At(Level, next);
                if (cell.Fluid == null || side == Direction.UP && !cell.IsSource && !IsAboveRoot(next))
                    continue;
                frontier.Enqueue(new PoolStep(next, step.Distance + 1));
            }
        }

        return true;
    }

    protected void Splash(BlockPos pos, LiquidBlock fluid, bool isDrained)
    {
        bool isHot = fluid.Material == Material.Lava;
        SoundEvent sound = isDrained
            ? isHot ? SoundEvents.BucketFillLava : SoundEvents.BucketFill
            : isHot
                ? SoundEvents.BucketEmptyLava
                : SoundEvents.BucketEmpty;
        Level.PlaySound(null, pos, sound, SoundSource.Blocks, Volume, 1.0f, SoundRange);
        Level.SendParticles(ParticleType.ParticleBlockCrack, pos.X + 0.5, pos.Y + 0.5, pos.Z + 0.5, Drops, DropSpread,
            DropSpread, DropSpread, DropSpread, new[] { (int)Block.GetStateId(fluid.DefaultBlockState) });
    }

    private bool IsAboveRoot(BlockPos pos) => pos.X == Order.Root.X && pos.Z == Order.Root.Z;

    private void WakeTouched()
    {
        if (_lowest is not BlockPos lowest)
            return;
        for (int y = lowest.Y - 1; y <= _highest.Y + 1; y++)
            for (int x = lowest.X - 1; x <= _highest.X + 1; x++)
                for (int z = lowest.Z - 1; z <= _highest.Z + 1; z++)
                    Wake(new BlockPos(x, y, z));
    }

    private void Wake(BlockPos pos)
    {
        if (!Level.HasChunkAt(pos))
            return;
        PoolCell cell = PoolCell.At(Level, pos);
        if (cell.Fluid == null || IsEnclosed(pos, cell))
            return;
        BlockState state = cell.State;
        state.GetBlock().NeighborChanged(state, Level, pos, state.GetBlock(), pos);
    }

    private bool IsEnclosed(BlockPos pos, PoolCell cell)
    {
        if (!cell.IsSource)
            return false;
        foreach (Direction side in Direction.Values)
            if (side != Direction.UP && !PoolCell.At(Level, pos.Relative(side)).Holds(cell.Fluid))
                return false;
        return true;
    }

    internal virtual void Load(CompoundTag tag)
    {
        IsEndless = tag.GetBoolean(EndlessTag);
        if (!tag.Contains(RootTag))
            return;
        Settle(BlockPos.DecompressBlockPos(tag.GetLong(RootTag)));
        if (!tag.Contains(LowestTag))
            return;
        Touch(BlockPos.DecompressBlockPos(tag.GetLong(LowestTag)));
        Touch(BlockPos.DecompressBlockPos(tag.GetLong(HighestTag)));
    }

    internal CompoundTag Save()
    {
        var tag = new CompoundTag();
        tag.PutBoolean(EndlessTag, IsEndless);
        if (Root is BlockPos root)
            tag.PutLong(RootTag, root.CompressBlockPos());
        if (_lowest is not BlockPos lowest)
            return tag;
        tag.PutLong(LowestTag, lowest.CompressBlockPos());
        tag.PutLong(HighestTag, _highest.CompressBlockPos());
        return tag;
    }
}
