using Arc.Api.Transfer;
using ArcCreate.Logistics.Funnels;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Logistics.Chutes;

internal sealed class ChuteOutput
{
    private const int RetryInterval = 5;
    private const float Top = 1.0f;
    private const float Junction = 0.51f;
    private const double DropDepth = -0.25;
    private const double DropSpeed = -0.25;
    private const double ThrowSpeed = 2.0;

    private readonly ChuteBlockEntity _chute;
    private int _untilRetry;

    internal ChuteOutput(ChuteBlockEntity chute)
    {
        _chute = chute;
    }

    private Level Level => _chute.Level;
    private BlockPos Pos => _chute.Pos;

    internal bool TryMove(bool rises, bool simulate)
    {
        if (_untilRetry > 0)
        {
            _untilRetry--;
            return false;
        }

        return _chute.IsActive && (rises ? TryMoveUp(simulate) : TryMoveDown(simulate));
    }

    private bool TryMoveDown(bool simulate)
    {
        BlockState state = _chute.State;
        Direction facing = BaseChuteBlock.FindFacing(state);
        if (_chute.FindStorage(Direction.Down) is { } storage)
        {
            if (Level.IsClientSide)
                return false;
            if (TryInsert(storage, simulate))
                return true;
            if (facing == Direction.Down)
                return Wait();
        }

        if (ChuteLinks.FindTarget(Level, Pos, state) is { } target)
        {
            if (!target.Accepts(_chute.Item))
                return false;
            if (!simulate)
                Pass(target, facing == Direction.Down ? Top : Junction);
            return true;
        }

        if (facing != Direction.Down || IsClosed(Pos.Below(), Direction.UP))
            return false;
        if (!simulate)
            Drop(DropDepth, DropSpeed);
        return true;
    }

    private bool TryMoveUp(bool simulate)
    {
        BlockState state = _chute.State;
        if (((BaseChuteBlock)state.GetBlock()).IsOpen(state) && _chute.FindStorage(Direction.UP) is { } storage)
            return !Level.IsClientSide && (TryInsert(storage, simulate) || Wait());
        ChuteBlockEntity best = null;
        bool hasInputs = false;
        foreach (Direction source in ChuteLinks.Sources)
        {
            if (ChuteLinks.FindInput(Level, Pos, source) is not { } input)
                continue;
            hasInputs = true;
            if (input.Accepts(_chute.Item) && input.Air.Motion >= 0.0f &&
                (best == null || best.Air.Motion < input.Air.Motion))
                best = input;
        }

        if (best != null)
        {
            if (!simulate)
                Pass(best, 0.0f);
            return true;
        }

        if (hasInputs || IsClosed(Pos.Above(), Direction.Down))
            return false;
        if (!simulate)
            Drop(Top, _chute.Air.Motion * ThrowSpeed);
        return true;
    }

    private bool TryInsert(IStorage<ItemVariant> storage, bool simulate)
    {
        if (!ItemStorages.Insert(storage, _chute.Item, simulate, out int moved))
            return false;
        if (simulate)
            return true;
        ItemInstance left = _chute.Item;
        left.Shrink(moved);
        _chute.SetItem(left, _chute.Position);
        return true;
    }

    private bool Wait()
    {
        _untilRetry = RetryInterval;
        return false;
    }

    private void Pass(ChuteBlockEntity target, float position)
    {
        target.SetItem(_chute.Item, position);
        _chute.SetItem(ItemInstance.Empty);
    }

    private bool IsClosed(BlockPos pos, Direction side)
    {
        BlockState state = Level.GetBlockState(pos);
        return BaseFunnelBlock.FindFacing(state) == side.GetOpposite() ||
               state.GetBlock().GetBlockFaceShape(Level, state, pos, side) == BlockFaceShape.Solid;
    }

    private void Drop(double height, double speed)
    {
        var dropped = new ItemEntity(Level, Pos.X + 0.5, Pos.Y + height, Pos.Z + 0.5, _chute.Item)
        {
            Xd = 0.0,
            Yd = speed,
            Zd = 0.0
        };
        dropped.SetDefaultPickUpDelay();
        Level.AddEntity(dropped);
        _chute.SetItem(ItemInstance.Empty);
    }
}
