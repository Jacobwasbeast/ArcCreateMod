using ArcCreate.Decoration;
using ArcCreate.Redstone;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcCreate.Trains.Observers;

public sealed class TrackObserverBlock : PropertyBlock, IEntityBlock, IDustFixture, IWrenchable
{
    private const int FullSignal = 15;

    public TrackObserverBlock() : base(Material.Metal, Powered)
    {
        BlockEntity = true;
        RegisterDefaultState(StateDefinition.Any().SetValue(Powered, false));
    }

    private static AbstractProperty<bool> Powered { get; } =
        (AbstractProperty<bool>)BooleanProperty.Create("powered");

    internal static bool IsPowered(BlockState state) => state.GetValue(Powered);

    internal static BlockState SetPowered(BlockState state, bool isPowered) => state.SetValue(Powered, isPowered);

    public BlockEntity NewBlockEntity(Level level, int data) => CreateObservers.ObserverType.Instantiate();

    public bool ConnectsToDust(BlockState state, Direction direction) => true;

    public override bool IsSignalSource(BlockState state) => true;

    public override int GetSignal(BlockState state, LevelSource levelSource, BlockPos pos, Direction direction)
    {
        return IsPowered(state) ? FullSignal : 0;
    }

    public bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player) => false;

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        if (level.GetBlockEntity(pos) is TrackObserverBlockEntity observer)
        {
            observer.Target.Release();
            observer.Filter.Drop(level, pos);
        }

        base.OnRemove(level, pos, state);
        level.RemoveBlockEntity(pos);
    }
}
