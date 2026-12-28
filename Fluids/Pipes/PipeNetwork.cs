using System.Collections.Generic;
using Arc.Api.Transfer;

namespace ArcCreate.Fluids.Pipes;

internal sealed class PipeNetwork
{
    private const int StepsPerTick = 16;
    private const int Pause = 2;
    internal const int TransferInterval = 5;

    private const float UnitsPerPressure = 0.5f;

    private readonly PipeConnection _start;
    private readonly List<PipeConnection> _queued = new();
    private readonly List<PipeConnection> _frontier = new();
    private readonly HashSet<PipeFlow> _visited = new();
    private readonly List<PipeConnection> _targets = new();
    private readonly List<PipeConnection> _open = new();
    private FluidVariant _fluid;
    private int _pause;
    private int _untilTransfer;

    internal PipeNetwork(PipeConnection start)
    {
        _start = start;
        Reset();
    }

    internal void Reset()
    {
        _queued.Clear();
        _frontier.Clear();
        _visited.Clear();
        _targets.Clear();
        _queued.Add(_start);
        _fluid = FluidVariant.Blank;
        _pause = Pause;
    }

    internal void Tick(IStorage<FluidVariant> source)
    {
        if (_pause > 0)
        {
            _pause--;
            return;
        }

        for (int step = 0; step < StepsPerTick && Spread(); step++)
        {
        }

        if (source == null || _targets.Count == 0 || _untilTransfer-- > 0)
            return;
        _untilTransfer = TransferInterval - 1;
        foreach (PipeConnection target in _targets)
            if (target.Pipe.IsGone)
            {
                Reset();
                return;
            }

        Transfer(source);
    }

    private bool Spread()
    {
        _frontier.AddRange(_queued);
        _queued.Clear();
        for (int i = _frontier.Count - 1; i >= 0; i--)
            if (!Follow(_frontier[i]))
                _frontier.RemoveAt(i);
        return _queued.Count > 0;
    }

    private bool Follow(PipeConnection reached)
    {
        if (reached.Stream is not { } stream)
            return true;
        if (!_fluid.IsBlank && !stream.Fluid.Equals(_fluid))
            return false;
        if (!stream.IsInbound)
            return reached.Out < reached.In;
        if (!stream.IsComplete)
            return true;
        _fluid = stream.Fluid;
        bool isPending = false;
        foreach (PipeConnection side in reached.Pipe.Sides)
            if (side != null && side != reached)
                isPending |= !Leave(side);
        return isPending;
    }

    private bool Leave(PipeConnection side)
    {
        if (side.Stream is not { } stream)
            return side.Out == 0.0f;
        if (stream.IsInbound)
            return side.Out <= side.In;
        if (!stream.IsComplete || !side.FindEnd())
            return false;
        if (side.End.IsReservoir)
        {
            if (!_targets.Contains(side))
                _targets.Add(side);
        }
        else if (side.End.Beyond is { } next && _visited.Add(next.Pipe))
            _queued.Add(next);

        return true;
    }

    private void Transfer(IStorage<FluidVariant> source)
    {
        long wanted = (long)System.Math.Max(_start.In * UnitsPerPressure, 1.0f) * TransferInterval;
        using Transaction transaction = Transaction.OpenOuter();
        long available = source.SimulateExtract(_fluid, wanted * FluidUnits.Smallest, transaction);
        long left = Share(available / FluidUnits.Smallest, transaction);
        long moved = available - available % FluidUnits.Smallest - left * FluidUnits.Smallest;
        if (moved > 0 && source.Extract(_fluid, moved, transaction) == moved)
            transaction.Commit();
    }

    private long Share(long units, Transaction transaction)
    {
        _open.Clear();
        foreach (PipeConnection target in _targets)
        {
            target.End?.Meet(_fluid);
            _open.Add(target);
        }

        while (_open.Count > 0 && units > 0)
        {
            long each = units / _open.Count;
            long extra = units % _open.Count;
            for (int i = _open.Count - 1; i >= 0; i--)
            {
                long given = extra-- > 0 ? each + 1 : each;
                long taken = given == 0 ? 0 : Give(_open[i], given, transaction);
                units -= taken;
                if (taken < given)
                    _open.RemoveAt(i);
            }
        }

        return units;
    }

    private long Give(PipeConnection target, long units, Transaction transaction)
    {
        if (target.End?.Storage is not { } storage)
            return 0;
        long room = storage.SimulateInsert(_fluid, units * FluidUnits.Smallest, transaction) / FluidUnits.Smallest;
        return room == 0 ? 0 : storage.Insert(_fluid, room * FluidUnits.Smallest, transaction) / FluidUnits.Smallest;
    }
}
