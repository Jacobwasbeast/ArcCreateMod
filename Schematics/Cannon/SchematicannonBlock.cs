using System;
using ArcCreate.Decoration;
using ArcCreate.Schematics.Stations;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Schematics.Cannon;

public sealed class SchematicannonBlock : StationBlock
{
    private const float YawSteps = 16.0f;
    private const float FullTurn = 360.0f;

    private static readonly BoxSet s_shape = new((1.0, 0.0, 1.0, 15.0, 8.0, 15.0), (0.5, 8.0, 0.5, 15.5, 11.0, 15.5));

    public SchematicannonBlock() : base(Material.Stone)
    {
    }

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateSchematics.CannonType.Instantiate();

    public override void SetPlacedBy(Level level, BlockPos pos, BlockState state, LivingEntity placer,
        ItemInstance itemInstance)
    {
        if (level.IsClientSide || level.GetBlockEntity(pos) is not SchematicannonBlockEntity cannon)
            return;
        float yaw = placer == null ? 0.0f : placer.YRot + (placer.IsSneaking() ? FullTurn / 2.0f : 0.0f);
        cannon.SetUp(itemInstance, -MathF.Floor(yaw * YawSteps / FullTurn + 0.5f) * FullTurn / YawSteps % FullTurn);
    }

    public override ItemInstance GetCloneItemInstance(Level level, BlockPos pos, BlockState state)
    {
        return level.GetBlockEntity(pos) is SchematicannonBlockEntity cannon
            ? cannon.MakeItem()
            : new ItemInstance(this);
    }

    public override void SpawnResources(Level level, BlockPos pos, BlockState state, float chance, int lootBonus)
    {
        if (!level.IsClientSide && level.GetBlockEntity(pos) is SchematicannonBlockEntity cannon &&
            level.Random.NextFloat() <= chance)
            PopResource(level, pos, cannon.MakeItem());
    }

    public override void PlayerDestroy(Level level, Player player, BlockPos pos, BlockState state,
        BlockEntity blockEntity, ItemInstance tool)
    {
        base.PlayerDestroy(level, player, pos, state, blockEntity, tool);
        if (blockEntity is SchematicannonBlockEntity cannon)
            PopResource(level, pos, cannon.MakeItem());
    }

    protected override BoxSet GetBoxes(BlockState state) => s_shape;
}
