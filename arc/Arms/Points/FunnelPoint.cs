using ArcCreate.Logistics.Funnels;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Arms.Points;

internal sealed class FunnelPoint : ArmPoint
{
    private const double Depth = 0.15;

    internal FunnelPoint(ArmPointType type, Level level, BlockPos pos) : base(type, level, pos)
    {
    }

    protected override Direction Claw => BaseFunnelBlock.FindFacing(State)?.GetOpposite() ?? Direction.UP;
    protected override Vec3 Target => GetMiddle(Depth);

    private FunnelBlockEntity Funnel => Level.GetBlockEntity(Pos) as FunnelBlockEntity;

    internal override int CountRoom(ItemInstance stack) => Funnel?.CountRoom(stack) ?? 0;

    internal override ItemInstance Deposit(ItemInstance stack)
    {
        Funnel?.Insert(stack);
        return stack;
    }
}
