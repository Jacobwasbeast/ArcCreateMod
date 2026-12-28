using System.Collections.Generic;
using ArcCreate.Decoration;
using ArcCreate.Notices;
using ArcCreate.Shapes;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcCreate.Trains.Signals;

public sealed class SignalBlock : PropertyBlock, IWrenchable, IEntityBlock
{
    private const string Messages = "create.track_signal.";
    private const int FullSignal = 15;
    private const int ReleaseDelay = 4;

    public SignalBlock() : base(Material.Metal, Type, Powered)
    {
        BlockEntity = true;
        RegisterDefaultState(StateDefinition.Any().SetValue(Type, SignalType.Entry).SetValue(Powered, false));
    }

    private static EnumProperty<SignalType> Type { get; } =
        new("type", typeof(SignalType), new HashSet<SignalType>(SignalType.All));

    private static AbstractProperty<bool> Powered { get; } =
        (AbstractProperty<bool>)BooleanProperty.Create("powered");

    internal static SignalMode GetMode(BlockState state) => state.GetValue(Type).Mode;

    internal static BlockState SetMode(BlockState state, SignalMode mode)
    {
        return state.SetValue(Type, mode == SignalMode.Cross ? SignalType.Cross : SignalType.Entry);
    }

    internal static bool IsPowered(BlockState state) => state.GetValue(Powered);

    public BlockEntity NewBlockEntity(Level level, int data) => CreateSignals.SignalType.Instantiate();

    public override bool IsCubeShaped(BlockState state) => false;

    public override bool IsTopSolidBlocking(BlockState state) => FaceSupport.IsTopFull(state);

    public override bool IsSolidRender(BlockState state) => false;

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        return DefaultBlockState.SetValue(Powered, level.HasNeighborSignal(pos));
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        if (level.IsClientSide || IsPowered(state) == level.HasNeighborSignal(pos))
            return;
        if (IsPowered(state))
            level.AddToTickNextTick(pos, this, ReleaseDelay);
        else
            level.SetBlock(pos, state.SetValue(Powered, true), UpdateClients, false);
    }

    public override void Tick(Level level, BlockPos pos, BlockState state, Random random)
    {
        if (IsPowered(state) && !level.HasNeighborSignal(pos))
            level.SetBlock(pos, state.SetValue(Powered, false), UpdateClients, false);
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        if (level.GetBlockEntity(pos) is SignalBlockEntity signal)
            signal.Target.Release();
        base.OnRemove(level, pos, state);
        level.RemoveBlockEntity(pos);
    }

    public override bool HasAnalogOutputSignal(BlockState state) => true;

    public override int GetAnalogOutputSignal(BlockState state, Level level, BlockPos pos)
    {
        return level.GetBlockEntity(pos) is SignalBlockEntity { State: SignalState.Red } ? FullSignal : 0;
    }

    public bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player)
    {
        if (level.IsClientSide || level.GetBlockEntity(pos) is not SignalBlockEntity signal)
            return true;
        if (signal.Boundary is not { } boundary)
        {
            PlayerNotice.Tell(player, Messages + "cannot_change_mode");
            return true;
        }

        boundary.SwitchMode(pos);
        PlayerNotice.Tell(player, Messages + (boundary.GetMode(pos) == SignalMode.Cross
            ? "mode_change.cross_signal"
            : "mode_change.entry_signal"));
        return true;
    }
}
