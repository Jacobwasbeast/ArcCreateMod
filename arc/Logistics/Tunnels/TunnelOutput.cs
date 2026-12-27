using ArcCreate.Belts;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Logistics.Tunnels;

internal readonly struct TunnelOutput
{
    private readonly BrassTunnelBlockEntity _tunnel;
    private readonly BeltBlockEntity _belt;
    private readonly Direction _side;

    internal TunnelOutput(BrassTunnelBlockEntity tunnel, BeltBlockEntity belt, Direction side)
    {
        _tunnel = tunnel;
        _belt = belt;
        _side = side;
    }

    internal bool HasFilter => !_tunnel.FindFilter(_side).Item.IsEmpty();
    private Level Level => _tunnel.Level;
    private BlockPos Pos => _belt.Pos.Relative(_side);
    private IBeltTarget Target => Level.GetBlockEntity(Pos) as IBeltTarget;

    internal bool IsOpenTo(ItemInstance stack)
    {
        if (!_tunnel.IsOpen(_side) || !_tunnel.FindFilter(_side).Accepts(stack) || !Level.HasChunkAt(Pos) ||
            BeltFunnels.FindTaker(Level, Pos.Above(), _side) != null)
            return false;
        if (Target is { } target)
            return target.AcceptsFrom(_side);
        BlockState state = Level.GetBlockState(Pos);
        return _side == _belt.MovementFacing &&
               state.GetBlock().GetBlockFaceShape(Level, state, Pos, _side.GetOpposite()) != BlockFaceShape.Solid;
    }

    internal int CountRoom(ItemInstance stack)
    {
        return Target is { } target ? target.CountRoom(stack, _side) : stack.GetCount();
    }

    internal void Give(ItemInstance stack, int count)
    {
        ItemInstance part = stack.Split(count);
        if (Target is { } target)
        {
            var item = new BeltItem(part, Level.Random);
            target.Receive(item, _side);
            stack.Grow(item.Stack.GetCount());
        }
        else
        {
            _belt.Controller.Items.EjectFrom(_belt.Index, part);
        }

        _tunnel.Flap(_side, false);
    }
}
