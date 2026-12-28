using ArcCreate.Contraptions.Movement;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Contraptions.Glue;

internal static class PlacementGlue
{
    private const double Reach = 5.0;

    internal static void OnPlaced(Level level, Player player, BlockPos pos, BlockState placed)
    {
        var glue = new GlueLookup(level);
        foreach (Direction side in Direction.Values)
        {
            BlockPos next = pos.Relative(side);
            BlockState beside = level.GetBlockState(next);
            if (glue.Joins(pos, side) && BlockMovement.Of(beside).IsNecessary(level, next, beside))
                GluePackets.SendEffect(level, pos, side);
        }

        ItemInstance held = player.GetOffhandItem();
        if (held.GetItem() is SuperGlueItem && player.GetMainHandItem().GetItem() is not WrenchItem &&
            FindSupport(player, pos) is { } towards && !glue.Joins(pos, towards))
            Join(level, player, held, pos, towards);
    }

    private static void Join(Level level, Player player, ItemInstance glue, BlockPos pos, Direction towards)
    {
        BlockPos against = pos.Relative(towards);
        BlockState state = level.GetBlockState(against);
        Direction side = towards.GetOpposite();
        if (!BlockMovement.Of(state).CanGlue(level, against, state, side))
            return;
        bool isPositive = towards.AxisDirection == AxisDirection.Positive;
        level.AddEntity(new SuperGlueEntity(level, isPositive ? pos : against, isPositive ? against : pos));
        GluePackets.SendEffect(level, against, side);
        glue.HurtAndBreak(1, player);
    }

    private static Direction FindSupport(Player player, BlockPos pos)
    {
        Vec3 view = player.GetViewVector(1.0f);
        double eyeY = player.Y + player.GetEyeHeight();
        var eye = new Vec3(player.X, eyeY, player.Z);
        var end = new Vec3(player.X + view.X * Reach, eyeY + view.Y * Reach, player.Z + view.Z * Reach);
        return AABB.NewTemp(pos).Clip(end, eye)?.Direction;
    }
}
