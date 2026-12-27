using ArcCreate.Advancements;
using ArcCreate.Settings.Server;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcCreate.Generators;

public sealed class HandCrankBlock : HandleBlock
{
    internal const float TurnSpeed = 32.0f;
    private const double Low = 1.0 / 16.0;
    private const double High = 15.0 / 16.0;
    private const double Top = 0.5;

    private static readonly AABB[] s_shapes =
    {
        AABB.NewPermanent(Low, Top, Low, High, 1.0, High),
        AABB.NewPermanent(Low, 0.0, Low, High, Top, High),
        AABB.NewPermanent(Low, Low, Top, High, High, 1.0),
        AABB.NewPermanent(Low, Low, 0.0, High, High, Top),
        AABB.NewPermanent(Top, Low, Low, 1.0, High, High),
        AABB.NewPermanent(0.0, Low, Low, Top, High, High)
    };

    public HandCrankBlock() : base(Material.Wood)
    {
    }

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateMod.HandCrankType.Instantiate();

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        return s_shapes[FacingOf(state).Data3D];
    }

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player)
    {
        return !player.IsSpectator();
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (player.IsSpectator())
            return false;
        if (!level.IsClientSide && level.GetBlockEntity(pos) is HandCrankBlockEntity crank)
        {
            crank.Turn(player.IsSneaking());
            player.CauseFoodExhaustion(TurnSpeed * KineticSettings.CrankHunger.Value);
            if (player.FoodData.GetFoodLevel() == 0)
                AndesiteAdvancements.HandCrank.AwardTo(player);
        }

        return true;
    }
}
