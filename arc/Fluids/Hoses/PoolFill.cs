using System.Collections.Generic;
using ArcCreate.Advancements;
using ArcCreate.Settings.Server;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Liquids;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Fluids.Hoses;

internal sealed class PoolFill : PoolWorker
{
    private readonly Queue<PoolStep> _checkFrontier = new();
    private readonly HashSet<BlockPos> _checked = new();
    private readonly List<PoolStep> _found = new();

    internal PoolFill(HosePulleyBlockEntity pulley) : base(pulley, false)
    {
    }

    private bool FillsEndlessly => WorldRules.IsOn(Level, WorldRules.FillsEndlessly);

    internal bool Deposit(LiquidBlock fluid, BlockPos root, bool simulates)
    {
        if (Root is not BlockPos known || known != root)
        {
            Reset();
            Settle(root);
            Enqueue(new PoolStep(root, 0));
            return false;
        }

        if (TakeOtherActed())
        {
            Restart(root);
            return false;
        }

        if (Wait == 0)
        {
            StopCheck();
            _checkFrontier.Enqueue(new PoolStep(root, 0));
            Restart(root);
        }

        bool evaporates = fluid.Material == Material.Water && Level.Dimension.IsUltraWarm();
        bool places = WorldRules.IsOn(Level, WorldRules.HosesPlaceFluid);
        if (places && !evaporates && (!IsEndless || FillsEndlessly))
            return PlaceNext(fluid, simulates);
        if (places && !evaporates && PoolCell.At(Level, root).Fluid != fluid)
            return false;
        if (simulates)
            return true;
        Splash(root, fluid, false);
        if (evaporates)
            fluid.Fizz(Level, root);
        else
            CopperAdvancements.HosePulley.AwardTo(Pulley);
        return true;
    }

    private bool PlaceNext(LiquidBlock fluid, bool simulates)
    {
        for (int i = 0; Queue.Count > 0 && i < LookedPerTick; i++)
        {
            PoolStep step = Queue.Peek();
            if (Visited.Contains(step.Pos))
            {
                Queue.Dequeue();
                continue;
            }

            if (!simulates && !FillsEndlessly && IsVast(Visited, 1))
            {
                IsEndless = true;
                Visited.Clear();
                Queue.Clear();
                return false;
            }

            PoolSpace space = Judge(step.Pos, fluid);
            bool fills = space == PoolSpace.Fillable;
            if (fills && simulates)
                return true;
            Visited.Add(step.Pos);
            Queue.Dequeue();
            if (space == PoolSpace.Blocked)
                continue;
            if (fills)
                Place(step.Pos, fluid);
            Spread(step, fluid);
            if (fills)
                return true;
        }

        return false;
    }

    private void Place(BlockPos pos, LiquidBlock fluid)
    {
        Splash(pos, fluid, false);
        PoolCell.Fill(Level, pos, fluid);
        Touch(pos);
        CopperAdvancements.HosePulley.AwardTo(Pulley);
    }

    private void Spread(PoolStep step, LiquidBlock fluid)
    {
        foreach (Direction side in Direction.Values)
        {
            if (side == Direction.UP)
                continue;
            BlockPos next = step.Pos.Relative(side);
            if (!Visited.Contains(next) && IsWithinReach(next) &&
                Judge(next, fluid) != PoolSpace.Blocked)
                Enqueue(new PoolStep(next, step.Distance + 1));
        }
    }

    private PoolSpace Judge(BlockPos pos, LiquidBlock fluid)
    {
        if (!Level.HasChunkAt(pos) || Level.IsOutsideBuildHeight(pos))
            return PoolSpace.Blocked;
        PoolCell cell = PoolCell.At(Level, pos);
        if (cell.Fluid != null)
            return !cell.IsSource ? PoolSpace.Fillable :
                cell.Fluid == fluid ? PoolSpace.Filled : PoolSpace.Blocked;
        BlockState state = Level.GetBlockState(pos);
        Block block = state.GetBlock();
        return !block.IsWaterBlocking() || fluid == Blocks.Water && block.CanContainLiquid(state)
            ? PoolSpace.Fillable
            : PoolSpace.Blocked;
    }

    internal override void Tick()
    {
        if (_checkFrontier.Count > 0 && Root is BlockPos root && PoolCell.At(Level, root).Fluid is { } fluid)
            ContinueCheck(fluid);
        CountDown();
    }

    private void ContinueCheck(LiquidBlock fluid)
    {
        _found.Clear();
        if (!Search(ref fluid, _checkFrontier, _checked, _found, true))
        {
            StopCheck();
            RestartLongWait();
            return;
        }

        if (!FillsEndlessly && IsVast(_checked))
        {
            if (!IsEndless)
            {
                BlockPos root = Root.Value;
                Reset();
                Settle(root);
                IsEndless = true;
            }

            _checkFrontier.Clear();
            RestartLongWait();
            return;
        }

        if (_checkFrontier.Count > 0)
            return;
        if (IsEndless)
            Reset();
        else
            _checked.Clear();
    }

    private void Restart(BlockPos root)
    {
        Visited.Clear();
        Queue.Clear();
        Enqueue(new PoolStep(root, 0));
        IsEndless = false;
        RestartWait();
    }

    private void StopCheck()
    {
        _checkFrontier.Clear();
        _checked.Clear();
    }

    internal override void Reset()
    {
        base.Reset();
        StopCheck();
    }
}
