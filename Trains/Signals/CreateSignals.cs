using Arc.Api.BlockEntities;
using Arc.Api.Event.Player;
using ArcCreate.Trains.Graph;
using ArcCreate.Trains.Targets;

namespace ArcCreate.Trains.Signals;

internal static class CreateSignals
{
    internal static BlockEntityType<SignalBlockEntity> SignalType { get; private set; }

    internal static void Register()
    {
        SignalBlock block = CreateRegistry.AddBlock("track_signal", new SignalBlock(), TargetItem.MakeSettings());
        CreateRegistry.AddItem("track_signal", new TargetItem(block, EdgePointKind.Signal));
        UseBlockCallback.Event.Register(TargetItem.Use);
        TargetPackets.Register();
        SignalType = CreateRegistry.AddType("track_signal", () => new SignalBlockEntity(), block);
    }
}
