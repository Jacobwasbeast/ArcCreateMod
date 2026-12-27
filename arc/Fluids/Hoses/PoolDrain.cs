using System.Collections.Generic;
using ArcCreate.Advancements;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Liquids;
using ConsolesForever.Core;
using ConsolesForever.Nbt;

namespace ArcCreate.Fluids.Hoses;

internal sealed class PoolDrain : PoolWorker
{
    private const int HighestFall = 1000;

    private readonly Queue<PoolStep> _frontier = new();
    private readonly Queue<PoolStep> _checkFrontier = new();
    private readonly HashSet<BlockPos> _checked = new();
    private readonly List<PoolStep> _found = new();
    private HashSet<BlockPos> _known = new();
    private HashSet<BlockPos> _checkedKnown = new();
    private LiquidBlock _fluid;
    private bool _reachesSource;

    internal PoolDrain(HosePulleyBlockEntity pulley) : base(pulley, true)
    {
    }

    internal LiquidBlock FindFluid(BlockPos root) => Pull(root, true) ? _fluid : null;

    internal bool Pull(BlockPos root, bool simulates)
    {
        if (_frontier.Count > 0)
            return false;
        if (Root is not BlockPos known || known != root)
        {
            Rebuild(root);
            return false;
        }

        if (TakeOtherActed())
        {
            Restart(root);
            return false;
        }

        if (Queue.Count > 0 && !_reachesSource)
        {
            Rebuild(root);
            return false;
        }

        if (_checkFrontier.Count == 0 && Queue.Count > 0 && !simulates && Wait == 0)
            Check(root);
        if (!IsEndless)
            return TakeNext(simulates) || StartOver(root);
        if (simulates)
            return true;
        Splash(root, _fluid, true);
        CopperAdvancements.HosePulley.AwardTo(Pulley);
        if (_fluid == Blocks.Lava)
            CopperAdvancements.EndlessLava.AwardTo(Pulley);
        return true;
    }

    private bool StartOver(BlockPos root)
    {
        if (Root != null && _reachesSource)
            Rebuild(root);
        return false;
    }

    private bool TakeNext(bool simulates)
    {
        while (Queue.Count > 0)
        {
            BlockPos pos = Queue.Peek().Pos;
            PoolCell cell = PoolCell.At(Level, pos);
            if (cell.Fluid != null && !cell.IsSource)
            {
                Touch(pos);
                cell.Empty(Level, pos);
                DropFirst();
                continue;
            }

            _fluid ??= cell.Fluid;
            if (cell.Fluid == null || cell.Fluid != _fluid)
            {
                DropFirst();
                continue;
            }

            if (simulates)
                return true;
            Splash(pos, cell.Fluid, true);
            CopperAdvancements.HosePulley.AwardTo(Pulley);
            cell.Empty(Level, pos);
            Touch(pos);
            bool isKnown = _known.Contains(pos);
            DropFirst();
            if (Queue.Count > 0 && !isKnown)
                Reset();
            return true;
        }

        return false;
    }

    private void DropFirst()
    {
        Queue.Dequeue();
        if (Queue.Count > 0)
            return;
        _reachesSource = ReachesSource();
        Reset();
    }

    internal override void Tick()
    {
        if (Root != null)
            _reachesSource = ReachesSource();
        if (_frontier.Count > 0)
            ContinueSearch();
        else if (_checkFrontier.Count > 0)
            ContinueCheck();
        else
            CountDown();
    }

    private void ContinueSearch()
    {
        _found.Clear();
        bool isLoaded = Search(ref _fluid, _frontier, Visited, _found, false);
        foreach (PoolStep step in _found)
        {
            Enqueue(step);
            _known.Add(step.Pos);
        }

        if (!isLoaded)
        {
            _frontier.Clear();
            Visited.Clear();
        }

        if (Visited.Count >= EndlessSize && IsBottomless(_fluid) && Queue.Count > 0)
        {
            IsEndless = true;
            BlockPos first = Queue.Peek().Pos;
            _frontier.Clear();
            Visited.Clear();
            Queue.Clear();
            Enqueue(new PoolStep(first, 0));
            return;
        }

        if (_frontier.Count == 0)
            Visited.Clear();
    }

    private void ContinueCheck()
    {
        _found.Clear();
        if (!Search(ref _fluid, _checkFrontier, _checked, _found, false))
        {
            StopCheck();
            RestartLongWait();
            return;
        }

        foreach (PoolStep step in _found)
            _checkedKnown.Add(step.Pos);
        if (_checked.Count >= EndlessSize && IsBottomless(_fluid))
        {
            if (!IsEndless)
                Reset();
            _checkFrontier.Clear();
            RestartLongWait();
            return;
        }

        if (_checkFrontier.Count > 0)
            return;
        if (IsEndless)
        {
            Reset();
            return;
        }

        (_known, _checkedKnown) = (_checkedKnown, _known);
        _checkedKnown.Clear();
        _checked.Clear();
    }

    private void Check(BlockPos root)
    {
        StopCheck();
        _checkedKnown.Clear();
        _checkFrontier.Enqueue(new PoolStep(root, 0));
        RestartWait();
    }

    private void StopCheck()
    {
        _checkFrontier.Clear();
        _checked.Clear();
    }

    private void Rebuild(BlockPos root)
    {
        Reset();
        Settle(root);
        if (_reachesSource)
            _frontier.Enqueue(new PoolStep(root, 0));
    }

    private void Restart(BlockPos root)
    {
        Forget();
        Queue.Clear();
        Visited.Clear();
        IsEndless = false;
        RestartWait();
        _frontier.Enqueue(new PoolStep(root, 0));
    }

    internal override void Reset()
    {
        base.Reset();
        _fluid = null;
        _frontier.Clear();
        Forget();
    }

    private void Forget()
    {
        _known.Clear();
        _checkedKnown.Clear();
        StopCheck();
    }

    private bool ReachesSource()
    {
        if (Root is not BlockPos pos || pos == Pulley.Pos)
            return false;
        for (int i = 0; i < HighestFall; i++)
        {
            PoolCell cell = PoolCell.At(Level, pos);
            if (cell.Fluid == null)
                return false;
            if (cell.IsSource)
                return true;
            foreach (Direction side in Direction.Values)
                if (PoolCell.At(Level, pos.Relative(side)).IsSource)
                    return true;
            pos = pos.Above();
        }

        return false;
    }

    internal override void Load(CompoundTag tag)
    {
        base.Load(tag);
        if (HasActed && Root is BlockPos root)
            _frontier.Enqueue(new PoolStep(root, 0));
    }
}
