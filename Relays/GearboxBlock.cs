using ArcCreate.Kinetics;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcCreate.Relays;

public sealed class GearboxBlock : AxisKineticBlock
{
    public GearboxBlock() : base(Material.Stone)
    {
    }

    protected override bool IsNoisy => false;

    protected override bool HasCogs => true;

    public override BlockFaceShape GetBlockFaceShape(LevelSource levelSource, BlockState state, BlockPos pos,
        Direction direction) => BlockFaceShape.Solid;

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override bool HasShaftTowards(BlockState state, Direction face) => face.Axis != state.GetValue(Axis);

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateMod.GearboxType.Instantiate();

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer) => DefaultBlockState;

    public override void SetPlacedBy(Level level, BlockPos pos, BlockState state, LivingEntity placer,
        ItemInstance itemInstance)
    {
        base.SetPlacedBy(level, pos, state, placer, itemInstance);
        if (itemInstance.GetItem() == CreateMod.VerticalGearbox)
            level.SetBlock(pos, state.SetValue(Axis, ChooseUpright(level, pos, placer)), UpdateAll, false);
    }

    public override Item GetResource(BlockState state, Random random, int lootBonus) => ItemFor(state);

    public override ItemInstance GetCloneItemInstance(Level level, BlockPos pos, BlockState state)
    {
        return new ItemInstance(ItemFor(state));
    }

    private Item ItemFor(BlockState state)
    {
        return state.GetValue(Axis).IsVertical() ? Item.ByBlock(this) : CreateMod.VerticalGearbox;
    }

    private static DirectionAxis ChooseUpright(Level level, BlockPos pos, LivingEntity placer)
    {
        DirectionAxis shaft = FindShaft(level, pos)?.Axis;
        if (shaft == null || shaft.IsVertical())
            shaft = placer.GetDirection().Axis;
        return shaft == DirectionAxis.X ? DirectionAxis.Z : DirectionAxis.X;
    }
}
