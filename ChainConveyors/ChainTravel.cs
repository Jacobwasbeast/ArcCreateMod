using System;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.ChainConveyors;

internal sealed class ChainTravel
{
    private const double RideRadius = 1.0;
    private const double RideHeight = 0.25;

    private bool _reversed;

    internal ChainTravel(ChainConveyorBlockEntity conveyor, BlockPos? link, float position)
    {
        Conveyor = conveyor.Pos;
        Link = link;
        Position = position;
        _reversed = conveyor.IsReversed;
    }

    internal BlockPos Conveyor { get; private set; }
    internal BlockPos? Link { get; private set; }
    internal float Position { get; private set; }

    internal ChainConveyorBlockEntity FindConveyor(Level level)
    {
        return level.GetBlockEntity(Conveyor) is ChainConveyorBlockEntity conveyor &&
               (Link is not { } link || conveyor.FindLink(link) != null)
            ? conveyor
            : null;
    }

    internal Vec3 GetPoint(ChainConveyorBlockEntity conveyor)
    {
        return Link is { } link
            ? conveyor.FindLink(link).GetPoint(Position)
            : LoopAngle.GetPoint(Conveyor, Position, RideRadius, RideHeight);
    }

    internal void Advance(ChainConveyorBlockEntity conveyor, BlockPos? exit)
    {
        bool flipped = _reversed != conveyor.IsReversed;
        _reversed = conveyor.IsReversed;
        if (Link is { } link)
            AdvanceAlong(conveyor, conveyor.FindLink(link), flipped);
        else
            AdvanceAround(conveyor, exit);
    }

    private void AdvanceAlong(ChainConveyorBlockEntity conveyor, ChainLink link, bool flipped)
    {
        if (flipped)
        {
            Conveyor += link.Offset;
            Link = BlockPos.Zero - link.Offset;
            Position = link.Length - Position;
            return;
        }

        Position = Math.Min(link.Length, Position + conveyor.BlocksPerTick);
        if (Position < link.Length || conveyor.Level.GetBlockEntity(Conveyor + link.Offset) is not
                ChainConveyorBlockEntity)
            return;
        Conveyor += link.Offset;
        Link = null;
        Position = link.ArrivalAngle;
    }

    private void AdvanceAround(ChainConveyorBlockEntity conveyor, BlockPos? exit)
    {
        float before = Position;
        Position = LoopAngle.Wrap(Position + conveyor.DegreesPerTick);
        if (exit is not { } offset || conveyor.FindLink(offset) is not { } link ||
            !LoopAngle.IsCrossed(link.Angle, before, Position, _reversed))
            return;
        Link = offset;
        Position = 0.0f;
    }
}
