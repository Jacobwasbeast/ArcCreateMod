using ArcCreate.Kinetics;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Generators;

public sealed class CreativeMotorBlock : FacingKineticBlock
{
    private const double Low = 3.0 / 16.0;
    private const double High = 13.0 / 16.0;
    private const double Length = 14.0 / 16.0;

    private static readonly AABB[] s_shapes =
    {
        AABB.NewPermanent(Low, 1.0 - Length, Low, High, 1.0, High),
        AABB.NewPermanent(Low, 0.0, Low, High, Length, High),
        AABB.NewPermanent(Low, Low, 1.0 - Length, High, High, 1.0),
        AABB.NewPermanent(Low, Low, 0.0, High, High, Length),
        AABB.NewPermanent(1.0 - Length, Low, Low, 1.0, High, High),
        AABB.NewPermanent(0.0, Low, Low, Length, High, High)
    };

    public CreativeMotorBlock() : base(Material.Stone)
    {
    }

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override bool HasShaftTowards(BlockState state, Direction face) => face == FacingOf(state);

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateMod.CreativeMotorType.Instantiate();

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        return s_shapes[FacingOf(state).Data3D];
    }

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, ConsolesForever.Entities.LivingEntity placer)
    {
        Direction shaft = placer.IsSneaking() ? null : FindShaft(level, pos);
        return shaft == null
            ? base.GetStateForPlacement(level, pos, direction, hitX, hitY, hitZ, auxValue, placer)
            : DefaultBlockState.SetValue(Facing, shaft);
    }

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player)
    {
        return player.Abilities.Instabuild && player.GetMainHandItem().GetItem() is not WrenchItem;
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (!TestUse(level, pos, state, player))
            return false;
        if (!level.IsClientSide && level.GetBlockEntity(pos) is CreativeMotorBlockEntity motor)
            motor.ChangeSpeed(player.IsSneaking());
        return true;
    }
}
