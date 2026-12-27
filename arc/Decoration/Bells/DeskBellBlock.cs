using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Pathfinding;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Text;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcCreate.Decoration.Bells;

public sealed class DeskBellBlock : DirectionalBlock, IEntityBlock
{
    private const int Signal = 15;
    private const int PressLength = 20;
    private const float SoundRange = 64.0f;

    private static readonly DirectionalBoxes s_shapes = new((3.0, 0.0, 3.0, 13.0, 3.0, 13.0),
        (4.0, 0.0, 4.0, 12.0, 9.0, 12.0));

    public DeskBellBlock() : base(Material.Decoration, Powered)
    {
        BlockEntity = true;
        RegisterDefaultState(DefaultBlockState.SetValue(Powered, false));
    }

    private static AbstractProperty<bool> Powered { get; } =
        (AbstractProperty<bool>)BooleanProperty.Create("powered");

    internal static bool IsPressed(BlockState state) => state.GetValue(Powered);

    public BlockEntity NewBlockEntity(Level level, int data) => CreateBells.DeskType.Instantiate();

    public override void GetIdentity(BlockState state, BlockIdentity identity)
    {
        base.GetIdentity(state, identity);
        identity.Set("waterlogged", "false");
    }

    public override bool CanContainLiquid(BlockState state) => true;

    public override bool IsPathfindable(BlockState state, LevelSource levelSource, BlockPos pos,
        PathComputationType type) => false;

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer) => Face(direction);

    public override bool IsSignalSource(BlockState state) => true;

    public override int GetSignal(BlockState state, LevelSource levelSource, BlockPos pos, Direction direction)
    {
        return IsPressed(state) ? Signal : 0;
    }

    public override int GetDirectSignal(BlockState state, LevelSource levelSource, BlockPos pos, Direction direction)
    {
        return FacingOf(state) == direction ? GetSignal(state, levelSource, pos, direction) : 0;
    }

    public override bool TestUse() => true;

    public override string GetInteractTooltip(BlockTooltipDataHolder tooltipData) => StringId.TooltipsUse;

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (level.IsClientSide)
            return true;
        level.PlaySound(null, pos, CreateBells.DeskSound, SoundSource.Blocks, 1.0f, 1.0f, SoundRange);
        if (!IsPressed(state))
            Press(level, pos, state, true);
        level.BlockEvent(pos, this, DeskBellBlockEntity.DingEvent, 0);
        level.AddToTickNextTick(pos, this, PressLength);
        return true;
    }

    public override bool TriggerEvent(BlockState state, Level level, BlockPos pos, int eventId, int eventParam)
    {
        return level.GetBlockEntity(pos)?.TriggerEvent(eventId, eventParam) ?? false;
    }

    public override void Tick(Level level, BlockPos pos, BlockState state, Random random)
    {
        if (level.IsClientSide || !IsPressed(state))
            return;
        int left = level.GetBlockEntity(pos) is DeskBellBlockEntity bell ? bell.RingingTicks : 0;
        if (left > 0)
            level.AddToTickNextTick(pos, this, left);
        else
            Press(level, pos, state, false);
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        if (!level.IsClientSide && IsPressed(state))
            UpdateNeighbours(level, pos, state);
        base.OnRemove(level, pos, state);
        level.RemoveBlockEntity(pos);
    }

    protected override BoxSet GetBoxes(BlockState state) => s_shapes.Get(FacingOf(state));

    private void Press(Level level, BlockPos pos, BlockState state, bool isPressed)
    {
        level.SetBlock(pos, state.SetValue(Powered, isPressed), UpdateAll, false);
        UpdateNeighbours(level, pos, state);
    }

    private void UpdateNeighbours(Level level, BlockPos pos, BlockState state)
    {
        level.UpdateNeighborsAt(pos, this, false);
        level.UpdateNeighborsAt(pos.Relative(FacingOf(state).GetOpposite()), this, false);
    }
}
