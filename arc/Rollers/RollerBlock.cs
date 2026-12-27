using ArcCreate.Contraptions.Actors;
using ArcCreate.Decoration;
using ArcCreate.Logistics.Filters;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Rollers;

public sealed class RollerBlock : AttachedActorBlock, IEntityBlock
{
    private static readonly BoxSet s_shape = new((0.0, 0.0, 0.0, 16.0, 16.0, 16.0));

    public RollerBlock()
    {
        BlockEntity = true;
    }

    internal static DirectionAxis RowOf(BlockState state) => FacingOf(state).GetClockWise().Axis;

    public BlockEntity NewBlockEntity(Level level, int data) => CreateActors.RollerType.Instantiate();

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        return Face(placer.GetDirection().GetOpposite());
    }

    public override void SetPlacedBy(Level level, BlockPos pos, BlockState state, LivingEntity placer,
        ItemInstance itemInstance)
    {
        base.SetPlacedBy(level, pos, state, placer, itemInstance);
        if (!level.IsClientSide && level.GetBlockEntity(pos) is RollerBlockEntity roller)
            roller.CopyBeside();
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        base.OnRemove(level, pos, state);
        level.RemoveBlockEntity(pos);
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        return FilterClick.Use(level, pos, player, hand, RollerSlots.FindFilter(state, direction), hitX, hitY, hitZ);
    }

    public override bool CanSurvive(Level level, BlockPos pos, BlockState state) => true;

    public override BlockFaceShape GetBlockFaceShape(LevelSource levelSource, BlockState state, BlockPos pos,
        Direction direction) => BlockFaceShape.Solid;

    protected override BoxSet GetBoxes(BlockState state) => s_shape;
}
